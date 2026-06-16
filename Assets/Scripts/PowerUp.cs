using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { HealthPotion, SpeedBoost, DamageMultiplier }
    
    [Header("Power Up Configuration")]
    public PowerUpType type = PowerUpType.HealthPotion;
    public float value = 20f;      // Can yenileme miktari veya artis katsayisi (orn: 1.5 = %50)
    public float duration = 5f;    // Efekt suresi (Saniye)

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ApplyEffect(other.gameObject);
            Destroy(gameObject); // Objekiyi sahneden sil
        }
    }

    private void ApplyEffect(GameObject player)
    {
        switch (type)
        {
            case PowerUpType.HealthPotion:
                PlayerHealth health = player.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    health.currentHealth = Mathf.Min(health.currentHealth + (int)value, health.maxHealth);
                    
                    // Arayuzu guncelle
                    UIManager ui = FindObjectOfType<UIManager>();
                    if (ui != null)
                    {
                        ui.UpdateHealth(health.currentHealth, health.maxHealth);
                    }
                }
                break;

            case PowerUpType.SpeedBoost:
                PlayerMovement movement = player.GetComponent<PlayerMovement>();
                if (movement != null)
                {
                    movement.ApplySpeedBoost(value, duration);
                }
                break;

            case PowerUpType.DamageMultiplier:
                PlayerAttack attack = player.GetComponent<PlayerAttack>();
                if (attack != null)
                {
                    attack.ApplyDamageMultiplier(value, duration);
                }
                break;
        }
    }
}
