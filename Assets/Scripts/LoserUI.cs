
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoserUI : MonoBehaviour
{
    private string[] levelScenes =
    {
        "Level1",
        "Level2",
        "Level3"
    };

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            levelScenes[WinnerUI.currentLevel - 1]
        );
    }

    public void Map()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
