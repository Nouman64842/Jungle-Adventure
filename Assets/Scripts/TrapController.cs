using UnityEngine;

// Anything that hurts: rock, fence, spikes, swinging log, river, lava
public class TrapController : MonoBehaviour
{
    public int damage = 1;
    public bool sendToCheckpoint;   // tick for river and lava

    // Solid traps
    void OnCollisionEnter(Collision collision)
    {
        Hit(collision.gameObject);
    }

    // Trigger traps
    void OnTriggerEnter(Collider other)
    {
        Hit(other.gameObject);
    }

    void Hit(GameObject other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null) return;   // it was not the player

        health.TakeDamage(damage + GameManager.instance.extraDamage);

        if (sendToCheckpoint) CheckpointManager.instance.SendPlayerToCheckpoint();
    }
}
