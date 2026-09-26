using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private int coinsRequired = 5;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Collider2D doorCollider;
    private bool isOpen = false;

    void Start()
    {
        doorCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (!isOpen && GameManager.Instance.score >= coinsRequired)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        isOpen = true;
        doorCollider.enabled = false;
        spriteRenderer.color = new Color(1f, 1f, 1f, 0.3f);
    }
}
