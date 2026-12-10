using UnityEngine;
using UnityEngine.InputSystem;

// A locked treasure chest. Attached to: the TreasureChest prefab
public class ChestController : MonoBehaviour
{
    public int requiredKeys = 0;
    public int requiredGems = 0;
    public int reward = 100;
    public bool isFinalChest;
    public Transform lid;
    public GameObject treasure;   // gold shown when open

    private bool playerNear;
    private bool isOpen;

    void Update()
    {
        if (isOpen)
        {
            // lid swings open and the treasure rises
            lid.localRotation = Quaternion.Slerp(lid.localRotation, Quaternion.Euler(110f, 0f, 0f), 3f * Time.deltaTime);
            float riseTo = isFinalChest ? 2.2f : 0.9f;
            treasure.transform.localPosition = Vector3.Lerp(treasure.transform.localPosition,
                                                            new Vector3(0f, riseTo, 0f), Time.deltaTime);
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (!playerNear || Time.timeScale == 0f || keyboard == null) return;

        if (keyboard.eKey.wasPressedThisFrame) TryOpen();
    }

    void TryOpen()
    {
        if (GameManager.instance.GetKeys() < requiredKeys || GameManager.instance.GetGems() < requiredGems)
        {
            UIManager.instance.ShowMessage("Locked. Needs " + requiredKeys + " key(s) and " + requiredGems + " gem(s).");
            return;
        }

        isOpen = true;
        treasure.SetActive(true);
        GameManager.instance.AddScore(reward);
        AudioManager.instance.PlayDoor();
        UIManager.instance.ShowPrompt("");

        if (isFinalChest)
        {
            UIManager.instance.ShowMessage("THE LOST TREASURE IS YOURS!");
            FindAnyObjectByType<PlayerController>().StopMoving();
            GameManager.instance.WinGame();
        }
        else
        {
            UIManager.instance.ShowMessage("Bonus treasure! +" + reward);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isOpen) return;
        playerNear = true;
        UIManager.instance.ShowPrompt("Press E to open the chest");
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        UIManager.instance.ShowPrompt("");
    }
}
