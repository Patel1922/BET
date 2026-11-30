
using UnityEngine;

public class BETTrashSound : MonoBehaviour
{
    public AudioSource trashSource;
    public AudioClip trashClip;

    public void PlayTrashSound()
    {
        if (trashSource != null && trashClip != null)
        {
            trashSource.PlayOneShot(trashClip);
        }
    }
}
