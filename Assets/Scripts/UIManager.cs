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
    public Text coinText;
    public Text gemText;
    public Text keyText;
    public Text livesText;
    public Image[] hearts;
    public Text objectiveText;
    public Text messageText;
    public Text promptText;       // "Press E ..."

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
        promptText.text = "";
        ShowMessage("Welcome to the jungle!");
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void UpdateCounters(int score, int coins, int gems, int keys)
    {
        scoreText.text = "Score: " + score;
        coinText.text = coins.ToString();
        gemText.text = gems.ToString();
        keyText.text = keys + " / 3";
    }

    public void UpdateHealth(int current, int max)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].gameObject.SetActive(i < max);
            hearts[i].color = i < current ? Color.white : new Color(0.2f, 0.2f, 0.2f, 0.8f);
        }
    }

    public void UpdateLives(int lives)
    {
        livesText.text = "Lives: " + lives;
    }

    public void SetObjective(string objective)
    {
        objectiveText.text = objective;
    }

    public void ShowPrompt(string prompt)
    {
        promptText.text = prompt;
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
