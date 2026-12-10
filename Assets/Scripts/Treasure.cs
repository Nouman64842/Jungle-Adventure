using UnityEngine;

// A collectable gem. Attached to: the Treasure prefab
public class Treasure : MonoBehaviour
{
    public int value = 10;
    public float spinSpeed = 90f;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
    }

    // Called when something enters our trigger collider
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.instance.CollectTreasure(value);
        AudioManager.instance.PlayCollect();
        Destroy(gameObject);
    }
}
