using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 30;

    [Header("Power Up Drop Settings")]
    public GameObject[] powerUpPrefabs; // Dusebilecek guclendirme prefableri
    [Range(0f, 1f)]
    public float dropChance = 0.3f; // %30 dusme sansi

    [Header("Boss Settings")]
    public bool isBoss = false;
    private int maxHealth;

    void Start()
    {
        maxHealth = health;
        
        if (isBoss)
        {
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
            {
                uiManager.ShowBossHealthBar(maxHealth);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (isBoss)
        {
            UIManager uiManager = FindObjectOfType<UIManager>();
            if (uiManager != null)
            {
                uiManager.UpdateBossHealth(health);
            }
        }

        if (health <= 0)
        {
            EnemySpawner spawner = FindObjectOfType<EnemySpawner>();

            if (spawner != null)
            {
                spawner.EnemyKilled();
            }

            TryDropPowerUp();
            Destroy(gameObject);
        }
    }

    private void TryDropPowerUp()
    {
        if (powerUpPrefabs != null && powerUpPrefabs.Length > 0)
        {
            float randomVal = Random.Range(0f, 1f);
            if (randomVal <= dropChance)
            {
                int randomIndex = Random.Range(0, powerUpPrefabs.Length);
                Instantiate(powerUpPrefabs[randomIndex], transform.position, Quaternion.identity);
            }
        }
    }
}
