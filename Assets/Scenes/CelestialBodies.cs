using UnityEngine;

/// <summary>
/// Sun and moon that rise and set over the end of the track, driven by SkyCycler.CyclePosition.
/// Sun is up from dawn through day and sets during sunset; the moon takes the opposite half.
/// Drawn far behind the scene with a fog-free sprite shader, so trees, walls and the
/// fogged far track naturally hide them as they sink. Auto-created by GameManager.
/// </summary>
public class CelestialBodies : MonoBehaviour
{
    [Header("Placement")]
    public float distance = 800f;
    [Tooltip("Highest point of the arc above the horizon, in degrees. The open sky above the track is narrow.")]
    public float maxElevation = 18f;
    [Tooltip("Sideways drift across the arc, in degrees (rises on one side, sets on the other).")]
    public float yawSwing = 10f;

    [Header("Timing (fraction of the cycle where each body touches the horizon on the way up)")]
    [Range(0f, 1f)] public float sunRise = 0.8f;
    [Range(0f, 1f)] public float moonRise = 0.3f;

    [Header("Size (degrees across, including glow)")]
    public float sunSize = 11f;
    public float moonSize = 7f;

    [Header("Colour")]
    public Color sunHigh = new Color(1f, 0.95f, 0.8f);
    public Color sunLow = new Color(1f, 0.45f, 0.18f);
    public Color moonColor = new Color(0.82f, 0.88f, 1f);
    [Range(0f, 1f)] public float cloudDim = 0.65f;

    private SpriteRenderer sun, moon;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        sun = MakeBody("Sun", BuildSunTexture());
        moon = MakeBody("Moon", BuildMoonTexture());
    }

    void LateUpdate()
    {
        if (cam == null) { cam = Camera.main; if (cam == null) return; }

        float p = SkyCycler.CyclePosition;
        var w = WeatherManager.Instance;
        float cloud = w != null ? Mathf.Max(w.Overcast, w.Rain) : 0f;
        float clarity = 1f - cloudDim * cloud;

        float sunH = Place(sun, p, sunRise, sunSize, -1f);
        Color sc = Color.Lerp(sunLow, sunHigh, Mathf.Clamp01(sunH * 2.5f));
        sc.a = Visibility(sunH) * clarity;
        sun.color = sc;

        float moonH = Place(moon, p, moonRise, moonSize, 1f);
        Color mc = moonColor;
        mc.a = Visibility(moonH) * clarity;
        moon.color = mc;
    }

    // returns height on the arc: 0 at the horizon, 1 at the top, negative below the horizon
    float Place(SpriteRenderer body, float p, float rise, float sizeDeg, float side)
    {
        float arc = Mathf.Repeat(p - rise, 1f) * 2f;          // 0..1 while above the horizon
        float h = Mathf.Sin(arc * Mathf.PI);                  // 0 → 1 → 0, negative below
        float elev = h * maxElevation;
        float yaw = side * Mathf.Lerp(-yawSwing, yawSwing, Mathf.Clamp01(arc));

        Vector3 dir = Quaternion.Euler(-elev, yaw, 0f) * Vector3.forward;
        Transform t = body.transform;
        t.position = cam.transform.position + dir * distance;
        t.rotation = Quaternion.LookRotation(dir);
        float worldSize = 2f * distance * Mathf.Tan(sizeDeg * 0.5f * Mathf.Deg2Rad);
        t.localScale = Vector3.one * worldSize;

        body.enabled = h > -0.05f;
        return h;
    }

    static float Visibility(float h) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.02f, 0.12f, h));

    SpriteRenderer MakeBody(string name, Texture2D tex)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        // pixelsPerUnit = texture width → sprite is 1 unit across, so localScale = world size
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        sr.sortingOrder = -1000;   // behind other transparents; trees and fogged geometry occlude it via depth
        return sr;
    }

    static Texture2D NewTex(int size) => new Texture2D(size, size, TextureFormat.ARGB32, false)
    {
        filterMode = FilterMode.Bilinear,
        wrapMode = TextureWrapMode.Clamp
    };

    static Texture2D BuildSunTexture()
    {
        const int size = 128;
        var tex = NewTex(size);
        float c = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(c, c)) / c;
                float core = 1f - Mathf.SmoothStep(0.24f, 0.30f, d);
                float glow = Mathf.Pow(Mathf.Clamp01(1f - d), 2.5f) * 0.55f;
                float a = Mathf.Clamp01(core + glow);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        return tex;
    }

    static Texture2D BuildMoonTexture()
    {
        const int size = 128;
        var tex = NewTex(size);
        float c = size * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(c, c)) / c;
                float disc = 1f - Mathf.SmoothStep(0.36f, 0.40f, d);
                float glow = Mathf.Pow(Mathf.Clamp01(1f - d), 3f) * 0.3f;

                // soft darker patches for craters / maria
                float n = Mathf.PerlinNoise(x * 0.06f + 3.1f, y * 0.06f + 7.7f) * 0.6f
                        + Mathf.PerlinNoise(x * 0.15f + 11f, y * 0.15f + 2f) * 0.4f;
                float shade = Mathf.Lerp(1f, 0.72f, Mathf.SmoothStep(0.45f, 0.7f, n));

                float v = disc > 0.01f ? shade : 1f;
                float a = Mathf.Clamp01(disc + glow * (1f - disc));
                tex.SetPixel(x, y, new Color(v, v, v, a));
            }
        tex.Apply();
        return tex;
    }
}
