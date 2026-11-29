using UnityEngine;
using UnityEngine.SceneManagement;

// It remembers which scene the player came from, so Exit can return there.
public class SettingsNavigator : MonoBehaviour
{
    public string settingsSceneName = "Settings";

    public void OpenSettings()
    {
        string current = SceneManager.GetActiveScene().name;

        if (current != settingsSceneName)
        {
            GameSettings.PreviousScene = current;
        }

        SceneManager.LoadScene(settingsSceneName);
    }
}
