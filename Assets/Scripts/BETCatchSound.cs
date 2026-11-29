
using UnityEngine;

public class BETCatchSound : MonoBehaviour
{
    public AudioSource catchSource;
    public AudioClip catchClip;

    public void PlayCatchSound()
    {
        if (catchSource != null && catchClip != null)
        {
            catchSource.PlayOneShot(catchClip);
        }
    }
}
