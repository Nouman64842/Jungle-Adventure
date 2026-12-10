using UnityEngine;
using UnityEngine.InputSystem;

// A gate that slides into the ground. Attached to: the Door prefab
public class DoorController : MonoBehaviour
{
    public int requiredKeys = 1;
    public bool openedByPuzzle;      // tick if only the levers can open it
    public Transform panel;          // the part that moves
    public float slideDistance = 4.5f;
    public float slideSpeed = 2.5f;

    private bool playerNear;
    private bool isOpen;
    private float moved;

    void Update()
    {
        if (isOpen && moved < slideDistance)
        {
            float step = slideSpeed * Time.deltaTime;
            panel.Translate(0f, -step, 0f);
            moved += step;
        }

        Keyboard keyboard = Keyboard.current;
        if (!playerNear || isOpen || Time.timeScale == 0f || keyboard == null) return;

        if (keyboard.eKey.wasPressedThisFrame)
        {
            if (openedByPuzzle)
                UIManager.instance.ShowMessage("Pull the levers in the order of the jewels above.");
            else if (GameManager.instance.GetKeys() >= requiredKeys)
                Open();
            else
                UIManager.instance.ShowMessage("Locked. You need " + requiredKeys + " key(s).");
        }
    }

    public void Open()
    {
        isOpen = true;
        AudioManager.instance.PlayDoor();
        UIManager.instance.ShowPrompt("");
        UIManager.instance.ShowMessage("The gate is opening!");
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || isOpen) return;
        playerNear = true;
        UIManager.instance.ShowPrompt("Press E to open the gate");
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        UIManager.instance.ShowPrompt("");
    }
}
