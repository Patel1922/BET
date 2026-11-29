using UnityEngine;
using UnityEngine.UI;

// Applies the saved brightness in EVERY scene automatically.
public class ScreenDimmer : MonoBehaviour
{
    private static ScreenDimmer instance;
    private Image overlay;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (instance != null)
        {
            instance.Apply();
            return;
        }

        GameObject go = new GameObject("ScreenDimmer", typeof(RectTransform));
        DontDestroyOnLoad(go);

        instance = go.AddComponent<ScreenDimmer>();
        instance.Build();
        instance.Apply();
    }

    private void Build()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000; // on top of everything

        GameObject imageObject = new GameObject("Overlay", typeof(RectTransform));
        imageObject.transform.SetParent(transform, false);

        overlay = imageObject.AddComponent<Image>();
        overlay.color = new Color(0f, 0f, 0f, 0f);
        overlay.raycastTarget = false; // taps pass straight through

        RectTransform rect = overlay.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void Apply()
    {
        if (overlay != null)
        {
            overlay.color = new Color(0f, 0f, 0f, 1f - GameSettings.Brightness);
        }
    }

    // Call this after changing the volume or brightness
    public static void Refresh()
    {
        if (instance != null)
        {
            instance.Apply();
        }
    }
}