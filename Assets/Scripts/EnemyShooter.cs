using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private Fireball fireballPrefab;
    [SerializeField] private Transform firePoint;         // gura (copil al inamicului)
    [SerializeField] private float range = 9f;            // de la ce distanță începe să tragă
    [SerializeField] private float cooldown = 3f;         // secunde între bile
    [SerializeField] private float firstShotDelay = 0.8f; // mică pauză când te observă
    [SerializeField] private bool spriteFacesRight = false;

    private Transform player;
    private EnemyPatrol patrol;
    private Animator animator;
    private bool hasSpeedParam;
    private float timer;
    private bool attacking;
    private PlayerHide playerHide;

    void Awake()
    {
        patrol = GetComponent<EnemyPatrol>();
        animator = GetComponent<Animator>();
        if (animator != null)
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == "Speed") hasSpeedParam = true;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        playerHide = p.GetComponent<PlayerHide>();
    }

    void OnEnable()
    {
        attacking = false;
        if (patrol != null) patrol.enabled = true;
    }

    void Update()
    {
        if (player == null) return;

        //bool inRange = Vector2.Distance(transform.position, player.position) <= range;

        bool hidden = playerHide != null && playerHide.IsHidden;
        bool inRange = !hidden && Vector2.Distance(transform.position, player.position) <= range;

        if (inRange && !attacking) timer = firstShotDelay; // tocmai te-a observat
        attacking = inRange;
        if (patrol != null) patrol.enabled = !attacking;   // stă pe loc cât trage

        if (!attacking) return;

        // stă pe loc (Idle) și se uită spre tine
        if (hasSpeedParam) animator.SetFloat("Speed", 0f);
        float dx = player.position.x - transform.position.x;
        float f = spriteFacesRight ? 1f : -1f;
        transform.localScale = new Vector3(dx > 0 ? f : -f, 1f, 1f);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Fireball fb = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
            fb.Launch(player);
            timer = cooldown;
        }
    }
}