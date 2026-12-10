using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// HUD and pause menu. Attached to: Canvas
public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [Header("HUD")]
    public Text scoreText;
    public Text treasureText;
    public Text healthText;
    public Image healthBar;
    public Text messageText;

    [Header("Panels")]
    public GameObject pausePanel;

    private bool isPaused;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        pausePanel.SetActive(false);
        ShowMessage("Collect the gems, then reach the exit!");
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score: " + score;
    }

    public void UpdateTreasures(int collected, int required)
    {
        treasureText.text = "Gems: " + collected + " / " + required;
    }

    public void UpdateHealth(int current, int max)
    {
        healthText.text = "Health: " + current + " / " + max;
        // the bar is made narrower by moving its right anchor
        healthBar.rectTransform.anchorMax = new Vector2((float)current / max, 1f);
    }

    public void ShowMessage(string message)
    {
        messageText.text = message;
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), 3f);
    }

    void HideMessage()
    {
        messageText.text = "";
    }

    // ----- Buttons -----
    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;   // freezes the game
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay");
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
