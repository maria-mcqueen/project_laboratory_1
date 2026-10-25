using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrulare")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float waitTime = 0f;           // pauza la capete, în secunde
    [SerializeField] private bool spriteFacesRight = true;  // în ce parte privește desenul original

    [Header("Opriri aleatorii")]
    [SerializeField] private bool randomStops = false;
    [SerializeField] private Vector2 walkTimeRange = new Vector2(2f, 5f);   // cât merge între opriri (min, max)
    [SerializeField] private Vector2 pauseTimeRange = new Vector2(0.5f, 2f); // cât stă la o oprire (min, max)

    private Vector3 worldPointA;
    private Vector3 worldPointB;
    private Vector3 target;

    private float waitTimer;      // cât mai stă pe loc (pauză la capăt sau oprire aleatorie)
    private float nextStopTimer;  // cât mai merge până la următoarea oprire aleatorie
    private Animator animator;
    private bool hasSpeedParam;

    void Start()
    {
        worldPointA = pointA.position;
        worldPointB = pointB.position;
        target = worldPointB;

        if (randomStops)
            nextStopTimer = Random.Range(walkTimeRange.x, walkTimeRange.y);

        // Animator-ul e opțional: inamicii vechi pot să nu aibă parametrul Speed
        animator = GetComponent<Animator>();
        if (animator != null)
        {
            foreach (AnimatorControllerParameter p in animator.parameters)
                if (p.name == "Speed") hasSpeedParam = true;
        }
    }

    void Update()
    {
        if (waitTimer > 0f)
        {
            // stă pe loc (la capăt sau la o oprire aleatorie)
            waitTimer -= Time.deltaTime;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

            float direction = (target - transform.position).x;
            float facing = spriteFacesRight ? 1f : -1f;
            if (direction > 0.01f) transform.localScale = new Vector3(facing, 1, 1);
            else if (direction < -0.01f) transform.localScale = new Vector3(-facing, 1, 1);

            if (Vector3.Distance(transform.position, target) < 0.1f)
            {
                // a ajuns la capăt: se întoarce și face pauza fixă
                target = target == worldPointA ? worldPointB : worldPointA;
                waitTimer = waitTime;
            }
            else if (randomStops)
            {
                // pe drum: numără până la următoarea oprire aleatorie
                nextStopTimer -= Time.deltaTime;
                if (nextStopTimer <= 0f)
                {
                    waitTimer = Random.Range(pauseTimeRange.x, pauseTimeRange.y);
                    nextStopTimer = Random.Range(walkTimeRange.x, walkTimeRange.y);
                }
            }
        }

        if (hasSpeedParam)
            animator.SetFloat("Speed", waitTimer > 0f ? 0f : speed);
    }
}
