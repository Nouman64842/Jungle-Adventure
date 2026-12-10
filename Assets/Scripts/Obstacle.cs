using UnityEngine;

// Anything that hurts: rock, barrier, spikes, river
public class Obstacle : MonoBehaviour
{
    public int damage = 1;
    public Transform respawnPoint;   // only for the river; leave empty otherwise

    // Solid obstacles (rock, barrier)
    void OnCollisionEnter(Collision collision)
    {
        Hit(collision.gameObject);
    }

    // Trigger obstacles (spikes, water)
    void OnTriggerEnter(Collider other)
    {
        Hit(other.gameObject);
    }

    void Hit(GameObject other)
    {
        HealthManager health = other.GetComponent<HealthManager>();
        if (health == null) return;   // it was not the player

        health.TakeDamage(damage + GameManager.instance.extraDamage);

        if (respawnPoint != null)
            other.GetComponent<PlayerController>().Respawn(respawnPoint.position);
    }
}
