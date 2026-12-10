using UnityEngine;

// A coin or gem. Attached to: Coin and Gem prefabs
public class TreasureCollectible : MonoBehaviour
{
    public int value = 10;
    public bool isGem;
    public float spinSpeed = 90f;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.instance.CollectTreasure(value, isGem);
        AudioManager.instance.PlayCollect();
        Destroy(gameObject);
    }
}
