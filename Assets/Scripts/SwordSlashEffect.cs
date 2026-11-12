using UnityEngine;

public class SlashEffect : MonoBehaviour
{
    [SerializeField] private float duration = 0.4f;
    [Tooltip("Element 0 = nivel 1 (controller-ul portocaliu), 1 = nivel 2 (override verde) ...")]
    [SerializeField] private RuntimeAnimatorController[] levelControllers;

    private float timer;

    // Apelat din PlayerAttack la fiecare atac, cu nivelul sabiei
    public void Play(int level)
    {
        int index = level - 1;
        if (levelControllers != null && index >= 0 && index < levelControllers.Length
            && levelControllers[index] != null)
        {
            GetComponent<Animator>().runtimeAnimatorController = levelControllers[index];
        }

        gameObject.SetActive(false); // repornire de la început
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
            gameObject.SetActive(false);
    }
}
