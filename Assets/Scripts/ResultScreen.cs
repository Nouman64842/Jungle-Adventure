using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Win or Game Over screen. Attached to: Canvas (Result scene)
public class ResultScreen : MonoBehaviour
{
    public Text titleText;
    public Text detailsText;
    public Color winColor = new Color(1f, 0.82f, 0.25f);
    public Color loseColor = new Color(1f, 0.4f, 0.35f);

    void Start()
    {
        Time.timeScale = 1f;
        titleText.text = GameManager.playerWon ? "YOU WIN!" : "GAME OVER";
        titleText.color = GameManager.playerWon ? winColor : loseColor;
        detailsText.text = "Score: " + GameManager.finalScore +
                           "\nGems collected: " + GameManager.finalTreasures;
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
