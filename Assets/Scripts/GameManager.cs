using UnityEngine;
using UnityEngine.SceneManagement;

// Score, treasure count, win and lose. Attached to: Game Managers/Game Manager
public class GameManager : MonoBehaviour
{
    public static GameManager instance;   // lets other scripts call GameManager.instance

    // "static" values stay alive when the next scene loads
    public static bool playerWon;
    public static int finalScore;
    public static int finalTreasures;

    [Header("Rules")]
    public int requiredTreasures = 10;

    [Header("Difficulty (1 = normal)")]
    public float enemySpeedMultiplier = 1f;
    public int extraDamage = 0;          // added to every hit

    private int score;
    private int treasures;
    private bool gameEnded;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        UIManager.instance.UpdateScore(score);
        UIManager.instance.UpdateTreasures(treasures, requiredTreasures);
    }

    public void CollectTreasure(int value)
    {
        score += value;
        treasures++;
        UIManager.instance.UpdateScore(score);
        UIManager.instance.UpdateTreasures(treasures, requiredTreasures);

        if (treasures == requiredTreasures)
            UIManager.instance.ShowMessage("The jungle exit is open!");
    }

    public void AddScore(int value)
    {
        score += value;
        UIManager.instance.UpdateScore(score);
    }

    public bool HasEnoughTreasure()
    {
        return treasures >= requiredTreasures;
    }

    public void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        playerWon = true;
        AudioManager.instance.PlayWin();
        Invoke(nameof(LoadResultScene), 1f);
    }

    public void LoseGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        playerWon = false;
        Invoke(nameof(LoadResultScene), 2f);   // time to see the death animation
    }

    void LoadResultScene()
    {
        finalScore = score;
        finalTreasures = treasures;
        SceneManager.LoadScene("Result");
    }
}
