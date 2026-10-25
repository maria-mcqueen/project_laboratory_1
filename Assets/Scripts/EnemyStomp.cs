using UnityEngine;

public class EnemyStomp : EnemyBase
{
    [SerializeField] private float stompBounceForce = 8f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsPlayer(collision)) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        bool isAbove = IsPlayerAbove(collision);
        bool isFalling = playerRb.linearVelocity.y <= 0.1f;

        if (isAbove && isFalling)
        {
            playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, stompBounceForce);
            GameManager.Instance.RemoveObject(gameObject);
        }
        else
        {
            DamagePlayer(collision, bounceForce);
        }
    }
}
