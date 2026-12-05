using UnityEngine;

/// <summary>
/// Particle effects built entirely in code — no prefabs or textures needed.
/// Coin sparkle, death burst, power-up glow, and a dust trail for the player.
/// Auto-created by GameManager.
/// </summary>
public class EffectsManager : MonoBehaviour
{
    public static EffectsManager Instance { get; private set; }

    private ParticleSystem coinPS;
    private ParticleSystem deathPS;
    private ParticleSystem powerPS;
    private static Material particleMat;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        coinPS  = BuildBurst("CoinBurst",  new Color(1f, 0.85f, 0.2f), 0.14f, 3.5f, 0.45f);
        deathPS = BuildBurst("DeathBurst", new Color(0.8f, 0.25f, 0.1f), 0.22f, 5f, 0.7f);
        powerPS = BuildBurst("PowerBurst", new Color(0.3f, 0.9f, 1f),   0.16f, 4f, 0.6f);
    }

    public void CoinBurst(Vector3 pos)  => Emit(coinPS, pos, 10);
    public void DeathBurst(Vector3 pos) => Emit(deathPS, pos, 28);
    public void PowerBurst(Vector3 pos) => Emit(powerPS, pos, 18);

    void Emit(ParticleSystem ps, Vector3 pos, int count)
    {
        if (ps == null) return;
        ps.transform.position = pos;
        ps.Emit(count);
    }

    /// <summary>Attach a running dust trail to the player's feet.</summary>
    public void AttachDustTrail(Transform parent)
    {
        if (parent == null || parent.Find("DustTrail") != null) return;

        var go = new GameObject("DustTrail");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 0.1f, -0.25f);

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = new Color(0.55f, 0.45f, 0.3f, 0.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
        main.startSpeed = 0.6f;
        main.startLifetime = 0.5f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 120;

        var em = ps.emission;
        em.rateOverTime = 22f;

        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Cone;
        sh.angle = 30f;
        sh.radius = 0.08f;
        go.transform.localRotation = Quaternion.Euler(-100f, 0f, 0f); // puff backward/up

        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.material = GetParticleMat();
    }

    ParticleSystem BuildBurst(string name, Color color, float size, float speed, float life)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform);

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startColor = color;
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
        main.startLifetime = life;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 300;
        main.gravityModifier = 0.5f;

        var em = ps.emission;
        em.enabled = false;

        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Sphere;
        sh.radius = 0.2f;

        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.material = GetParticleMat();
        return ps;
    }

    static Material GetParticleMat()
    {
        if (particleMat != null) return particleMat;
        Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (sh == null) sh = Shader.Find("Particles/Standard Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        particleMat = new Material(sh);
        return particleMat;
    }
}
