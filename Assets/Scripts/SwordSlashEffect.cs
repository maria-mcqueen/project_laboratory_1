using UnityEngine;

public class SlashEffect : MonoBehaviour
{
    [SerializeField] private float duration = 0.4f; // cât durează animația (cadre / Samples)

    private float timer;

    // Apelat din PlayerAttack la fiecare atac
    public void Play()
    {
        gameObject.SetActive(false); // dacă rula deja, o repornim de la început
        gameObject.SetActive(true);
    }

    void OnEnable()
    {
        timer = duration;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
            gameObject.SetActive(false); // se ascunde singur după animație
    }
}
