using UnityEngine;

public class EnemyStomp : EnemyBase
{
    [SerializeField] private float stompBounceForce = 8f;
    [SerializeField] private int stompDamage = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsPlayer(collision)) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        bool isAbove = IsPlayerAbove(collision);
        bool isFalling = playerRb.linearVelocity.y <= 0.1f;

        if (isAbove && isFalling)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, stompBounceForce);
            ReceiveHit(stompDamage);
        }
        else
        {
            DamagePlayer(collision, bounceForce);
        }
    }
}
