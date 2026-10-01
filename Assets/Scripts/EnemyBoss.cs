using UnityEngine;

public class EnemyBoss : MonoBehaviour
{
    [SerializeField] private int maxHealth = 10;
    [SerializeField] private int contactDamage = 2;
    [SerializeField] private float knockbackForce = 4f;

    private int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
        // aici legăm mai târziu: ecran de victorie, deschidere ușă finală etc.
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        playerHealth.TakeDamage(contactDamage);

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        Vector2 direction = (collision.transform.position - transform.position).normalized;
        playerRb.linearVelocity = new Vector2(direction.x * knockbackForce, playerRb.linearVelocity.y);
    }
}