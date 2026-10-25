using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected int damageAmount = 2;
    [SerializeField] protected float bounceForce = 4f;
    [SerializeField] protected float stompTolerance = 0.2f; // cât pot intra tălpile în capul inamicului la aterizare

    protected bool IsPlayer(Collision2D collision)
    {
        return collision.gameObject.CompareTag("Player");
    }

    // Jucătorul e "deasupra" dacă tălpile lui sunt la nivelul capului inamicului.
    // Folosește marginile collider-elor, nu centrele, deci nu depinde de pivot sau orientare.
    protected bool IsPlayerAbove(Collision2D collision)
    {
        float playerFeet = collision.collider.bounds.min.y;     // marginea de jos a jucătorului
        float enemyHead = collision.otherCollider.bounds.max.y; // marginea de sus a inamicului
        return playerFeet > enemyHead - stompTolerance;
    }

    protected void DamagePlayer(Collision2D collision, float customBounce)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        playerHealth.TakeDamage(damageAmount);

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (IsPlayerAbove(collision))
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, customBounce);
        }
    }
}
