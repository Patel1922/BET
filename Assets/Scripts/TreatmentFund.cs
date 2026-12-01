
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TreatmentFund : MonoBehaviour
{
    public const int Goal = 50000;

    private const string SavePrefix = "TreatmentFund_Level_";

    // Save earnings when a level is successfully completed.
    public static void RecordWin(int level, int earnings)
    {
        if (level < 1 || level > 3)
            return;

        string key = SavePrefix + level;

        int previousEarnings = PlayerPrefs.GetInt(key, 0);

        // Prevent earning money twice from the same level.
        int savedEarnings = Mathf.Max(
            previousEarnings,
            Mathf.Max(0, earnings)
        );

        PlayerPrefs.SetInt(key, savedEarnings);
        PlayerPrefs.Save();

        Debug.Log(
            "Treatment Fund: $" + GetTotalEarnings()
            + " / $" + Goal
        );
    }

    // Combine the saved earnings from all three levels.
    public static int GetTotalEarnings()
    {
        int total = 0;

        for (int level = 1; level <= 3; level++)
        {
            total += PlayerPrefs.GetInt(
                SavePrefix + level, 0
            );
        }

        return total;
    }

    private void OnEnable()
    {
        RefreshDisplay();
    }

    // Update the Level Select screen.
    public void RefreshDisplay()
    {
        int earnings = GetTotalEarnings();

        float progress = Mathf.Clamp01(
            (float)earnings / Goal
        );

        float percentage = progress * 100f;

        int barLength = 20;

        int filled = Mathf.FloorToInt(
            progress * barLength
        );

        string progressBar =
            "|" +
            new string('=', filled) +
            new string('-', barLength - filled) +
            "|";

        Text earningsText = GetComponent<Text>();

        earningsText.text =
            "Treatment Fund:   " +
            earnings.ToString("N0") +
            " / " + Goal.ToString("N0") +
            "\n" + progressBar +
            "\n" + percentage.ToString("0.##") +
            "% of Goal Reached";
    }

    // Optional: clear progress when testing.
    [ContextMenu("Reset Treatment Fund")]
    public void ResetTreatmentFund()
    {
        for (int level = 1; level <= 3; level++)
        {
            PlayerPrefs.DeleteKey(SavePrefix + level);
        }

        PlayerPrefs.Save();
        RefreshDisplay();

        Debug.Log("Treatment Fund reset.");
    }
}
