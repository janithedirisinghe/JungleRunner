using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }

    [Header("Distance Thresholds")]
    public float easyUntil = 200f;
    public float mediumUntil = 600f;
    public float hardUntil = 1200f;

    [Header("Speed Scaling")]
    public float easySpeed = 8f;
    public float mediumSpeed = 13f;
    public float hardSpeed = 18f;
    public float maxSpeed = 24f;

    [Header("Obstacle Density")]
    public float easyRowChance = 0.5f;
    public float hardRowChance = 0.9f;

    [Header("Special Segment Multiplier")]
    public float easySpecialMult = 0.6f;
    public float hardSpecialMult = 1.5f;

    public float DifficultyMultiplier { get; private set; } = 1f;
    public float CurrentRowChance { get; private set; }
    public float TargetSpeed { get; private set; }

    private Transform player;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    void Start()
    {
        if (GameManager.Instance != null)
            player = GameManager.Instance.player;
        CurrentRowChance = easyRowChance;
        TargetSpeed = easySpeed;
    }

    void Update()
    {
        if (player == null) return;
        float dist = player.position.z;

        float t;
        if (dist < easyUntil) t = 0f;
        else if (dist < mediumUntil) t = Mathf.InverseLerp(easyUntil, mediumUntil, dist) * 0.5f;
        else if (dist < hardUntil) t = 0.5f + Mathf.InverseLerp(mediumUntil, hardUntil, dist) * 0.5f;
        else t = 1f;

        DifficultyMultiplier = Mathf.Lerp(easySpecialMult, hardSpecialMult, t);
        CurrentRowChance = Mathf.Lerp(easyRowChance, hardRowChance, t);

        if (t < 0.33f)
            TargetSpeed = Mathf.Lerp(easySpeed, mediumSpeed, t / 0.33f);
        else if (t < 0.66f)
            TargetSpeed = Mathf.Lerp(mediumSpeed, hardSpeed, (t - 0.33f) / 0.33f);
        else
            TargetSpeed = Mathf.Lerp(hardSpeed, maxSpeed, (t - 0.66f) / 0.34f);
    }
}
