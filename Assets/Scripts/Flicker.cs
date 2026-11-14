using UnityEngine;
using UnityEngine.Rendering.Universal; // pentru Light2D

public class Flicker : MonoBehaviour
{
    [SerializeField] private float minIntensity = 1.2f;
    [SerializeField] private float maxIntensity = 2f;
    [SerializeField] private float speed = 3f;

    private Light2D light2D;
    private float seed;

    void Start()
    {
        light2D = GetComponent<Light2D>();
        seed = Random.value * 100f; // fiecare copac pâlpâie altfel
    }

    void Update()
    {
        // PerlinNoise dă o variație lină și "naturală", nu sărituri bruște ca Random
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        light2D.intensity = Mathf.Lerp(minIntensity, maxIntensity, n);
    }
}
