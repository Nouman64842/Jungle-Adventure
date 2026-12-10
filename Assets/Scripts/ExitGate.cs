using UnityEngine;

// The finish. Attached to: Gameplay Objects/Jungle Exit
public class ExitGate : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.instance.HasEnoughTreasure())
            GameManager.instance.WinGame();
        else
            UIManager.instance.ShowMessage("Exit locked! Collect more gems.");
    }
}
