using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


[RequireComponent(typeof(RawImage))]
public class SettingsBackdrop : MonoBehaviour
{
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
        image.texture = null;

        if (GameSettings.OpenedOverScene)
        {
            image.color = new Color(0f, 0f, 0f, 0f);
            image.raycastTarget = true;

            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas.sortingOrder = 500;
            }
        }
        else
        {
            image.color = fallbackColor;
            image.raycastTarget = false;
        }
    }
}