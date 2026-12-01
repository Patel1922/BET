using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [Header("Background Music")]
    public AudioClip musicClip;

    [Range(0f, 1f)]
    public float fullVolume = 1f;

    [Header("Fishing Scenes - River Ambience Only")]
    [FormerlySerializedAs("quietScenes")]
    public string[] fishingScenes =
    {
        "Level1",
        "Level2",
        "Level3"
    };

    private static MusicPlayer instance;
    private AudioSource source;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();

        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }

        source.clip = musicClip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = fullVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;

        if (musicClip != null)
        {
            UpdateMusicForScene(
                SceneManager.GetActiveScene().name
            );
        }
        else
        {
            Debug.LogWarning(
                "MusicPlayer: no Music Clip assigned."
            );
        }
    }

    private void OnSceneLoaded(
        Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive)
        {
            return;
        }

        UpdateMusicForScene(scene.name);
    }

    private void UpdateMusicForScene(string sceneName)
    {
        if (source == null || musicClip == null)
        {
            return;
        }

        bool isFishingScene = false;

        if (fishingScenes != null)
        {
            foreach (string fishingScene in fishingScenes)
            {
                if (sceneName == fishingScene)
                {
                    isFishingScene = true;
                    break;
                }
            }
        }

        if (isFishingScene)
        {
            source.Pause();
        }
        else if (!source.isPlaying)
        {
            source.UnPause();

            if (!source.isPlaying)
            {
                source.Play();
            }
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }
}
