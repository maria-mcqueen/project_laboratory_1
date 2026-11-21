using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private float turnSpeed = 120f;  // grade pe secundă: cât de strâns te urmărește
    [SerializeField] private float lifetime = 4f;     // după atâtea secunde explodează singură
    [SerializeField] private int damage = 2;          // jumătăți de inimă (2 = o inimă)
    [SerializeField] private LayerMask groundLayer;   // explodează și în sol/pereți
    [SerializeField] private GameObject explosionPrefab;

    private Transform target;
    private Rigidbody2D rb;
    private Vector2 direction;
    private float timer;

    public void Launch(Transform player)
    {
        target = player;
        rb = GetComponent<Rigidbody2D>();
        direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        timer = lifetime;
    }

    void FixedUpdate()
    {
        if (target == null) { Explode(); return; }

        // se întoarce treptat spre jucător (nu instant, ca să o poți evita)
        Vector2 desired = ((Vector2)target.position - rb.position).normalized;
        direction = Vector3.RotateTowards(direction, desired, turnSpeed * Mathf.Deg2Rad * Time.fixedDeltaTime, 0f);

        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

        // desenul are flacăra spre dreapta: îl rotim pe direcția de zbor
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // în sol sau perete?
        if (Physics2D.OverlapCircle(rb.position, 0.1f, groundLayer)) { Explode(); return; }

        timer -= Time.fixedDeltaTime;
        if (timer <= 0f) Explode(); // n-a ajuns la tine: explodează
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(damage);
        Explode();
    }

    public void Explode()
    {
        if (explosionPrefab != null)
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
