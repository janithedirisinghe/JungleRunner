using UnityEngine;

/// <summary>
/// Jungle-side atmosphere for one segment:
///  • recolours the segment's own Left/RightFogWall to the jungle shade (black);
///  • a black curtain per side — clear at the tree line, rising into a tall wall that
///    hides the ground-plate edges and the side horizon;
///  • a thick, low fog band along the curtain's base so it never shows a hard edge.
/// Nothing is placed over the track. Fog colour follows SkyCycler (time of day + weather).
/// Keep fog volumes low: seen down the track's length, a tall particle box stacks into a solid-looking wall.
/// </summary>
public class GroundFog : MonoBehaviour
{
    public float segmentLength = 30f;

    [Header("Shade Curtain (metres from track centre)")]
    public float curtainInner = 9f;
    public float curtainOuter = 13f;
    public float curtainHeight = 8f;
    public float curtainTopExtra = 40f;

    [Header("Segment fog walls (LeftFogWall / RightFogWall, material 'SideFog')")]
    public string fogWallMaterial = "SideFog";

    [Header("Base Fog (hides where the walls meet the ground)")]
    public float baseInner = 5.5f;
    public float baseDepth = 2.5f;
    public float baseHeight = 2f;
    public float baseSize = 3.5f;
    public float baseRate = 16f;
    [Range(0f, 1f)] public float baseAlpha = 0.75f;

    private ParticleSystem[] bases;

    private static Material fogMat;
    private static Material curtainMat;
    private static Material wallMat;
    private static Mesh leftCurtain, rightCurtain;
    private static Texture2D softCircle;
    private static int lastShadeFrame = -1;

    void OnEnable()
    {
        if (bases == null)
        {
            ShadeFogWalls();
            BuildCurtain("LeftShade", -1f);
            BuildCurtain("RightShade", 1f);
            bases = new[]
            {
                BuildFog("LeftBaseFog", -1f, baseInner, baseDepth, baseHeight * 0.4f, baseHeight, baseSize, baseRate),
                BuildFog("RightBaseFog", 1f, baseInner, baseDepth, baseHeight * 0.4f, baseHeight, baseSize, baseRate),
            };
        }
        SyncColors();
        foreach (var ps in bases) ps.Play();
    }

    void OnDisable()
    {
        if (bases != null) foreach (var ps in bases) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void LateUpdate() => SyncColors();

    void SyncColors()
    {
        Color shade = SkyCycler.SideShade;
        Color fog = SkyCycler.MistColor;
        float amount = SkyCycler.SideFogAmount;

        if (lastShadeFrame != Time.frameCount)
        {
            lastShadeFrame = Time.frameCount;
            if (curtainMat != null) curtainMat.color = shade;
            if (wallMat != null) wallMat.color = new Color(shade.r, shade.g, shade.b, 1f);
        }

        Color b = fog;
        b.a = Mathf.Clamp01(baseAlpha * amount);
        if (bases != null) foreach (var ps in bases) SetColor(ps, b);
    }

    static void SetColor(ParticleSystem ps, Color c)
    {
        var main = ps.main;
        main.startColor = c;
    }

    // ── Segment fog walls ──
    void ShadeFogWalls()
    {
        foreach (var r in GetComponentsInChildren<MeshRenderer>(true))
        {
            var m = r.sharedMaterial;
            if (m == null || (m != wallMat && !m.name.StartsWith(fogWallMaterial))) continue;
            if (wallMat == null)
            {
                wallMat = new Material(m) { name = "SideFog_Shade" };
                wallMat.color = Color.black;
                // write depth and draw before transparents, so transparent water behind the wall
                // can't paint over it, while the base fog still draws over the wall's foot
                wallMat.SetFloat("_ZWrite", 1f);
                wallMat.renderQueue = 2450;
            }
            r.sharedMaterial = wallMat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    // ── Curtain ──
    void BuildCurtain(string name, float side)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        if (side < 0f && leftCurtain == null) leftCurtain = BuildCurtainMesh(-1f);
        if (side > 0f && rightCurtain == null) rightCurtain = BuildCurtainMesh(1f);
        go.AddComponent<MeshFilter>().sharedMesh = side < 0f ? leftCurtain : rightCurtain;
        var mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = GetCurtainMat();
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    Mesh BuildCurtainMesh(float side)
    {
        // cross-section: fades in just behind the tree line, curves up, then a tall wall that hides the horizon
        const int cols = 9;
        var verts = new Vector3[(cols + 1) * 2];
        var colors = new Color[verts.Length];
        for (int i = 0; i <= cols; i++)
        {
            float x, y, a;
            if (i < cols)
            {
                float s = i / (float)(cols - 1);
                x = Mathf.Lerp(curtainInner, curtainOuter, s);
                y = -0.5f + curtainHeight * Mathf.Pow(s, 2.2f);
                a = s * s * (3f - 2f * s);
            }
            else
            {
                x = curtainOuter;
                y = curtainHeight + curtainTopExtra;
                a = 1f;
            }
            verts[i * 2] = new Vector3(side * x, y, 0f);
            verts[i * 2 + 1] = new Vector3(side * x, y, segmentLength);
            colors[i * 2] = colors[i * 2 + 1] = new Color(1f, 1f, 1f, a);
        }

        var tris = new int[cols * 6];
        for (int i = 0; i < cols; i++)
        {
            int v = i * 2, t = i * 6;
            tris[t] = v; tris[t + 1] = v + 1; tris[t + 2] = v + 2;
            tris[t + 3] = v + 1; tris[t + 4] = v + 3; tris[t + 5] = v + 2;
        }

        var m = new Mesh { name = "JungleShadeCurtain" };
        m.vertices = verts;
        m.colors = colors;
        m.triangles = tris;
        m.RecalculateBounds();
        return m;
    }

    static Material GetCurtainMat()
    {
        if (curtainMat != null) return curtainMat;
        curtainMat = MakeTransparent();
        curtainMat.SetFloat("_Cull", 0f);
        curtainMat.renderQueue = 2990;   // before the fog so fog drifts in front
        curtainMat.color = SkyCycler.SideShade;
        return curtainMat;
    }

    // ── Fog particles ──
    ParticleSystem BuildFog(string name, float side, float inner, float depth, float y, float height, float size, float rate)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        // billboards reach size/2 toward the track, so inner keeps the lanes clear
        go.transform.localPosition = new Vector3(side * (inner + depth * 0.5f), y, segmentLength * 0.5f);

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 8f;
        main.loop = true;
        main.prewarm = true;
        main.playOnAwake = false;
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.75f, size);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.02f, 0.1f);
        main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 11f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = Mathf.CeilToInt(rate * 12f);

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(depth, height * 0.5f, segmentLength);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(1f, 0.3f),
                new GradientAlphaKey(1f, 0.7f),
                new GradientAlphaKey(0f, 1f)
            });
        col.color = g;

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);

        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0.85f)));

        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.material = GetFogMat();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sortMode = ParticleSystemSortMode.Distance;
        r.minParticleSize = 0f;
        r.maxParticleSize = 0.35f;   // caps puffs next to the camera so they can't fill the screen

        return ps;
    }

    static Material GetFogMat()
    {
        if (fogMat != null) return fogMat;
        fogMat = MakeTransparent();
        fogMat.mainTexture = GetSoftCircle();

        // fade puffs out as they approach the camera
        const float near = 2f, far = 8f;
        fogMat.SetFloat("_CameraFadingEnabled", 1f);
        fogMat.SetVector("_CameraFadeParams", new Vector4(near, 1f / (far - near), 0f, 0f));
        fogMat.EnableKeyword("_FADING_ON");
        fogMat.renderQueue = 3000;
        return fogMat;
    }

    static Material MakeTransparent()
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (sh == null) sh = Shader.Find("Particles/Standard Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        var m = new Material(sh);
        m.SetFloat("_Surface", 1f);
        m.SetFloat("_Blend", 0f);
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        return m;
    }

    static Texture2D GetSoftCircle()
    {
        if (softCircle != null) return softCircle;

        const int size = 64;
        float c = size * 0.5f;
        softCircle = new Texture2D(size, size, TextureFormat.ARGB32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f - c) / c, dy = (y + 0.5f - c) / c;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                a = a * a * (3f - 2f * a);
                softCircle.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
        softCircle.Apply();
        return softCircle;
    }
}
