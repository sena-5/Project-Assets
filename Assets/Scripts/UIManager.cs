using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI enemyText;
    public TMP_Text healthText;
    public Slider healthSlider; // Görsel Can Barı Slider'ı
    
    [Header("Boss UI Settings")]
    public Slider bossHealthSlider; // Boss Can Barı Slider'ı
    
    public GameObject gameOverText;
    public GameObject winText;
    public GameObject restartButton;

    private int score = 0;

    void Start()
    {
        Time.timeScale = 1f; // Restart durumunda zamanı sıfırla (vurma/animasyon hatalarını çözmek için)
        UpdateUI(3);

        if (gameOverText != null)
            gameOverText.SetActive(false);

        if (winText != null)
            winText.SetActive(false);

        if (restartButton != null)
            restartButton.SetActive(false);

        if (bossHealthSlider != null)
            bossHealthSlider.gameObject.SetActive(false); // Başlangıçta gizli
    }

    public void AddScore(int value)
    {
        score += value;

        if (scoreText != null)
            scoreText.text = "Skor: " + score;
    }

    public void UpdateUI(int remainingEnemies)
    {
        if (scoreText != null)
            scoreText.text = "Skor: " + score;

        if (enemyText != null)
            enemyText.text = "Kalan Düşman: " + remainingEnemies;
    }

    public void UpdateHealth(int health, int maxHealth)
    {
        if (healthText != null)
            healthText.text = "Can: " + health;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = health;
        }
    }

    public void ShowBossHealthBar(int maxHealth)
    {
        if (bossHealthSlider != null)
        {
            bossHealthSlider.gameObject.SetActive(true);
            bossHealthSlider.maxValue = maxHealth;
            bossHealthSlider.value = maxHealth;
        }
    }

    public void UpdateBossHealth(int health)
    {
        if (bossHealthSlider != null)
        {
            bossHealthSlider.value = health;
            if (health <= 0)
            {
                bossHealthSlider.gameObject.SetActive(false);
            }
        }
    }

    public void ShowGameOver()
    {
        if (gameOverText != null)
            gameOverText.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(true);
    }

    public void ShowWin()
    {
        if (winText != null)
        {
            winText.SetActive(true);

            TMP_Text winTMP = winText.GetComponent<TMP_Text>();

            if (winTMP != null)
                winTMP.text = "Tebrikler! Prensesi Kurtardın!";
        }

        if (restartButton != null)
            restartButton.SetActive(true);
    }
}
