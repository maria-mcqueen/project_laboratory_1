using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected int damageAmount = 2;
    [SerializeField] protected float bounceForce = 4f;

    protected bool IsPlayer(Collision2D collision)
    {
        return collision.gameObject.CompareTag("Player");
    }

    protected void DamagePlayer(Collision2D collision, float customBounce)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        playerHealth.TakeDamage(damageAmount);

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        bool isAbove = collision.transform.position.y > transform.position.y;
        if (isAbove)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, customBounce);
        }
    }
}
