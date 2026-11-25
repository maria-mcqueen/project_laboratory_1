using UnityEngine;

public class HidingSpot : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHide hide = other.GetComponent<PlayerHide>();
        if (hide != null) hide.EnterBush();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        PlayerHide hide = other.GetComponent<PlayerHide>();
        if (hide != null) hide.ExitBush();
    }
}
