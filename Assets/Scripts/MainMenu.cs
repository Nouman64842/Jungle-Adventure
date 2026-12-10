using UnityEngine;
using UnityEngine.SceneManagement;

// Main menu buttons. Attached to: Canvas (MainMenu scene)
public class MainMenu : MonoBehaviour
{
    public GameObject menuPanel;
    public GameObject instructionsPanel;

    void Start()
    {
        Time.timeScale = 1f;
        ShowMenu();
    }

    public void Play()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void ShowInstructions()
    {
        menuPanel.SetActive(false);
        instructionsPanel.SetActive(true);
    }

    public void ShowMenu()
    {
        menuPanel.SetActive(true);
        instructionsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // Quit does nothing in the Editor
#endif
    }
}
