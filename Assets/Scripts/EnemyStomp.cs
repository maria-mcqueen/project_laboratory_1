using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float bounceForce = 8f;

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
            Debug.Log("Player atins din lateral — aici legăm death screen-ul la pasul următor");
        }
    }
}
