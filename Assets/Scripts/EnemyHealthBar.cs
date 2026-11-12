using UnityEngine;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Transform fillPivot; // se scalează pe X după viața rămasă

    public void Show(float fraction)
    {
        gameObject.SetActive(true);
        fillPivot.localScale = new Vector3(Mathf.Clamp01(fraction), 1f, 1f);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        // Inamicul se întoarce cu Scale X = -1, iar bara s-ar oglindi odată cu el
        // (s-ar goli din partea greșită). O întoarcem înapoi.
        float parentSign = Mathf.Sign(transform.parent.lossyScale.x);
        transform.localScale = new Vector3(parentSign, 1f, 1f);
    }
}
