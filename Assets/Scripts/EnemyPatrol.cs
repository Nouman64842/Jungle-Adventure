using UnityEngine;

// Walks left and right. Jump on top to defeat it. Attached to: Enemy prefab
public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 3f;   // how far to each side
    public int damage = 1;
    public int stompScore = 25;

    private Vector3 startPosition;
    private int direction = 1;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float step = speed * GameManager.instance.enemySpeedMultiplier * Time.deltaTime;
        transform.position += Vector3.right * direction * step;

        float offset = transform.position.x - startPosition.x;
        if (offset >= patrolDistance) direction = -1;
        if (offset <= -patrolDistance) direction = 1;

        transform.rotation = Quaternion.LookRotation(Vector3.right * direction);
    }

    void OnTriggerEnter(Collider other)
    {
        HealthManager health = other.GetComponent<HealthManager>();
        if (health == null) return;

        // Falling onto the enemy from above = stomp
        bool fromAbove = other.attachedRigidbody.linearVelocity.y < -0.5f
                         && other.transform.position.y > transform.position.y + 0.4f;

        if (fromAbove)
        {
            other.GetComponent<PlayerController>().Bounce();
            GameManager.instance.AddScore(stompScore);
            AudioManager.instance.PlayCollect();
            Destroy(gameObject);
        }
        else
        {
            health.TakeDamage(damage + GameManager.instance.extraDamage);
        }
    }
}
