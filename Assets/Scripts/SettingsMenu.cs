using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// settings screen handles the volume and brightness sliders, and the Exit button that returns to the previous screen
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
        ShowPanel(0);
        ready = true;
    }

    // Shows one panel and hides the others. 0 = main menu.
    public void ShowPanel(int index)
    {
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

    // music slider -> On Value Changed -> SettingsMenu.SetMusicVolume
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

    // make sure nothing is lost if the screen closes or the game stops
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

    // Exit button on the main Settings menu: back to the screen Settings was opened from
    public void ExitSettings()
    {
        GameSettings.Save();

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