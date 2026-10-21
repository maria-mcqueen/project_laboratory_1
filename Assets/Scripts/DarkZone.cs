using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DarkZone : MonoBehaviour
{
    [SerializeField] private Light2D globalLight;
    [SerializeField] private float darkIntensity = 0.15f;
    [SerializeField] private float fadeSpeed = 2f;

    [Header("Gradient pe adâncime (opțional)")]
    [SerializeField] private bool useDepthGradient = false;
    [SerializeField] private Transform topPoint;      // aici lumina e încă normală
    [SerializeField] private Transform bottomPoint;   // aici e cel mai întuneric

    private float normalIntensity;
    private Transform player;
    private bool active;

    void Start()
    {
        normalIntensity = globalLight.intensity;
    }

    void Update()
    {
        if (!active) return;

        float target = normalIntensity;
        if (player != null)
        {
            target = darkIntensity;
            if (useDepthGradient)
            {
                float t = Mathf.InverseLerp(
                    topPoint.position.y, bottomPoint.position.y, player.position.y);
                target = Mathf.Lerp(normalIntensity, darkIntensity, t);
            }
        }

        globalLight.intensity = Mathf.MoveTowards(
            globalLight.intensity, target, fadeSpeed * Time.deltaTime);

        // am revenit la normal după ce am ieșit: nu mai lucrăm
        if (player == null && Mathf.Approximately(globalLight.intensity, normalIntensity))
            active = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        player = other.transform;
        active = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        player = null;
        active = true;   // continuăm până lumina revine la normal
    }
}