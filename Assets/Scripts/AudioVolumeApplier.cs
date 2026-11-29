using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Makes the Music and SFX sliders control the game's sounds, in EVERY scene,
public class AudioVolumeApplier : MonoBehaviour
{
    private const float CheckEverySeconds = 0.2f;

    private static AudioVolumeApplier instance;

    private readonly Dictionary<AudioSource, float> fullVolumes = new Dictionary<AudioSource, float>();
    private readonly List<AudioSource> dead = new List<AudioSource>();
    private float timer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (instance != null)
        {
            instance.Apply();
            return;
        }

        GameObject go = new GameObject("AudioVolumeApplier");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<AudioVolumeApplier>();
        instance.Apply();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Apply();
    }

    private void Update()
    {
        timer -= Time.unscaledDeltaTime;
        if (timer <= 0f)
        {
            timer = CheckEverySeconds;
            Apply();
        }
    }

    private void Apply()
    {
        // forget sources that were destroyed with their scene
        dead.Clear();
        foreach (KeyValuePair<AudioSource, float> pair in fullVolumes)
        {
            if (pair.Key == null)
            {
                dead.Add(pair.Key);
            }
        }
        for (int i = 0; i < dead.Count; i++)
        {
            fullVolumes.Remove(dead[i]);
        }

        AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < sources.Length; i++)
        {
            AudioSource source = sources[i];

            float full;
            if (!fullVolumes.TryGetValue(source, out full))
            {
                full = source.volume;
                fullVolumes[source] = full;
            }

            source.volume = full * GetSetting(source);
        }
    }

    private static float GetSetting(AudioSource source)
    {
        AudioChannel marker = source.GetComponent<AudioChannel>();

        bool isMusic = marker != null
            ? marker.channel == AudioChannelType.Music
            : source.loop;

        return isMusic ? GameSettings.MusicVolume : GameSettings.SfxVolume;
    }
}
