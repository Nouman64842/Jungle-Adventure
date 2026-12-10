using UnityEngine;
using UnityEngine.InputSystem;

// One lever of the temple puzzle. Attached to: the Lever prefab
public class Lever : MonoBehaviour
{
    public int leverNumber;          // 1, 2 or 3
    public LeverPuzzle puzzle;
    public Transform handle;

    private bool playerNear;
    private bool isPulled;

    void Update()
    {
        float angle = isPulled ? 40f : -40f;
        handle.localRotation = Quaternion.Slerp(handle.localRotation, Quaternion.Euler(angle, 0f, 0f), 8f * Time.deltaTime);

        Keyboard keyboard = Keyboard.current;
        if (!playerNear || isPulled || Time.timeScale == 0f || keyboard == null) return;

        if (keyboard.eKey.wasPressedThisFrame)
        {
            isPulled = true;
            AudioManager.instance.PlayCheckpoint();
            puzzle.LeverPulled(leverNumber);
        }
    }

    public void ResetLever()
    {
        isPulled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = true;
        UIManager.instance.ShowPrompt("Press E to pull the lever");
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerNear = false;
        UIManager.instance.ShowPrompt("");
    }
}
