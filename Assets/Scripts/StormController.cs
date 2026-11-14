using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal; // pentru Light2D

public class StormController : MonoBehaviour
{
    [Header("Lumina")]
    [SerializeField] private Light2D globalLight;
    [SerializeField] private Color flashColor = new Color(0.8f, 0.87f, 1f); // alb-albăstrui
    [SerializeField] private float nearFlashIntensity = 1.2f;
    [SerializeField] private float farFlashIntensity = 0.4f;

    [Header("Ritm")]
    [SerializeField] private Vector2 timeBetweenStrikes = new Vector2(6f, 15f); // secunde (min, max)
    [SerializeField, Range(0f, 1f)] private float nearChance = 0.35f;          // șansa unui fulger aproape

    [Header("Tunet")]
    [SerializeField] private AudioClip[] thunderClips;
    [SerializeField] private AudioSource nearSource; // pitch 1
    [SerializeField] private AudioSource farSource;  // pitch ~0.8 (mai grav)
    [SerializeField] private float nearVolume = 1f;
    [SerializeField] private float farVolume = 0.45f;
    [SerializeField] private Vector2 nearDelay = new Vector2(0.1f, 0.4f);
    [SerializeField] private Vector2 farDelay = new Vector2(1f, 3f);

    private float baseIntensity;
    private Color baseColor;

    void Start()
    {
        // lumina normală a nivelului (ex. 0.05, albastru-gri), la care revenim după fiecare fulger
        baseIntensity = globalLight.intensity;
        baseColor = globalLight.color;
        StartCoroutine(StormLoop());
    }

    private IEnumerator StormLoop()
    {
        while (true) // furtuna nu se oprește
        {
            yield return new WaitForSeconds(Random.Range(timeBetweenStrikes.x, timeBetweenStrikes.y));

            bool near = Random.value < nearChance;
            StartCoroutine(Thunder(near));               // tunetul pornește în paralel, cu întârziere
            yield return near ? NearFlash() : FarFlash(); // fulgerul
        }
    }

    private IEnumerator NearFlash()
    {
        yield return Flash(nearFlashIntensity, 0.06f);        // prima pâlpâire
        yield return new WaitForSeconds(0.07f);
        yield return Flash(nearFlashIntensity * 0.8f, 0.05f); // a doua, puțin mai slabă
        yield return new WaitForSeconds(0.05f);
        SetLight(nearFlashIntensity, flashColor);             // lumina finală...
        yield return FadeBack(0.4f);                          // ...care se stinge treptat
    }

    private IEnumerator FarFlash()
    {
        SetLight(farFlashIntensity, flashColor);
        yield return FadeBack(0.5f);
    }

    private IEnumerator Flash(float intensity, float duration)
    {
        SetLight(intensity, flashColor);
        yield return new WaitForSeconds(duration);
        SetLight(baseIntensity, baseColor);
    }

    private IEnumerator FadeBack(float time)
    {
        float startIntensity = globalLight.intensity;
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            float k = t / time;
            globalLight.intensity = Mathf.Lerp(startIntensity, baseIntensity, k);
            globalLight.color = Color.Lerp(flashColor, baseColor, k);
            yield return null;
        }
        SetLight(baseIntensity, baseColor);
    }

    private void SetLight(float intensity, Color color)
    {
        globalLight.intensity = intensity;
        globalLight.color = color;
    }

    private IEnumerator Thunder(bool near)
    {
        if (thunderClips == null || thunderClips.Length == 0) yield break;

        Vector2 delay = near ? nearDelay : farDelay;
        yield return new WaitForSeconds(Random.Range(delay.x, delay.y)); // lumina vine înaintea sunetului

        AudioClip clip = thunderClips[Random.Range(0, thunderClips.Length)];
        AudioSource source = near ? nearSource : farSource;
        source.PlayOneShot(clip, near ? nearVolume : farVolume);
    }
}
