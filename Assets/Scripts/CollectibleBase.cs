using UnityEngine;

public abstract class CollectibleBase : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (!CanCollect(other)) return;   // nou: copilul poate refuza colectarea

        OnCollected();
        GameManager.Instance.RemoveObject(gameObject);
    }

    // Implicit, orice obiect se poate colecta. Copiii pot schimba regula.
    protected virtual bool CanCollect(Collider2D player)
    {
        return true;
    }

    protected abstract void OnCollected();
}
