using UnityEngine;

public enum GameDifficulty
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

// stores the player's settings
public static class GameSettings
{
    public const GameDifficulty DefaultDifficulty = GameDifficulty.Medium;

    // volume the game starts with, and what the Reset button goes back to (0.5 = 50%)
    public const float DefaultMusicVolume = 0.5f;
    public const float DefaultSfxVolume = 0.5f;

    private const string DifficultyKey = "Difficulty";
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SfxVolume";
    private const string CatchBarKey = "CatchBarScale";
    private const string BrightnessKey = "Brightness";

    // the scene the player was in when they opened Settings
    public static string PreviousScene = "";

    public static bool OpenedOverScene = false;
    public static float TimeScaleBefore = 1f;

    // A small blurry picture of that scene, shown behind the Settings menu.
    public static RenderTexture PreviousScreenshot;

    public static GameDifficulty Difficulty
    {
        get
        {
            return (GameDifficulty)PlayerPrefs.GetInt(DifficultyKey, (int)DefaultDifficulty);
        }
        set
        {
            PlayerPrefs.SetInt(DifficultyKey, (int)value);
            PlayerPrefs.Save();
        }
    }

    // 0 = silent, 1 = full volume
    public static float MusicVolume
    {
        get { return PlayerPrefs.GetFloat(MusicKey, DefaultMusicVolume); }
        set { PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value)); }
    }

    // Sound effects
    public static float SfxVolume
    {
        get { return PlayerPrefs.GetFloat(SfxKey, DefaultSfxVolume); }
        set { PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value)); }
    }

    // How big the catch bar is drawn
    public static float CatchBarScale
    {
        get { return PlayerPrefs.GetFloat(CatchBarKey, 1f); }
        set { PlayerPrefs.SetFloat(CatchBarKey, Mathf.Clamp(value, 1f, 1.5f)); }
    }

    // 0.2 = darkest, 1 = normal. The screen is never fully black.
    public static float Brightness
    {
        get { return PlayerPrefs.GetFloat(BrightnessKey, 1f); }
        set { PlayerPrefs.SetFloat(BrightnessKey, Mathf.Clamp(value, 0.2f, 1f)); }
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }
}