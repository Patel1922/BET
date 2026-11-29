using UnityEngine;

public enum AudioChannelType
{
    Music = 0,
    SFX = 1
}

[RequireComponent(typeof(AudioSource))]
public class AudioChannel : MonoBehaviour
{
    public AudioChannelType channel = AudioChannelType.SFX;
}