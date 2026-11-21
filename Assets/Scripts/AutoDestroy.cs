using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.5f; // cât durează animația

    void Start()
    {
        Destroy(gameObject, lifetime); // se șterge singur după animație
    }
}