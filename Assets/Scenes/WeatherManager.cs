using UnityEngine;

/// <summary>
/// Weather layered on top of the day/night cycle: Clear → Overcast → Rain.
/// Changes every few hundred metres and fades in/out over time.
/// SkyCycler reads Overcast/Rain to grey the fog, dim the sun and thicken the side mist.
/// Rain streaks and a procedural rain loop follow the player. Auto-created by GameManager.
/// </summary>
public class WeatherManager : MonoBehaviour
{
    public enum Weather { Clear, Overcast, Rain }

    public static WeatherManager Instance { get; private set; }

    [Header("Timing (metres)")]
    public float clearStartDistance = 200f;
    public float minSpell = 300f;
    public float maxSpell = 600f;
    public float blendSeconds = 6f;

    [Header("Chances")]
    [Range(0f, 1f)] public float clearToOvercast = 0.85f;
    [Range(0f, 1f)] public float overcastToRain = 0.75f;
    [Range(0f, 1f)] public float rainContinues = 0.5f;

    [Header("Rain")]
    public float maxRainRate = 420f;
    [Range(0f, 1f)] public float rainVolume = 0.35f;

    public Weather Current { get; private set; } = Weather.Clear;
    public float Overcast { get; private set; }
    public float Rain { get; private set; }

    private Transform player;
    private ParticleSystem rain;
    private AudioSource rainAudio;
    private float nextChangeZ;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (GameManager.Instance != null) player = GameManager.Instance.player;
        nextChangeZ = clearStartDistance;
        BuildRain();
        BuildRainAudio();
    }

    void Update()
    {
        if (player == null) return;

        if (player.position.z >= nextChangeZ)
        {
            Current = PickNext(Current);
            nextChangeZ = player.position.z + Random.Range(minSpell, maxSpell);
        }

        float step = Time.deltaTime / Mathf.Max(0.01f, blendSeconds);
        Overcast = Mathf.MoveTowards(Overcast, Current == Weather.Clear ? 0f : 1f, step);
        Rain = Mathf.MoveTowards(Rain, Current == Weather.Rain ? 1f : 0f, step);

        if (rain != null)
        {
            rain.transform.position = player.position + new Vector3(0f, 11f, 10f);
            var em = rain.emission;
            em.rateOverTime = Rain * maxRainRate;
        }

        if (rainAudio != null)
        {
            var am = AudioManager.Instance;
            float sfx = am == null ? 1f : (am.SfxOn ? am.sfxVolume : 0f);
            rainAudio.volume = Rain * rainVolume * sfx;
            if (rainAudio.volume > 0.001f) { if (!rainAudio.isPlaying) rainAudio.Play(); }
            else if (rainAudio.isPlaying) rainAudio.Stop();
        }
    }

    Weather PickNext(Weather w)
    {
        switch (w)
        {
            case Weather.Clear:    return Random.value < clearToOvercast ? Weather.Overcast : Weather.Clear;
            case Weather.Overcast: return Random.value < overcastToRain ? Weather.Rain : Weather.Clear;
            default:               return Random.value < rainContinues ? Weather.Rain : Weather.Overcast;
        }
    }

    void BuildRain()
    {
        var go = new GameObject("Rain");
        go.transform.SetParent(transform);

        rain = go.AddComponent<ParticleSystem>();
        rain.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = rain.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startColor = new Color(0.78f, 0.84f, 0.95f, 0.45f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.025f, 0.045f);
        main.startSpeed = 0f;
        main.startLifetime = 0.6f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 600;

        var em = rain.emission;
        em.rateOverTime = 0f;

        var sh = rain.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(24f, 0.5f, 32f);

        var vel = rain.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.World;
        vel.x = new ParticleSystem.MinMaxCurve(-0.6f);
        vel.y = new ParticleSystem.MinMaxCurve(-24f);
        vel.z = new ParticleSystem.MinMaxCurve(-1.5f);

        var r = rain.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.055f;
        r.lengthScale = 1f;
        Shader shd = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shd == null) shd = Shader.Find("Particles/Standard Unlit");
        if (shd == null) shd = Shader.Find("Sprites/Default");
        var mat = new Material(shd);
        mat.SetFloat("_Surface", 1f);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;
        r.material = mat;

        rain.Play();
    }

    void BuildRainAudio()
    {
        const int sr = 22050;
        int n = sr * 2;
        var data = new float[n];
        float lp = 0f, lp2 = 0f;
        var rng = new System.Random(7);
        for (int k = 0; k < n; k++)
        {
            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            lp += 0.25f * (white - lp);
            lp2 += 0.05f * (white - lp2);
            data[k] = (lp - lp2 * 0.6f) * 0.8f;
        }
        // crossfade the loop seam
        int fade = sr / 10;
        for (int k = 0; k < fade; k++)
        {
            float t = k / (float)fade;
            data[k] = data[k] * t + data[n - fade + k] * (1f - t);
        }
        var clip = AudioClip.Create("rain_loop", n - fade, 1, sr, false);
        var trimmed = new float[n - fade];
        System.Array.Copy(data, trimmed, n - fade);
        clip.SetData(trimmed, 0);

        rainAudio = gameObject.AddComponent<AudioSource>();
        rainAudio.clip = clip;
        rainAudio.loop = true;
        rainAudio.playOnAwake = false;
        rainAudio.spatialBlend = 0f;
        rainAudio.volume = 0f;
    }
}
