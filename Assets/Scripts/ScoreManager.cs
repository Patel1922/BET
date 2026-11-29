using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Level Settings")]
    public int levelTarget = 10000;

    [Header("Current Score")]
    public int currentScore = 0;

    [Header("Combo Settings")]
    private int comboCount = 0; //track the fishes in the combo
    private FishAI.FishRarity currentComboRarity;

    // Add points when a fish is caught
    public void AddFishScore(FishAI.FishRarity rarity)
    {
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

        Debug.Log("Fish caught! +" + reward +
                  " | Current Score: $" + currentScore);
    }
    
    
public void AddFishCombo(FishAI.FishRarity rarity)
{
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
        currentScore -= 100;

        Debug.Log("Trash caught! -$100" +
                  " | Current Score: $" + currentScore);
    }

    // Reset score when starting a new attempt
    public void ResetScore()
    {
        currentScore = 0;

        Debug.Log("New attempt! Score reset to $0.");
    }

    // // Start is called once before the first execution of Update after the MonoBehaviour is created
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
}
