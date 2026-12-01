using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip musicClip;

    [Range(0f, 1f)]
    public float fullVolume = 1f;

    [Tooltip("Scene names where this music should pause")]
    public string[] quietScenes = new string[] { "Level1", "Level2", "Level3" };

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
        source.loop = true;        // looping sounds count as Music
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = fullVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;

        if (musicClip != null)
        {
            if (!IsQuiet(SceneManager.GetActiveScene().name))
            {
                source.Play();
            }
        }
        else
        {
            Debug.LogWarning("MusicPlayer: no Music Clip assigned.");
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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (source == null || musicClip == null)
        {
            return;
        }

        if (IsQuiet(scene.name))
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

    private bool IsQuiet(string sceneName)
    {
        if (quietScenes == null)
        {
            return false;
        }

        for (int i = 0; i < quietScenes.Length; i++)
        {
            if (quietScenes[i] == sceneName)
            {
                return true;
            }
        }

        return false;
    }
}