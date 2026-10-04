using UnityEngine;

public abstract class CollectibleBase : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        OnCollected();
        Destroy(gameObject);
    }

    protected abstract void OnCollected();
}
