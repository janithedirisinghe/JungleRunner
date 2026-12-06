using UnityEngine;

/// <summary>
/// Owns all atmosphere: day → sunset → night → dawn driven by run distance,
/// layered with WeatherManager (overcast / rain) and cave darkness.
/// Drives linear distance fog, ambient light, sun colour/intensity/rotation,
/// the camera background and the side-mist density used by GroundFog.
/// Auto-created by GameManager.
/// </summary>
public class SkyCycler : MonoBehaviour
{
    [System.Serializable]
    public class Phase
    {
        public string name;
        public Color fog;
        public Color mist;
        public Color ambient;
        public Color sun;
        public float sunIntensity = 1f;
        public float sunPitch = 50f;
        public float sunYaw = 30f;
        public float sideFog = 1f;
    }

    public Phase[] phases;
    public float cycleDistance = 1200f;
    [Range(0f, 0.9f)] public float holdFraction = 0.45f;
    public Light sun;
    public Transform player;

    [Header("Distance Fog")]
    public float fogStart = 45f;
    [Tooltip("Keep below the segment spawn distance (~165 m ahead) so new segments appear inside full fog.")]
    public float fogEnd = 150f;

    [Header("Jungle Side Shade")]
    public Color jungleShade = Color.black;
    [Tooltip("Side walls / sky colour = jungleShade blended toward the current fog by this much. 0 = always black.")]
    [Range(0f, 1f)] public float wallBrightness = 0.35f;

    [Header("Cave")]
    public float caveBlendSpeed = 1.5f;

    public static float SideFogAmount { get; private set; } = 1f;
    public static Color SideShade { get; private set; } = Color.black;
    /// <summary>0..1 position in the day cycle. 0 = Day, 0.25 = Sunset, 0.5 = Night, 0.75 = Dawn.</summary>
    public static float CyclePosition { get; private set; }
    /// <summary>Time-of-day colour for visible mist (distance fog itself uses SideShade).</summary>
    public static Color MistColor { get; private set; } = Color.grey;

    private float caveBlend;
    private Color caveFog;
    private float caveStart, caveEnd, caveDim = 1f;
    private Camera cam;

    void Start()
    {
        phases = DefaultPhases();

        if (sun == null)
        {
            sun = RenderSettings.sun;
            if (sun == null)
                foreach (var l in FindObjectsOfType<Light>())
                    if (l.type == LightType.Directional) { sun = l; break; }
        }

        if (player == null && GameManager.Instance != null)
            player = GameManager.Instance.player;

        cam = Camera.main;
        if (cam != null) cam.clearFlags = CameraClearFlags.SolidColor;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        Apply(0f);
    }

    void Update()
    {
        if (player == null) return;
        Apply(player.position.z);
    }

    void Apply(float z)
    {
        // ── time of day ──
        CyclePosition = Mathf.Repeat(z, cycleDistance) / cycleDistance;
        float t = CyclePosition * phases.Length;
        int i = Mathf.FloorToInt(t) % phases.Length;
        Phase a = phases[i], b = phases[(i + 1) % phases.Length];
        float f = Mathf.InverseLerp(holdFraction, 1f, t - Mathf.Floor(t));
        f = f * f * (3f - 2f * f);

        Color fog = Color.Lerp(a.fog, b.fog, f);
        Color mist = Color.Lerp(a.mist, b.mist, f);
        Color ambient = Color.Lerp(a.ambient, b.ambient, f);
        Color sunCol = Color.Lerp(a.sun, b.sun, f);
        float sunInt = Mathf.Lerp(a.sunIntensity, b.sunIntensity, f);
        float side = Mathf.Lerp(a.sideFog, b.sideFog, f);
        Quaternion sunRot = Quaternion.Slerp(
            Quaternion.Euler(a.sunPitch, a.sunYaw, 0f),
            Quaternion.Euler(b.sunPitch, b.sunYaw, 0f), f);
        float start = fogStart, end = fogEnd;

        // ── weather ──
        var w = WeatherManager.Instance;
        if (w != null)
        {
            float cloud = Mathf.Max(w.Overcast, w.Rain);
            float lum = fog.r * 0.3f + fog.g * 0.59f + fog.b * 0.11f;
            Color grey = new Color(lum * 0.92f, lum * 0.95f, lum);
            fog = Color.Lerp(fog, grey, cloud * 0.7f);
            float mistLum = mist.r * 0.3f + mist.g * 0.59f + mist.b * 0.11f;
            mist = Color.Lerp(mist, new Color(mistLum, mistLum, mistLum), cloud * 0.3f);
            ambient *= 1f - 0.2f * cloud - 0.1f * w.Rain;
            sunInt *= 1f - 0.55f * cloud;
            start *= 1f - 0.4f * w.Rain;
            end *= 1f - 0.3f * w.Rain;
            side *= 1f + 0.25f * cloud + 0.5f * w.Rain;
        }

        // ── jungle shade: a darker version of the current fog, so walls and sky follow the time of day.
        // Distance fog uses the same colour, so walls fade into themselves and meet the sky with no visible edge.
        Color shadeCol = Color.Lerp(jungleShade, fog, wallBrightness);
        shadeCol.a = 1f;
        fog = shadeCol;

        // ── cave ──
        var cave = SegmentDarkness.Active;
        if (cave != null)
        {
            caveFog = cave.darkFogColor;
            caveStart = cave.darkFogStart;
            caveEnd = cave.darkFogEnd;
            caveDim = cave.ambientDimFactor;
        }
        caveBlend = Mathf.MoveTowards(caveBlend, cave != null ? 1f : 0f, caveBlendSpeed * Time.deltaTime);
        if (caveBlend > 0f)
        {
            fog = Color.Lerp(fog, caveFog, caveBlend);
            start = Mathf.Lerp(start, caveStart, caveBlend);
            end = Mathf.Lerp(end, caveEnd, caveBlend);
            ambient *= Mathf.Lerp(1f, caveDim, caveBlend);
            sunInt *= Mathf.Lerp(1f, caveDim, caveBlend);
        }

        RenderSettings.fogColor = fog;
        RenderSettings.fogStartDistance = start;
        RenderSettings.fogEndDistance = end;
        RenderSettings.ambientLight = ambient;
        SideFogAmount = side;
        SideShade = shadeCol;
        MistColor = mist;

        if (cam == null) cam = Camera.main;
        if (cam != null) cam.backgroundColor = fog;

        if (sun != null)
        {
            sun.color = sunCol;
            sun.intensity = sunInt;
            sun.transform.rotation = sunRot;
        }
    }

    static Phase[] DefaultPhases() => new Phase[]
    {
        new Phase { name = "Day",
            mist = new Color(0.40f, 0.50f, 0.44f), fog = new Color(0.46f, 0.52f, 0.54f), ambient = new Color(0.42f, 0.45f, 0.43f),
            sun = new Color(0.86f, 0.90f, 0.93f), sunIntensity = 0.65f, sunPitch = 55f, sunYaw = 30f, sideFog = 1f },
        new Phase { name = "Sunset",
            mist = new Color(0.90f, 0.52f, 0.30f), fog = new Color(1.00f, 0.56f, 0.32f), ambient = new Color(0.60f, 0.42f, 0.34f),
            sun = new Color(1f, 0.52f, 0.25f), sunIntensity = 1.05f, sunPitch = 10f, sunYaw = 70f, sideFog = 1f },
        new Phase { name = "Night",
            mist = new Color(0.14f, 0.19f, 0.36f), fog = new Color(0.04f, 0.06f, 0.15f), ambient = new Color(0.22f, 0.27f, 0.42f),
            sun = new Color(0.55f, 0.65f, 1f), sunIntensity = 0.45f, sunPitch = 50f, sunYaw = -20f, sideFog = 1.4f },
        new Phase { name = "Dawn",
            mist = new Color(0.72f, 0.50f, 0.64f), fog = new Color(0.66f, 0.52f, 0.62f), ambient = new Color(0.44f, 0.40f, 0.46f),
            sun = new Color(1f, 0.72f, 0.70f), sunIntensity = 0.7f, sunPitch = 10f, sunYaw = -70f, sideFog = 1.1f },
    };
}
