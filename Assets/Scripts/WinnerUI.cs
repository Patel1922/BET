
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class WinnerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelNumberText;
    [SerializeField] private Button nextLevelButton;

    public static int currentLevel = 1;

    private string[] levelScenes = 
    {
        "Level1",
        "Level2",
        "Level3"
    };

    private void Start()
    {
        SetLevel(currentLevel);

        nextLevelButton.interactable =
            currentLevel < levelScenes.Length;
    }

    public void SetLevel(int level)
    {
        currentLevel = level;
        levelNumberText.text = level.ToString();
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelScenes[currentLevel - 1]);
    }

    public void NextLevel()
    {
        if (currentLevel < levelScenes.Length)
        {
            currentLevel++;
            Time.timeScale = 1f;
            SceneManager.LoadScene(levelScenes[currentLevel - 1]);
        }
    }

    public void Map()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }
}
