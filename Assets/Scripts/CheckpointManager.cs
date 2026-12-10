using UnityEngine;

// Lives and respawning. Attached to: Game Managers/Checkpoint Manager
public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager instance;

    public int lives = 3;
    public PlayerController player;
    public PlayerHealth health;
    public Animator animator;

    private Vector3 respawnPosition;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        respawnPosition = player.transform.position;   // the start is the first checkpoint
        UIManager.instance.UpdateLives(lives);
    }

    public void SetCheckpoint(Vector3 position)
    {
        respawnPosition = position;
    }

    public void SendPlayerToCheckpoint()
    {
        player.Respawn(respawnPosition);
    }

    public void LoseLife()
    {
        lives--;
        UIManager.instance.UpdateLives(lives);
        player.StopMoving();

        if (lives <= 0) GameManager.instance.LoseGame();
        else Invoke(nameof(Revive), 2f);   // time to see the death animation
    }

    void Revive()
    {
        SendPlayerToCheckpoint();
        health.Restore();
        animator.SetTrigger("Revive");
        player.AllowMoving();
        UIManager.instance.ShowMessage("Back to the last checkpoint");
    }
}
