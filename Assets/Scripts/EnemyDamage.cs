using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public enum EnemyType { Normal, Fast, Boss }
    public EnemyType enemyType = EnemyType.Normal;

    public float damageCooldown = 1f;
    private float lastDamageTime = 0f;

    private int damage;

    void Start()
    {
        switch (enemyType)
        {
            case EnemyType.Normal:
                damage = 10;
                break;
            case EnemyType.Fast:
                damage = 15;
                break;
            case EnemyType.Boss:
                damage = 35;
                break;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            DealDamage(other);
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (Time.time - lastDamageTime >= damageCooldown)
                DealDamage(other);
        }
    }

    private void DealDamage(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            lastDamageTime = Time.time;
        }
    }
}