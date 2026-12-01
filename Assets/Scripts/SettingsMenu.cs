using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// runs the Settings screen
public class SettingsMenu : MonoBehaviour
{
    [Header("Panels (element 0 = the main Settings menu)")]
    public GameObject[] panels;

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider brightnessSlider;
    public Slider catchBarSlider;

    [Header("Optional labels, e.g. '80%'")]
    public Text musicText;
    public Text sfxText;
    public Text brightnessText;
    public Text catchBarText;

    [Header("Back to Level Select (only shown when Settings is opened from a level)")]
    public GameObject levelSelectButton;
    public GameObject confirmPanel;
    public string levelSelectScene = "LevelSelect";

    [Header("Which panel number is which (matches the Panels list)")]
    public int volumePanelIndex = 1;
    public int brightnessPanelIndex = 2;
    public int controlsPanelIndex = 3;

    [Header("Used if Settings was opened directly")]
    public string fallbackScene = "MainMenu";

    private int currentPanel = 0;
    private bool ready = false; // ignore slider events while the screen is still setting up
    private float savedMusic, savedSfx, savedBrightness, savedCatchBar;

    private void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;
            musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0f;
            sfxSlider.maxValue = 1f;
            sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
        }

        if (brightnessSlider != null)
        {
            brightnessSlider.minValue = 0.2f;
            brightnessSlider.maxValue = 1f;
            brightnessSlider.SetValueWithoutNotify(GameSettings.Brightness);
        }

        if (catchBarSlider != null)
        {
            catchBarSlider.minValue = 0.75f;
            catchBarSlider.maxValue = 1.5f;
            catchBarSlider.SetValueWithoutNotify(GameSettings.CatchBarScale);
        }

        UpdateLabels();
        // Only offer "Level Select" when Settings was opened from inside a level
        string from = GameSettings.PreviousScene;
        bool fromLevel = GameSettings.OpenedOverScene
            && !string.IsNullOrEmpty(from)
            && from.StartsWith("Level")
            && from != levelSelectScene;

        if (levelSelectButton != null)
        {
            levelSelectButton.SetActive(fromLevel);
        }

        ShowPanel(0);
        ready = true;
    }

    // Shows one panel and hides the others. 0 = main menu.
    public void ShowPanel(int index)
    {
        if (confirmPanel != null)
        {
            confirmPanel.SetActive(false);
        }

        currentPanel = index;
        savedMusic = GameSettings.MusicVolume;
        savedSfx = GameSettings.SfxVolume;
        savedBrightness = GameSettings.Brightness;
        savedCatchBar = GameSettings.CatchBarScale;

        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null)
            {
                panels[i].SetActive(i == index);
            }
        }
    }

    // Music slider -> On Value Changed -> SettingsMenu.SetMusicVolume
    public void SetMusicVolume(float value)
    {
        if (!ready) return;
        GameSettings.MusicVolume = value;
        UpdateLabels();
    }

    // SFX slider -> On Value Changed -> SettingsMenu.SetSfxVolume
    public void SetSfxVolume(float value)
    {
        if (!ready) return;
        GameSettings.SfxVolume = value;
        UpdateLabels();
    }

    // Brightness slider -> On Value Changed -> SettingsMenu.SetBrightness
    // Catch bar size slider -> On Value Changed -> SettingsMenu.SetCatchBarSize
    public void SetCatchBarSize(float value)
    {
        if (!ready) return;
        GameSettings.CatchBarScale = value;
        UpdateLabels();
    }

    public void SetBrightness(float value)
    {
        if (!ready) return;
        GameSettings.Brightness = value;
        ScreenDimmer.Refresh();
        UpdateLabels();
    }

    // RESET button on a panel: put this panel's settings back to the default (volume 50%, brightness 100%)
    public void ResetPanel()
    {
        if (currentPanel == volumePanelIndex)
        {
            GameSettings.MusicVolume = GameSettings.DefaultMusicVolume;
            GameSettings.SfxVolume = GameSettings.DefaultSfxVolume;
        }
        else if (currentPanel == brightnessPanelIndex)
        {
            GameSettings.Brightness = 1f;
        }
        else if (currentPanel == controlsPanelIndex)
        {
            GameSettings.CatchBarScale = 1f;
        }

        RefreshAll();
    }

    // CANCEL button on a panel: undo changes made since opening it, and stay here
    public void CancelPanel()
    {
        if (currentPanel == volumePanelIndex)
        {
            GameSettings.MusicVolume = savedMusic;
            GameSettings.SfxVolume = savedSfx;
        }
        else if (currentPanel == brightnessPanelIndex)
        {
            GameSettings.Brightness = savedBrightness;
        }
        else if (currentPanel == controlsPanelIndex)
        {
            GameSettings.CatchBarScale = savedCatchBar;
        }

        RefreshAll();
    }

    // EXIT button on a panel: keep the changes and go back to the main Settings menu
    public void ExitPanel()
    {
        GameSettings.Save();
        ShowPanel(0);
    }

    //make sure nothing is lost if the screen closes or the game stops
    private void OnDestroy()
    {
        GameSettings.Save();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            GameSettings.Save();
        }
    }

    private void RefreshAll()
    {
        GameSettings.Save();

        if (musicSlider != null) musicSlider.SetValueWithoutNotify(GameSettings.MusicVolume);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(GameSettings.SfxVolume);
        if (brightnessSlider != null) brightnessSlider.SetValueWithoutNotify(GameSettings.Brightness);
        if (catchBarSlider != null) catchBarSlider.SetValueWithoutNotify(GameSettings.CatchBarScale);

        ScreenDimmer.Refresh();
        UpdateLabels();
    }

    // "Level Select" button: asks "are you sure?" first, so it can't be hit by accident
    public void AskLeaveLevel()
    {
        if (confirmPanel != null)
        {
            confirmPanel.SetActive(true);
        }
        else
        {
            ConfirmLeaveLevel();
        }
    }

    // "No" on the question
    public void CancelLeaveLevel()
    {
        if (confirmPanel != null)
        {
            confirmPanel.SetActive(false);
        }
    }

    // "Yes" on the question: leave the level (its score is not kept) and go to Level Select
    public void ConfirmLeaveLevel()
    {
        GameSettings.Save();
        GameSettings.OpenedOverScene = false;
        Time.timeScale = GameSettings.TimeScaleBefore > 0f ? GameSettings.TimeScaleBefore : 1f;

        // Loading a normal scene closes both the level and Settings
        SceneManager.LoadScene(levelSelectScene);
    }

    // Exit button on the main Settings menu: back to the screen Settings was opened from
    public void ExitSettings()
    {
        GameSettings.Save();

        // Settings was opened on top of a scene: just close it, so that scene carries on
        if (GameSettings.OpenedOverScene)
        {
            GameSettings.OpenedOverScene = false;
            Time.timeScale = GameSettings.TimeScaleBefore > 0f ? GameSettings.TimeScaleBefore : 1f;
            SceneManager.UnloadSceneAsync(gameObject.scene);
            return;
        }

        string target = GameSettings.PreviousScene;
        if (string.IsNullOrEmpty(target) || target == SceneManager.GetActiveScene().name)
        {
            target = fallbackScene;
        }

        SceneManager.LoadScene(target);
    }

    private void UpdateLabels()
    {
        if (musicText != null)
        {
            musicText.text = Mathf.RoundToInt(GameSettings.MusicVolume * 100f) + "%";
        }

        if (sfxText != null)
        {
            sfxText.text = Mathf.RoundToInt(GameSettings.SfxVolume * 100f) + "%";
        }

        if (catchBarText != null)
        {
            catchBarText.text = Mathf.RoundToInt(GameSettings.CatchBarScale * 100f) + "%";
        }

        if (brightnessText != null)
        {
            brightnessText.text = Mathf.RoundToInt(GameSettings.Brightness * 100f) + "%";
        }
    }
}