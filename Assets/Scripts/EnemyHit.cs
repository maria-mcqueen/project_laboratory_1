using UnityEngine;

public class EnemySword : EnemyBase
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsPlayer(collision)) return;
        DamagePlayer(collision, bounceForce);
    }
}