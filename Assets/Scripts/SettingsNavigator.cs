using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        Scene current = SceneManager.GetActiveScene();

        if (current.name == settingsSceneName || SceneManager.GetSceneByName(settingsSceneName).isLoaded)
        {
            return;
        }

        StartCoroutine(CaptureThenOpen(current.name));
    }

    private IEnumerator CaptureThenOpen(string fromScene)
    {
        opening = true;

        // the picture can only be taken once the frame has finished drawing
        yield return new WaitForEndOfFrame();

        TakeBlurredSnapshot();

        GameSettings.PreviousScene = fromScene;
        GameSettings.OpenedOverScene = true;
        GameSettings.TimeScaleBefore = Time.timeScale;

        // freeze the game underneath while Settings is open
        Time.timeScale = 0f;

        SceneManager.LoadScene(settingsSceneName, LoadSceneMode.Additive);
        opening = false;
    }

    private static void TakeBlurredSnapshot()
    {
        if (GameSettings.PreviousScreenshot != null)
        {
            GameSettings.PreviousScreenshot.Release();
            GameSettings.PreviousScreenshot = null;
        }

        Texture2D shot = null;
        try
        {
            shot = ScreenCapture.CaptureScreenshotAsTexture();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Settings background: could not take a screenshot. " + e.Message);
        }

        if (shot == null)
        {
            return;
        }

        // make background blurry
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
}