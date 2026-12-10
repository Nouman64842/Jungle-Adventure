using UnityEngine;

// A key. Attached to: the Key prefab
public class KeyPickup : MonoBehaviour
{
    public float spinSpeed = 70f;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.instance.CollectKey();
        AudioManager.instance.PlayCheckpoint();
        Destroy(gameObject);
    }
}
