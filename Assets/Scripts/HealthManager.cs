using UnityEngine;

// Player health. Attached to: Player/Adventurer
public class HealthManager : MonoBehaviour
{
    public int maxHealth = 5;
    public float safeTimeAfterHit = 1.5f;   // no damage again during this time

    public PlayerController player;
    public Animator animator;

    private int currentHealth;
    private float safeUntil;

    void Start()
    {
        currentHealth = maxHealth;
        UIManager.instance.UpdateHealth(currentHealth, maxHealth);
    }

    // Returns true if damage was really taken
    public bool TakeDamage(int amount)
    {
        if (currentHealth <= 0 || Time.time < safeUntil) return false;

        safeUntil = Time.time + safeTimeAfterHit;
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        UIManager.instance.UpdateHealth(currentHealth, maxHealth);
        AudioManager.instance.PlayHurt();

        if (currentHealth == 0)
        {
            animator.SetTrigger("Die");
            player.StopMoving();
            GameManager.instance.LoseGame();
        }
        else
        {
            animator.SetTrigger("Hurt");
        }
        return true;
    }

    // Returns false if health is already full
    public bool Heal(int amount)
    {
        if (currentHealth <= 0 || currentHealth >= maxHealth) return false;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UIManager.instance.UpdateHealth(currentHealth, maxHealth);
        return true;
    }
}
