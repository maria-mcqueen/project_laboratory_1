using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Color inactiveColor = Color.gray;
    [SerializeField] private Color activeColor = Color.white;

    private bool activated = false;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = inactiveColor;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (activated || !collision.CompareTag("Player")) return;

        activated = true;
        sr.color = activeColor;
        GameManager.Instance.SetCheckpoint(transform.position);
    }
}