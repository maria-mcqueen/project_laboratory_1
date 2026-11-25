using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float detectionRange = 8f; // de la ce distanță te observă
    [SerializeField] private float loseRange = 15f;     // de la ce distanță renunță
    [SerializeField] private bool flying = true;        // true = fantomă (X și Y), false = pe sol (doar X)
    [SerializeField] private bool spriteFacesRight = false;
    [SerializeField] private float hitPause = 1f;       // după ce te lovește, stă pe loc puțin

    [Header("Doar pentru urmăritorii de pe sol")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float ledgeCheckDistance = 1.5f;

    private Transform player;
    private Rigidbody2D rb;
    private Collider2D col;
    private EnemyPatrol patrol; // opțional: dacă există, se plimbă când nu te urmărește
    private Vector2 home;
    private bool chasing;
    private float pauseTimer;
    private PlayerHide playerHide;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        patrol = GetComponent<EnemyPatrol>();
        home = transform.position;
    }

    void OnEnable()
    {
        // la respawn: înapoi la locul de start, liniștit
        chasing = false;
        pauseTimer = 0f;
        transform.position = home;
        if (rb != null) rb.position = home;
        if (patrol != null) patrol.enabled = true;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) { player = p.transform; 
            playerHide = p.GetComponent<PlayerHide>(); }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distance = Vector2.Distance(rb.position, player.position);
        bool visible = playerHide == null || !playerHide.IsHidden;
        if (!chasing && visible && distance <= detectionRange) chasing = true;        // te-a văzut
        else if (chasing && (!visible || distance > loseRange)) chasing = false;      // te-a pierdut

        // Patrularea merge doar cât timp nu te urmărește
        if (patrol != null) patrol.enabled = !chasing;

        if (!chasing)
        {
            if (patrol != null) return;  // se ocupă EnemyPatrol de mișcare
            ReturnHome();                // fără patrulare: se întoarce la locul lui
            return;
        }

        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.fixedDeltaTime;
            return;
        }

        MoveTowards(player.position);
    }

    private void ReturnHome()
    {
        if (Vector2.Distance(rb.position, home) < 0.05f) return;
        MoveTowards(home);
    }

    private void MoveTowards(Vector2 target)
    {
        Vector2 next;
        if (flying)
        {
            next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        }
        else
        {
            float dx = target.x - rb.position.x;
            if (Mathf.Abs(dx) < 0.05f) return;
            float dir = Mathf.Sign(dx);
            if (!GroundAhead(dir)) { Face(dir); return; } // nu cade de pe margine, nu intră în pereți
            next = rb.position + new Vector2(dir * speed * Time.fixedDeltaTime, 0f);
        }

        Face(next.x - rb.position.x);
        rb.MovePosition(next);
    }

    // Pentru urmăritorii de pe sol: mai e sol în față și nu e perete?
    private bool GroundAhead(float dir)
    {
        Bounds b = col.bounds;

        Vector2 foot = new Vector2(dir > 0 ? b.max.x : b.min.x, b.min.y + 0.1f);
        bool groundInFront = Physics2D.Raycast(foot, Vector2.down, ledgeCheckDistance, groundLayer);

        Vector2 upper = new Vector2(b.center.x, b.center.y + b.extents.y * 0.5f);
        bool wallInFront = Physics2D.Raycast(upper, new Vector2(dir, 0f), b.extents.x + 0.1f, groundLayer);

        return groundInFront && !wallInFront;
    }

    private void Face(float dx)
    {
        if (Mathf.Abs(dx) < 0.001f) return;
        float f = spriteFacesRight ? 1f : -1f;
        transform.localScale = new Vector3(dx > 0 ? f : -f, 1f, 1f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            pauseTimer = hitPause;
    }
}