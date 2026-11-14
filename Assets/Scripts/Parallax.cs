using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Tooltip("0 = se mișcă odată cu lumea (aproape), 1 = stă fix pe ecran (foarte departe)")]
    [SerializeField] private float factorX = 0.5f;
    [SerializeField] private float factorY = 0.9f; // pe verticală fundalul se mișcă puțin

    private Transform cam;
    private Vector3 startPos;
    private Vector3 camStart;

    void Start()
    {
        cam = Camera.main.transform;
        startPos = transform.position;
        camStart = cam.position;
    }

    void LateUpdate()
    {
        Vector3 moved = cam.position - camStart;
        transform.position = new Vector3(
            startPos.x + moved.x * factorX,
            startPos.y + moved.y * factorY,
            startPos.z);
    }
}

