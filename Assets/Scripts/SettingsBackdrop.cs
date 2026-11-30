using UnityEngine;
using UnityEngine.UI;

// Put this on a Raw Image in the Settings scene (the very first object under Canvas).
// It shows the screen the player came from, blurred and darkened.
[RequireComponent(typeof(RawImage))]
public class SettingsBackdrop : MonoBehaviour
{
    [Tooltip("Lower numbers = darker picture")]
    public Color tint = new Color(0.45f, 0.45f, 0.45f, 1f);

    [Tooltip("Used if Settings is opened on its own (no picture available)")]
    public Color fallbackColor = new Color(0.07f, 0.1f, 0.15f, 1f);

    private void Start()
    {
        RawImage image = GetComponent<RawImage>();
        image.raycastTarget = false;

        if (GameSettings.PreviousScreenshot != null)
        {
            image.texture = GameSettings.PreviousScreenshot;
            image.color = tint;
        }
        else
        {
            image.texture = null;
            image.color = fallbackColor;
        }
    }
}
