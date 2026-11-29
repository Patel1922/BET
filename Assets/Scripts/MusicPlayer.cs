using UnityEngine;

// Plays background music that keeps going when scenes change
public class MusicPlayer : MonoBehaviour
{
    public AudioClip musicClip;

    [Range(0f, 1f)]
    public float fullVolume = 1f;

    private static MusicPlayer instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource source = GetComponent<AudioSource>();
        if (source == null)
        {
            source = gameObject.AddComponent<AudioSource>();
        }

        source.clip = musicClip;
        source.loop = true;        // looping sounds count as Music
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = fullVolume;

        if (musicClip != null)
        {
            source.Play();
        }
        else
        {
            Debug.LogWarning("MusicPlayer: no Music Clip assigned.");
        }
    }
}
