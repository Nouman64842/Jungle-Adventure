using UnityEngine;

// Checks the lever order. Attached to: Interactables/Lever Puzzle
public class LeverPuzzle : MonoBehaviour
{
    public int[] correctOrder = { 2, 1, 3 };   // lever numbers
    public Lever[] levers;
    public DoorController door;

    private int step;

    public void LeverPulled(int leverNumber)
    {
        if (leverNumber == correctOrder[step])
        {
            step++;
            if (step == correctOrder.Length) door.Open();
        }
        else
        {
            step = 0;
            foreach (Lever lever in levers) lever.ResetLever();
            UIManager.instance.ShowMessage("Wrong order! Look at the jewels above the gate.");
        }
    }
}
