using UnityEngine;

public class EnemyStomp : MonoBehaviour
{
    [SerializeField] private float bounceForce = 8f;
    [SerializeField] private int damageAmount = 2; // 2 = o inimă întreagă, 1 = jumătate

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

        bool isAbove = collision.transform.position.y > transform.position.y;
        bool isFalling = playerRb.linearVelocity.y <= 0.1f;

        if (isAbove && isFalling)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
            Destroy(gameObject);
        }
        else
        {
            PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            playerHealth.TakeDamage(damageAmount);
        }
    }
}
