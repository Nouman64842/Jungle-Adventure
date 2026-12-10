using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Win or Game Over screen. Attached to: Canvas (Result scene)
public class ResultScreen : MonoBehaviour
{
    public Text titleText;
    public Text detailsText;
    public Text restartButtonText;
    public Color winColor = new Color(1f, 0.82f, 0.25f);
    public Color loseColor = new Color(1f, 0.4f, 0.35f);

    void Start()
    {
        Time.timeScale = 1f;
        titleText.text = GameManager.playerWon ? "TREASURE DISCOVERED!" : "GAME OVER";
        restartButtonText.text = GameManager.playerWon ? "Play Again" : "Retry";
        titleText.color = GameManager.playerWon ? winColor : loseColor;
        string story = GameManager.playerWon ? "You found the lost treasure of the jungle."
                                             : "The jungle was too dangerous this time.";
        detailsText.text = story + "\n\nFinal score: " + GameManager.finalScore +
                           "\nCoins: " + GameManager.finalCoins + "    Gems: " + GameManager.finalGems;
    }

    public void Restart()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
