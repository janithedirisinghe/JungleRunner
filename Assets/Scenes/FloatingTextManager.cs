using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Floating "+5" score popups and centered announcement text.
/// Builds its own overlay canvas and pools TMP labels — zero scene setup.
/// </summary>
public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance { get; private set; }

    private Canvas canvas;
    private readonly Queue<TextMeshProUGUI> pool = new Queue<TextMeshProUGUI>();
    private Camera cachedCam;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        var cgo = new GameObject("FloatingTextCanvas");
        cgo.transform.SetParent(transform);
        canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;
        cgo.AddComponent<UnityEngine.UI.CanvasScaler>();
    }

    Camera Cam()
    {
        if (cachedCam == null) cachedCam = Camera.main;
        return cachedCam;
    }

    /// <summary>Popup at a world position (e.g., "+5" at the coin).</summary>
    public void Show(string msg, Vector3 worldPos, Color color)
    {
        var cam = Cam();
        if (cam == null) return;
        Vector3 sp = cam.WorldToScreenPoint(worldPos);
        if (sp.z < 0f) return;
        StartCoroutine(Animate(GetLabel(msg, color, 36f), sp, 70f, 0.8f));
    }

    /// <summary>Big centered text (e.g., "Achievement unlocked!").</summary>
    public void ShowCenter(string msg, Color color, float duration = 1.6f)
    {
        Vector3 center = new Vector3(Screen.width * 0.5f, Screen.height * 0.62f, 0f);
        StartCoroutine(Animate(GetLabel(msg, color, 48f), center, 40f, duration));
    }

    TextMeshProUGUI GetLabel(string msg, Color color, float size)
    {
        TextMeshProUGUI t = (pool.Count > 0) ? pool.Dequeue() : CreateLabel();
        t.text = msg;
        t.color = color;
        t.fontSize = size;
        t.gameObject.SetActive(true);
        return t;
    }

    TextMeshProUGUI CreateLabel()
    {
        var go = new GameObject("FloatText");
        go.transform.SetParent(canvas.transform, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.alignment = TextAlignmentOptions.Center;
        t.fontStyle = FontStyles.Bold;
        t.raycastTarget = false;
        var rt = t.rectTransform;
        rt.sizeDelta = new Vector2(600f, 100f);
        return t;
    }

    IEnumerator Animate(TextMeshProUGUI t, Vector3 screenPos, float rise, float dur)
    {
        float elapsed = 0f;
        Color c = t.color;
        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            float f = elapsed / dur;
            t.transform.position = screenPos + Vector3.up * (rise * f);
            c.a = 1f - (f * f);
            t.color = c;
            yield return null;
        }
        t.gameObject.SetActive(false);
        pool.Enqueue(t);
    }
}
