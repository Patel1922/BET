using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// It remembers which scene the player came from and takes a blurry snapshot of that screen to show behind the Settings menu
public class SettingsNavigator : MonoBehaviour
{
    public string settingsSceneName = "Settings";

    private bool opening;

    public void OpenSettings()
    {
        if (opening)
        {
            return;
        }

        string current = SceneManager.GetActiveScene().name;

        if (current == settingsSceneName)
        {
            SceneManager.LoadScene(settingsSceneName);
            return;
        }

        GameSettings.PreviousScene = current;
        StartCoroutine(CaptureThenOpen());
    }

    private IEnumerator CaptureThenOpen()
    {
        opening = true;

        // The picture can only be taken once the frame has finished drawing
        yield return new WaitForEndOfFrame();

        Texture2D shot = null;
        try
        {
            shot = ScreenCapture.CaptureScreenshotAsTexture();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Settings background: could not take a screenshot. " + e.Message);
        }

        if (GameSettings.PreviousScreenshot != null)
        {
            GameSettings.PreviousScreenshot.Release();
            GameSettings.PreviousScreenshot = null;
        }

        if (shot != null)
        {
            // Shrink it twice. A tiny picture stretched back up looks blurry.
            int w = Mathf.Max(16, shot.width / 4);
            int h = Mathf.Max(16, shot.height / 4);
            RenderTexture middle = RenderTexture.GetTemporary(w, h, 0);
            middle.filterMode = FilterMode.Bilinear;
            Graphics.Blit(shot, middle);

            RenderTexture small = new RenderTexture(Mathf.Max(8, w / 4), Mathf.Max(8, h / 4), 0);
            small.filterMode = FilterMode.Bilinear;
            Graphics.Blit(middle, small);

            RenderTexture.ReleaseTemporary(middle);
            Destroy(shot);

            GameSettings.PreviousScreenshot = small;
        }

        opening = false;
        SceneManager.LoadScene(settingsSceneName);
    }
}
