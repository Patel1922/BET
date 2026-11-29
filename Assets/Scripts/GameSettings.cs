using UnityEngine;

public enum GameDifficulty
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

// Stores the player's settings and are remembered the next time the game opens.
public static class GameSettings
{
    public const GameDifficulty DefaultDifficulty = GameDifficulty.Medium;

    public const float DefaultMusicVolume = 0.5f;
    public const float DefaultSfxVolume = 0.5f;

    private const string DifficultyKey = "Difficulty";
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SfxVolume";
    private const string BrightnessKey = "Brightness";

    // The scene the player was in when they opened Settings
    public static string PreviousScene = "";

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
        get { return PlayerPrefs.GetFloat(MusicKey, 1f); }
        set { PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value)); }
    }

    // Sound effects
    public static float SfxVolume
    {
        get { return PlayerPrefs.GetFloat(SfxKey, 1f); }
        set { PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value)); }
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