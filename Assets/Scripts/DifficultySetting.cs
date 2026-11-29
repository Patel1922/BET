using UnityEngine;
using UnityEngine.UI;

// Each difficulty button calls SetDifficulty with 0 (Easy), 1 (Medium) or 2 (Hard).
public class DifficultySetting : MonoBehaviour
{
    [Header("Optional: shows the current choice")]
    public Text currentText;

    private void Start()
    {
        UpdateText();
    }

    public void SetDifficulty(int index)
    {
        GameSettings.Difficulty = (GameDifficulty)Mathf.Clamp(index, 0, 2);
        UpdateText();
    }

    private void UpdateText()
    {
        if (currentText != null)
        {
            currentText.text = "Difficulty: " + GameSettings.Difficulty;
        }
    }
}
