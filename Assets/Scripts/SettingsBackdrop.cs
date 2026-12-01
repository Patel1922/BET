using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


[RequireComponent(typeof(RawImage))]
public class SettingsBackdrop : MonoBehaviour
{
    [Tooltip("Lower numbers = darker picture")]
    public Color tint = new Color(0.4f, 0.4f, 0.4f, 1f);

    [Tooltip("Used if Settings is opened on its own (no scene underneath)")]
    public Color fallbackColor = new Color(0.07f, 0.1f, 0.15f, 1f);

    private void Awake()
    {
        if (!GameSettings.OpenedOverScene)
        {
            return;
        }

        foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsInactive.Include))
        {
            if (cam.gameObject.scene == gameObject.scene)
            {
                Destroy(cam.gameObject);
            }
        }

        foreach (AudioListener listener in FindObjectsByType<AudioListener>(FindObjectsInactive.Include))
        {
            if (listener.gameObject.scene == gameObject.scene)
            {
                Destroy(listener);
            }
        }

        foreach (EventSystem es in FindObjectsByType<EventSystem>(FindObjectsInactive.Include))
        {
            if (es.gameObject.scene == gameObject.scene)
            {
                Destroy(es.gameObject);
            }
        }
    }

    private void Start()
    {
        RawImage image = GetComponent<RawImage>();

        if (GameSettings.OpenedOverScene)
        {
            if (GameSettings.PreviousScreenshot != null)
            {
                image.texture = GameSettings.PreviousScreenshot;
                image.color = tint;
            }
            else
            {
                //a dark see-through layer
                image.texture = null;
                image.color = new Color(0f, 0f, 0f, 0.7f);
            }

            // paused scene can't be clicked
            image.raycastTarget = true;

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas.sortingOrder = 500;
            }
        }
        else
        {
            image.texture = null;
            image.color = fallbackColor;
            image.raycastTarget = false;
        }
    }
}