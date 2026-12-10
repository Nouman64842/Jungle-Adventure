using UnityEngine;
using UnityEngine.SceneManagement;

// Score, collected items, win and lose. Attached to: Game Managers/Game Manager
public class GameManager : MonoBehaviour
{
    public static GameManager instance;   // lets other scripts call GameManager.instance

    // "static" values stay alive when the next scene loads
    public static bool playerWon;
    public static int finalScore;
    public static int finalCoins;
    public static int finalGems;

    [Header("Difficulty (1 = normal)")]
    public float enemySpeedMultiplier = 1f;
    public int extraDamage = 0;          // added to every hit

    private int score;
    private int coins;
    private int gems;
    private int keys;
    private bool gameEnded;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        RefreshHud();
    }

    public void CollectTreasure(int value, bool isGem)
    {
        if (isGem) gems++;
        else coins++;
        AddScore(value);
    }

    public void CollectKey()
    {
        keys++;
        AddScore(50);
        UIManager.instance.ShowMessage("You found a key!");
    }

    public void AddScore(int value)
    {
        score += value;
        RefreshHud();
    }

    public int GetKeys() { return keys; }
    public int GetGems() { return gems; }

    void RefreshHud()
    {
        UIManager.instance.UpdateCounters(score, coins, gems, keys);
    }

    public void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        playerWon = true;
        AudioManager.instance.PlayWin();
        Invoke(nameof(LoadResultScene), 3.5f);   // time to watch the chest open
    }

    public void LoseGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        playerWon = false;
        Invoke(nameof(LoadResultScene), 2f);
    }

    void LoadResultScene()
    {
        finalScore = score;
        finalCoins = coins;
        finalGems = gems;
        SceneManager.LoadScene("Result");
    }
}
