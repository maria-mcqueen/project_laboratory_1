using System.Collections;
using UnityEngine;

public class SwordSwing : MonoBehaviour
{
    [SerializeField] private float restAngle = -15f;   // unghiul în repaus (valoarea ta de la Pasul 1)
    [SerializeField] private float attackAngle = -90f; // lama paralelă cu solul
    [SerializeField] private float swingTime = 0.08f;  // cât durează coborârea
    [SerializeField] private float holdTime = 0.1f;    // cât stă jos
    [SerializeField] private float returnTime = 0.15f; // cât durează revenirea

    private bool swinging;

    void Start()
    {
        SetAngle(restAngle);
    }

    // Apelat din PlayerAttack la fiecare atac
    public void Swing()
    {
        if (!swinging && gameObject.activeInHierarchy)
            StartCoroutine(SwingRoutine());
    }

    private IEnumerator SwingRoutine()
    {
        swinging = true;
        yield return Rotate(restAngle, attackAngle, swingTime);   // coboară
        yield return new WaitForSeconds(holdTime);                // stă puțin jos
        yield return Rotate(attackAngle, restAngle, returnTime);  // revine
        swinging = false;
    }

    private IEnumerator Rotate(float from, float to, float time)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            SetAngle(Mathf.Lerp(from, to, t / time));
            yield return null; // așteaptă cadrul următor
        }
        SetAngle(to);
    }

    private void SetAngle(float angle)
    {
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    void OnDisable()
    {
        // dacă sabia e ascunsă în mijlocul atacului, revine la poziția de repaus
        swinging = false;
        SetAngle(restAngle);
    }
}
