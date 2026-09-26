using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Vector3 worldPointA;
    private Vector3 worldPointB;
    private Vector3 target;
    public Vector2 Velocity { get; private set; }

    void Start()
    {
        // reținem pozițiile din lume o singură dată, înainte să înceapă mișcarea
        worldPointA = pointA.position;
        worldPointB = pointB.position;
        target = worldPointB;
    }

    void Update()
    {
        Vector3 previousPosition = transform.position;

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        Velocity = (transform.position - previousPosition) / Time.deltaTime;

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            target = target == worldPointA ? worldPointB : worldPointA;
        }
    }
}
