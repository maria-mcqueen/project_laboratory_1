using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected int damageAmount = 2;
    [SerializeField] protected float bounceForce = 4f;
    [SerializeField] protected float stompTolerance = 0.2f;

    [Header("Viață")]
    [SerializeField] protected int hitPoints = 1;   // câtă viață are (1 = moare din prima)
    [SerializeField] protected GameObject deathEffect; // efect la moarte (opțional)
    protected int currentHitPoints;

    private EnemyHealthBar healthBar;
    private EnemyHealthBar HealthBar
    {
        get
        {
            // caută bara printre copii, chiar dacă e dezactivată (true)
            if (healthBar == null) healthBar = GetComponentInChildren<EnemyHealthBar>(true);
            return healthBar;
        }
    }

    // La pornire și la fiecare respawn: viața plină, bara ascunsă
    protected virtual void OnEnable()
    {
        currentHitPoints = hitPoints;
        if (HealthBar != null) HealthBar.Hide();
    }

    // Apelat de sabie și de stomp
    // Apelat de sabie și de stomp
    public void ReceiveHit(int damage)
    {
        currentHitPoints -= damage;
        if (currentHitPoints <= 0)
        {
            if (deathEffect != null)
                Instantiate(deathEffect, transform.position, Quaternion.identity);
            GameManager.Instance.RemoveObject(gameObject); // moare, reapare la respawn
            return;
        }
        // nou: actualizează bara doar dacă e deja vizibilă (după ce te-a lovit el)
        if (HealthBar != null && HealthBar.gameObject.activeSelf)
            HealthBar.Show((float)currentHitPoints / hitPoints);
    }


    protected bool IsPlayer(Collision2D collision)
    {
        return collision.gameObject.CompareTag("Player");
    }

    protected bool IsPlayerAbove(Collision2D collision)
    {
        float playerFeet = collision.collider.bounds.min.y;
        float enemyHead = collision.otherCollider.bounds.max.y;
        return playerFeet > enemyHead - stompTolerance;
    }

    protected void DamagePlayer(Collision2D collision, float customBounce)
    {
        // nou: când inamicul te lovește, îi apare bara de viață
        if (HealthBar != null) HealthBar.Show((float)currentHitPoints / hitPoints);

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        playerHealth.TakeDamage(damageAmount);

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        if (IsPlayerAbove(collision))
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, customBounce);
        }
    }
}