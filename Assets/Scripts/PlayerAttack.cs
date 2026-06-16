using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 3f;
    public int damage = 15;
    
    [Header("Attack Cooldown")]
    public float attackCooldown = 0.5f; // Saldirilar arasindaki sure
    private float nextAttackTime = 0f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.time >= nextAttackTime)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Attack();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }

    void Attack()
    {
        // Saldiri animasyonunu tetikle
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            attackRange
        );

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("Düşmana vuruldu!");
            }
        }
    }

    public void ApplyDamageMultiplier(float multiplier, float duration)
    {
        StartCoroutine(DamageMultiplierCoroutine(multiplier, duration));
    }

    private System.Collections.IEnumerator DamageMultiplierCoroutine(float multiplier, float duration)
    {
        int originalDamage = damage;
        damage = Mathf.RoundToInt(damage * multiplier);
        yield return new WaitForSeconds(duration);
        damage = originalDamage;
    }
}
