
using UnityEngine;

public class BETSplashSound : MonoBehaviour
{
    public Level1CastingDemo casting;
    public AudioSource splashSource;
    public AudioClip splashClip;

    private void Start()
    {
        if (casting == null)
            casting = FindAnyObjectByType<Level1CastingDemo>();

        if (casting != null)
            casting.BaitLanded += PlaySplash;
        else
            Debug.LogWarning("BETSplashSound: Casting system not found.");
    }

    private void PlaySplash(Transform bait)
    {
        if (splashSource != null && splashClip != null)
            splashSource.PlayOneShot(splashClip);
    }

    private void OnDestroy()
    {
        if (casting != null)
            casting.BaitLanded -= PlaySplash;
    }
}
