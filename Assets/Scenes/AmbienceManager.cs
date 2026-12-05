using UnityEngine;

/// <summary>
/// Jungle atmosphere: random bird chirps and cricket trills, plus gentle
/// falling leaves drifting down around the player. Auto-created by GameManager.
/// </summary>
public class AmbienceManager : MonoBehaviour
{
    [Header("Sound timing (seconds)")]
    public float birdMinGap = 5f;
    public float birdMaxGap = 12f;
    public float cricketMinGap = 9f;
    public float cricketMaxGap = 18f;

    private float nextBird;
    private float nextCricket;
    private ParticleSystem leaves;
    private Transform player;

    void Start()
    {
        if (GameManager.Instance != null) player = GameManager.Instance.player;
        nextBird = Time.time + Random.Range(2f, 6f);
        nextCricket = Time.time + Random.Range(6f, 12f);
        BuildLeaves();
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm != null && (gm.IsGameOver || gm.IsDying)) return;

        if (Time.time >= nextBird)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayBird();
            nextBird = Time.time + Random.Range(birdMinGap, birdMaxGap);
        }
        if (Time.time >= nextCricket)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCricket();
            nextCricket = Time.time + Random.Range(cricketMinGap, cricketMaxGap);
        }

        // keep the leaf emitter above/ahead of the player
        if (leaves != null && player != null)
            leaves.transform.position = player.position + new Vector3(0f, 7f, 10f);
    }

    void BuildLeaves()
    {
        var go = new GameObject("FallingLeaves");
        go.transform.SetParent(transform);

        leaves = go.AddComponent<ParticleSystem>();
        var main = leaves.main;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.35f, 0.6f, 0.2f, 0.85f),
            new Color(0.75f, 0.7f, 0.25f, 0.85f));
        main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.14f);
        main.startSpeed = 0.15f;
        main.startLifetime = 7f;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0.025f;
        main.maxParticles = 90;
        main.useUnscaledTime = true;   // keep drifting on the paused home screen

        var em = leaves.emission;
        em.rateOverTime = 5f;

        var sh = leaves.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(12f, 0.5f, 18f);

        // slight sideways drift so they flutter
        var vel = leaves.velocityOverLifetime;
        vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(-0.25f, 0.25f);
        vel.z = new ParticleSystem.MinMaxCurve(-0.1f, 0.1f);

        var r = leaves.GetComponent<ParticleSystemRenderer>();
        Shader shd = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shd == null) shd = Shader.Find("Particles/Standard Unlit");
        if (shd == null) shd = Shader.Find("Sprites/Default");
        r.material = new Material(shd);
    }
}
