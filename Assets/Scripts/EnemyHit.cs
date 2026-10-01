using UnityEngine;

public class EnemyHit : MonoBehaviour
{
    [SerializeField] private float bounceForce = 4f;
    [SerializeField] private int damageAmount = 2;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        playerHealth.TakeDamage(damageAmount);

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        bool isAbove = collision.transform.position.y > transform.position.y;
        if (isAbove)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
        }
    }
}
