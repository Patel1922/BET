
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float timeLimitMinutes = 25f;

    [Header("Level Settings")]
    public int levelNumber = 1;

    [Header("Timer Display")]
    public Text timerText;

    [Header("Score Manager")]
    public ScoreManager scoreManager;

    private float timeRemaining;
    private bool levelEnded = false;
    public bool LevelEnded => levelEnded;
    public bool PlayerWon { get; private set; }
    public string LevelResult => !LevelEnded ? "InProgress" :
                             PlayerWon ? "Won" : "Lost";
    public event System.Action<bool> OnLevelEnded;

    private void Start()
    {
        timeRemaining = timeLimitMinutes * 60f;
        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (levelEnded)
            return;

        // Check whether the player has reached the target
        if (scoreManager.currentScore >= scoreManager.levelTarget)
        {
            EndLevel(true);
            return;
        }

        // Count down the timer
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerDisplay();
            EndLevel(false);
            return;
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int totalSeconds = Mathf.CeilToInt(timeRemaining);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            timerText.text = "TIMER: " + string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }  
    
    private void EndLevel(bool won)
    {
        levelEnded = true;
        PlayerWon = won;

        OnLevelEnded?.Invoke(won);

        WinnerUI.currentLevel = levelNumber;
        Time.timeScale = 1f;

        if (won)
        {
            TreatmentFund.RecordWin(
                levelNumber,
                scoreManager.currentScore
            );

            Debug.Log("LEVEL COMPLETE! Target score reached.");
            SceneManager.LoadScene("WinnerScreen");
        }
        else
        {
            Debug.Log("TIME'S UP! Level failed.");
            SceneManager.LoadScene("LoserScreen");
        }
    }

}
