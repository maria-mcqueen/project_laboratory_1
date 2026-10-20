using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip coinClip;
    [SerializeField] private AudioClip swordClip;
    [SerializeField, Range(0f, 1f)] private float coinVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float swordVolume = 0.6f;

    void Awake()
    {
        Instance = this;
    }

    public void PlayCoin()
    {
        if (coinClip != null) sfxSource.PlayOneShot(coinClip, coinVolume);
    }

    public void PlaySword()
    {
        if (swordClip != null) sfxSource.PlayOneShot(swordClip, swordVolume);
    }
}
