using UnityEngine;

public enum AudioChannelType
{
    Music = 0,
    SFX = 1
}

// Put this on any object that has an AudioSource. Pick Music or SFX and the
// Settings volume sliders control it. The volume you set on the AudioSource
// is kept as the "full" volume, and the setting scales it down.
[RequireComponent(typeof(AudioSource))]
public class AudioChannel : MonoBehaviour
{
    public AudioChannelType channel = AudioChannelType.SFX;

    private AudioSource source;
    private float baseVolume = 1f;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        baseVolume = source.volume;
    }

    private void Update()
    {
        float setting = channel == AudioChannelType.Music
            ? GameSettings.MusicVolume
            : GameSettings.SfxVolume;

        source.volume = baseVolume * setting;
    }
}
