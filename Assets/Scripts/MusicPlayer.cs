
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [Header("Background Music")]
    public AudioClip musicClip;

    [Range(0f, 1f)]
    public float fullVolume = 1f;

    [Header("Fishing Scenes - River Ambience Only")]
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

        source.clip = musicClip;
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = fullVolume;

        if (musicClip != null)
            source.Play();
        else
            Debug.LogWarning("MusicPlayer: no Music Clip assigned.");

        UpdateMusicForScene(SceneManager.GetActiveScene().name);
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
        if (mode == LoadSceneMode.Additive)
        {
            return;
        }
        
        UpdateMusicForScene(scene.name);
    }

    private void UpdateMusicForScene(string sceneName)
    {
        if (source == null)
            return;

        bool isFishingScene = false;

        foreach (string fishingScene in fishingScenes)
        {
            if (sceneName == fishingScene)
            {
                isFishingScene = true;
                break;
            }
        }

        // Mute BGM while fishing, without restarting the track.
        source.mute = isFishingScene;

        Debug.Log(
            "MusicPlayer: " + sceneName +
            (isFishingScene
                ? " - River ambience only"
                : " - Background music enabled")
        );
    }
}
