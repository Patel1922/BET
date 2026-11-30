using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    [Header("Level Settings")]
    public int levelTarget = 10000;

    [Header("Current Score")]
    public int currentScore = 0;

    [Header("Score Display")]
    public Text scoreText;
    public Text comboText;

    [Header("Level Timer")]
    public LevelTimer levelTimer;

    [Header("Combo Settings")]
    private int comboCount = 0; //track the fishes in the combo
    private FishAI.FishRarity currentComboRarity;

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "$" + currentScore.ToString();
        }
    }

    private void UpdateComboDisplay(int additionalReward)
    {
        if (comboText == null)
            return;

        if (comboCount >= 2)
        {
            comboText.text = comboCount + "x " +
                             currentComboRarity.ToString().ToUpper() +
                             " COMBO! +$" + additionalReward + " BONUS";
        }
        else
        {
            comboText.text = "";
        }
    }

    // Add points when a fish is caught
    public void AddFishScore(FishAI.FishRarity rarity)
    {
        if (levelTimer != null && levelTimer.LevelEnded)
            return;
        int reward = 0;

        switch (rarity)
        {
            case FishAI. FishRarity.Basic:
                reward = 100;
                break;

            case FishAI.FishRarity.Royal:
                reward = 150;
                break;

            case FishAI.FishRarity.Elite:
                reward = 250;
                break;
        }

        currentScore = Mathf.Min(currentScore + reward, levelTarget); // ensures that the score doesnt exceed the level limit (10500 is counted as 10000)
        UpdateScoreDisplay();

        Debug.Log("Fish caught! +" + reward +
                  " | Current Score: $" + currentScore);
    }
    
    
public void AddFishCombo(FishAI.FishRarity rarity)
{
    if (levelTimer != null && levelTimer.LevelEnded)
        return;
    if (comboCount > 0 && currentComboRarity == rarity) //to check whetehr the fish continues the same rarity streak
    {
        comboCount++;
    }
    else
    {
        comboCount = 1;
        currentComboRarity = rarity;
    }

    int totalComboReward = 0;

    switch (rarity)
    {
        case FishAI.FishRarity.Basic:
            totalComboReward = comboCount == 1 ? 100 :
                               comboCount == 2 ? 250 : 400;
            break;

        case FishAI.FishRarity.Royal:
            totalComboReward = comboCount == 1 ? 150 :
                               comboCount == 2 ? 400 : 550;
            break;

        case FishAI.FishRarity.Elite:
            totalComboReward = comboCount == 1 ? 250 :
                               comboCount == 2 ? 600 : 850;
            break;
    }

    int previousComboReward = 0; // to avoid awarding the entire combo reward repeatedly

    if (comboCount == 2)
    {
        switch (rarity)
        {
            case FishAI.FishRarity.Basic:
                previousComboReward = 100;
                break;

            case FishAI.FishRarity.Royal:
                previousComboReward = 150;
                break;

            case FishAI.FishRarity.Elite:
                previousComboReward = 250;
                break;
        }
    }
    else if (comboCount >= 3)
    {
        switch (rarity)
        {
            case FishAI.FishRarity.Basic:
                previousComboReward = 250;
                break;

            case FishAI.FishRarity.Royal:
                previousComboReward = 400;
                break;

            case FishAI.FishRarity.Elite:
                previousComboReward = 600;
                break;
        }
    }

    int additionalReward = totalComboReward - previousComboReward;

    currentScore = Mathf.Min(currentScore + additionalReward, levelTarget);
    UpdateScoreDisplay();
    UpdateComboDisplay(additionalReward);

    Debug.Log(comboCount + " consecutive " + rarity +
              " fish! +" + additionalReward +
              " | Current Score: $" + currentScore);
    }


    public void ResetCombo()
    {
        comboCount = 0;
    }

    // Deduct points when trash is caught
    public void DeductTrashScore()
    {
        if (levelTimer != null && levelTimer.LevelEnded)
            return;

        // Check whether an active combo existed BEFORE resetting it
        bool hadActiveCombo = comboCount >= 2;

        currentScore -= 100;
        UpdateScoreDisplay();

        ResetCombo();

        if (comboText != null)
        {
            comboText.text = hadActiveCombo ? "COMBO BROKEN!" : "";
        }

        Debug.Log("Trash caught! -$100" +
                  " | Current Score: $" + currentScore);
    }

    // Reset score when starting a new attempt
    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreDisplay();
        ResetCombo();
        if (comboText != null)
            comboText.text = "";

        Debug.Log("New attempt! Score reset to $0.");
    }

    private void Start()
    {
        UpdateScoreDisplay();
        if (comboText != null)
            comboText.text = "";
    }
}
