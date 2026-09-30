using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHearts = 3; // numărul de inimi afișate, nu jumătăți
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartHalf;
    [SerializeField] private Sprite heartEmpty;
    [SerializeField] private float invulnerabilityDuration = 1f;

    private int currentHealth; // în jumătăți: 1 = jumătate de inimă, 2 = o inimă întreagă
    private bool isInvulnerable = false;
    private float invulnerabilityTimer = 0f;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        currentHealth = maxHearts * 2;
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateHeartsUI();
    }

    void Update()
    {
        if (isInvulnerable)
        {
            invulnerabilityTimer -= Time.deltaTime;

            float alpha = Mathf.PingPong(Time.time * 10f, 1f);
            Color c = spriteRenderer.color;
            spriteRenderer.color = new Color(c.r, c.g, c.b, Mathf.Lerp(0.3f, 1f, alpha));

            if (invulnerabilityTimer <= 0f)
            {
                isInvulnerable = false;
                Color full = spriteRenderer.color;
                spriteRenderer.color = new Color(full.r, full.g, full.b, 1f);
            }
        }
    }

    // amount = câte jumătăți de inimă scade damage-ul (1 = jumătate, 2 = o inimă întreagă)
    public void TakeDamage(int amount)
    {
        if (isInvulnerable) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);
        UpdateHeartsUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            isInvulnerable = true;
            invulnerabilityTimer = invulnerabilityDuration;
        }
    }

    private void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            int heartValue = currentHealth - (i * 2);

            if (heartValue >= 2) hearts[i].sprite = heartFull;
            else if (heartValue == 1) hearts[i].sprite = heartHalf;
            else hearts[i].sprite = heartEmpty;
        }
    }

    public void Die()
    {
        GameManager.Instance.PlayerDied();
    }

    public void ResetHealth()
    {
        currentHealth = maxHearts * 2;
        isInvulnerable = false;
        invulnerabilityTimer = 0f;
        UpdateHeartsUI();

        Color c = spriteRenderer.color;
        spriteRenderer.color = new Color(c.r, c.g, c.b, 1f);
    }
}
