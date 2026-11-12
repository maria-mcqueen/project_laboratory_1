using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.6f;
    [SerializeField] private LayerMask enemyLayer;

    // [SerializeField] private int attackDamage = 1;

    [SerializeField] private SlashEffect slashEffect;

    [Header("Sabie")]
    [SerializeField] private SwordSwing sword;     // sabia din mână (copil al lui Player)
    [SerializeField] private bool hasSword = false; // bifat = pornește cu sabia (util la teste)
    public bool HasSword => hasSword; // alte scripturi pot întreba, dar nu pot modifica


    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        SetSword(hasSword); // arată sau ascunde sabia la pornire
    }

    void Update()
    {
        if (hasSword && Input.GetButtonDown("Fire1"))
        {
            Attack();
        }
    }

    // Apelat de SwordPickup: true = a luat sabia, false = a pierdut-o (respawn)
    public void SetSword(bool value)
    {
        hasSword = value;
        if (sword != null) sword.gameObject.SetActive(value);
    }

    private void Attack()
    {
        animator.SetTrigger("Attack");
        AudioManager.Instance.PlaySword();
        if (slashEffect != null) slashEffect.Play(SwordUpgrade.Level);
        if (sword != null) sword.Swing();

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyBoss boss = enemy.GetComponent<EnemyBoss>();
            if (boss != null)
            {
                boss.TakeDamage(SwordUpgrade.Damage);
                continue; // boss-ul are deocamdată sistemul lui
            }

            EnemyBase enemyBase = enemy.GetComponent<EnemyBase>();
            if (enemyBase != null)
                enemyBase.ReceiveHit(SwordUpgrade.Damage);
            else
                GameManager.Instance.RemoveObject(enemy.gameObject); // inamici fără EnemyBase, ca înainte
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}

