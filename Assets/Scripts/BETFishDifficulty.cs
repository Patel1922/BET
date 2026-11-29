using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Applies Easy/Medium/Hard to actual fish AI and spawn frequency.
/// Add ONCE to the existing FishSpawner GameObject.
/// Does not modify CatchBar's own difficulty handling.
/// </summary>
[RequireComponent(typeof(FishSpawner))]
public class BETFishDifficulty : MonoBehaviour
{
    public FishSpawner spawner;
    [Header("Speed multipliers")]
    public float easySpeed = 0.75f;
    public float mediumSpeed = 1f;
    public float hardSpeed = 1.35f;
    [Header("Spawn interval multipliers (lower = more often)")]
    public float easyInterval = 1.25f;
    public float mediumInterval = 1f;
    public float hardInterval = 0.75f;
    [Header("Hook window multipliers")]
    public float easyHookWindow = 1.5f;
    public float mediumHookWindow = 1f;
    public float hardHookWindow = 0.7f;

    private readonly Dictionary<FishAI, Vector2> initialFishValues =
        new Dictionary<FishAI, Vector2>();
    private float baseSpawnInterval;
    private GameDifficulty previousDifficulty;

    private void Awake()
    {
        if (spawner == null) spawner = GetComponent<FishSpawner>();
        baseSpawnInterval = spawner.spawnEverySeconds;
        previousDifficulty = GameSettings.Difficulty;
    }

    private void Update()
    {
        GameDifficulty difficulty = GameSettings.Difficulty;
        if (difficulty != previousDifficulty)
        {
            previousDifficulty = difficulty;
            ApplySpawnInterval(difficulty);
        }
        else if (Mathf.Approximately(spawner.spawnEverySeconds, baseSpawnInterval))
        {
            ApplySpawnInterval(difficulty);
        }

        foreach (FishAI current in spawner.Fish)
        {
            if (current == null) continue;
            if (!initialFishValues.ContainsKey(current))
                initialFishValues.Add(current,
                    new Vector2(current.swimSpeed, current.biteWindow));

            Vector2 original = initialFishValues[current];
            current.swimSpeed = original.x * SpeedMultiplier(difficulty);
            current.biteWindow = original.y * HookMultiplier(difficulty);
        }
        initialFishValues.RemoveWhereDestroyed();
    }

    private void ApplySpawnInterval(GameDifficulty difficulty)
    {
        float multiplier = difficulty == GameDifficulty.Easy ? easyInterval :
            difficulty == GameDifficulty.Hard ? hardInterval : mediumInterval;
        spawner.spawnEverySeconds = Mathf.Max(0.2f, baseSpawnInterval * multiplier);
    }

    private float SpeedMultiplier(GameDifficulty d) =>
        d == GameDifficulty.Easy ? easySpeed : d == GameDifficulty.Hard ? hardSpeed : mediumSpeed;

    private float HookMultiplier(GameDifficulty d) =>
        d == GameDifficulty.Easy ? easyHookWindow : d == GameDifficulty.Hard ? hardHookWindow : mediumHookWindow;
}

internal static class BETFishDictionaryExtensions
{
    public static void RemoveWhereDestroyed(this Dictionary<FishAI, Vector2> values)
    {
        // Unity's destroyed-object equality does not behave like reference null.
        List<FishAI> toRemove = null;
        foreach (var pair in values)
        {
            if (pair.Key != null) continue;
            if (toRemove == null) toRemove = new List<FishAI>();
            toRemove.Add(pair.Key);
        }
        if (toRemove != null)
            foreach (FishAI fish in toRemove) values.Remove(fish);
    }
}
