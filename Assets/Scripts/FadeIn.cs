using UnityEngine;

// Simple fade-in for a panel
public class FadeIn : MonoBehaviour
{
    public CanvasGroup group;
    public float duration = 0.4f;

    void OnEnable()
    {
        group.alpha = 0f;
    }

    void Update()
    {
        // unscaled time keeps working while the game is paused
        group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.unscaledDeltaTime / duration);
    }
}
