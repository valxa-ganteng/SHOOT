using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int scoreValue = 100;
    public bool isPlayer = false;

    public UnityEvent<int, int> onHealthChanged;
    public UnityEvent onDeath;

    private ShootAndHidePlayer playerController;

    void Awake()
    {
        currentHealth = maxHealth;
        if (isPlayer)
        {
            playerController = GetComponent<ShootAndHidePlayer>();
        }
        onHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        // Jika pemain sedang berlindung, kurangi damage jadi 0 (kebal di balik tembok)
        if (isPlayer && playerController != null && playerController.isInCover)
        {
            return;
        }

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        onHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        onDeath?.Invoke();

        if (isPlayer)
        {
            if (ScoreAndGameManager.Instance != null)
            {
                ScoreAndGameManager.Instance.TriggerGameOver();
            }
        }
        else
        {
            if (ScoreAndGameManager.Instance != null)
            {
                ScoreAndGameManager.Instance.AddScore(scoreValue);
            }
            Destroy(gameObject);
        }
    }
}
