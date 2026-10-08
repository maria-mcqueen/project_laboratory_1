using UnityEngine;
using Unity.Cinemachine;

public class Pipe : MonoBehaviour
{
    [SerializeField] private Transform destination;
    [SerializeField] private bool requireDownPress = true;

    private static float lastTeleportTime = -999f;
    private Transform playerInside;

    // La fiecare pornire a jocului, ștergem valoarea veche
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        lastTeleportTime = -999f;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInside = other.transform;

        // Țevile automate au o pauză, ca să nu te trimită înapoi imediat
        if (!requireDownPress && Time.time - lastTeleportTime > 0.5f)
            Teleport();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = null;
    }

    void Update()
    {
        if (playerInside == null || !requireDownPress) return;

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            Teleport();
    }

    void Teleport()
    {
        lastTeleportTime = Time.time;

        Transform player = playerInside;
        playerInside = null;

        Vector3 delta = destination.position - player.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rb.position = destination.position;
        rb.linearVelocity = Vector2.zero;
        player.position = destination.position;

        CinemachineCamera cam = FindFirstObjectByType<CinemachineCamera>();
        if (cam != null) cam.OnTargetObjectWarped(player, delta);
    }
}