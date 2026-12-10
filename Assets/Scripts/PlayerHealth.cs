using UnityEngine;

// Player health (hearts). Attached to: Player/Adventurer
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public float safeTimeAfterHit = 1.5f;   // no damage again during this time
    public Animator animator;

    private int currentHealth;
    private float safeUntil;

    void Start()
    {
        Restore();
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0 || Time.time < safeUntil) return;

        safeUntil = Time.time + safeTimeAfterHit;
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        UIManager.instance.UpdateHealth(currentHealth, maxHealth);
        AudioManager.instance.PlayHurt();

        if (currentHealth == 0)
        {
            animator.SetTrigger("Die");
            CheckpointManager.instance.LoseLife();
        }
        else
        {
            animator.SetTrigger("Hurt");
        }
    }

    // Returns false if health is already full
    public bool Heal(int amount)
    {
        if (currentHealth <= 0 || currentHealth >= maxHealth) return false;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UIManager.instance.UpdateHealth(currentHealth, maxHealth);
        return true;
    }

    public void Restore()
    {
        currentHealth = maxHealth;
        safeUntil = Time.time + safeTimeAfterHit;
        UIManager.instance.UpdateHealth(currentHealth, maxHealth);
    }
}
