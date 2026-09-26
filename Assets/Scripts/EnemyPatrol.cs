using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 2f;

    private Vector3 worldPointA;
    private Vector3 worldPointB;
    private Vector3 target;

    void Start()
    {
        worldPointA = pointA.position;
        worldPointB = pointB.position;
        target = worldPointB;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        float direction = (target - transform.position).x;
        if (direction > 0.01f) transform.localScale = new Vector3(1, 1, 1);
        else if (direction < -0.01f) transform.localScale = new Vector3(-1, 1, 1);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            target = target == worldPointA ? worldPointB : worldPointA;
        }
    }
}
