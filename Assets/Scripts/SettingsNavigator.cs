using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsNavigator : MonoBehaviour
{
    public string settingsSceneName = "Settings";

    public void OpenSettings()
    {
        Scene current = SceneManager.GetActiveScene();

        // Already in Settings (or it is already open on top): nothing to do
        if (current.name == settingsSceneName || SceneManager.GetSceneByName(settingsSceneName).isLoaded)
        {
            return;
        }

        GameSettings.PreviousScene = current.name;
        GameSettings.OpenedOverScene = true;
        GameSettings.TimeScaleBefore = Time.timeScale;

        // freeze the game underneath while Settings is open
        Time.timeScale = 0f;

        SceneManager.LoadScene(settingsSceneName, LoadSceneMode.Additive);
    }
}