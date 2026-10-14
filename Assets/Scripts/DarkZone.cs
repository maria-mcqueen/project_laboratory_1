using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DarkZone : MonoBehaviour
{
    [SerializeField] private Light2D globalLight;
    [SerializeField] private float darkIntensity = 0f;
    [SerializeField] private float fadeSpeed = 2f;

    private float normalIntensity;
    private float targetIntensity;

    void Start()
    {
        normalIntensity = globalLight.intensity;
        targetIntensity = normalIntensity;
    }

    void Update()
    {
        globalLight.intensity = Mathf.MoveTowards(
            globalLight.intensity, targetIntensity, fadeSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) targetIntensity = darkIntensity;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) targetIntensity = normalIntensity;
    }
}

