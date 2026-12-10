using UnityEngine;

// Restores health. Attached to: the HealthPickup prefab
public class HealthPickup : MonoBehaviour
{
    public int healAmount = 1;
    public float spinSpeed = 60f;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        HealthManager health = other.GetComponent<HealthManager>();
        if (health != null && health.Heal(healAmount))
        {
            AudioManager.instance.PlayCollect();
            Destroy(gameObject);
        }
    }
}
