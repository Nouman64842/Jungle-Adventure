using UnityEngine;

// A flag that saves progress. Attached to: the Checkpoint prefab
public class Checkpoint : MonoBehaviour
{
    public Transform spawnPoint;
    public Renderer flag;
    public Material activeMaterial;
    [TextArea] public string objective;   // shown on the HUD from now on

    private bool activated;

    void OnTriggerEnter(Collider other)
    {
        if (activated || !other.CompareTag("Player")) return;

        activated = true;
        flag.sharedMaterial = activeMaterial;
        CheckpointManager.instance.SetCheckpoint(spawnPoint.position);
        UIManager.instance.SetObjective(objective);
        UIManager.instance.ShowMessage("Checkpoint saved!");
        AudioManager.instance.PlayCheckpoint();
    }
}
