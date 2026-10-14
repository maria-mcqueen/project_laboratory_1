using UnityEngine;

public class SunFollow : MonoBehaviour
{
    [SerializeField] private Transform target;   // Player

    private float fixedY;

    void Start()
    {
        fixedY = transform.position.y;   // înălțimea setată de tine în scenă
    }

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = new Vector3(target.position.x, fixedY, 0f);
    }
}