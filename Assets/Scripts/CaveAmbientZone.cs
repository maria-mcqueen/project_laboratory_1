using UnityEngine;

public class AmbientZone : MonoBehaviour
{
    [SerializeField] private AudioSource outsideSource;   // AmbientMusic
    [SerializeField] private AudioSource insideSource;    // CaveAmbient
    [SerializeField, Range(0f, 1f)] private float outsideVolume = 0.4f;
    [SerializeField, Range(0f, 1f)] private float insideVolume = 0.4f;
    [SerializeField] private float fadeSpeed = 1f;

    private bool playerInside;

    void Start()
    {
        outsideSource.volume = outsideVolume;
        insideSource.volume = 0f;
    }

    void Update()
    {
        float outsideTarget = playerInside ? 0f : outsideVolume;
        float insideTarget = playerInside ? insideVolume : 0f;

        outsideSource.volume = Mathf.MoveTowards(
            outsideSource.volume, outsideTarget, fadeSpeed * Time.deltaTime);
        insideSource.volume = Mathf.MoveTowards(
            insideSource.volume, insideTarget, fadeSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }
}
