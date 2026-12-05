using UnityEngine;
using System.Collections.Generic;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance { get; private set; }

    [Header("Magnet")]
    public float magnetRange = 5f;

    [Header("Speed Boost")]
    public float boostAmount = 6f;

    private readonly Dictionary<PowerUp.PowerUpType, float> activeTimers =
        new Dictionary<PowerUp.PowerUpType, float>();
    private readonly List<PowerUp.PowerUpType> tickKeys =
        new List<PowerUp.PowerUpType>(4);   // reused — no per-frame allocation

    public bool HasShield => IsActive(PowerUp.PowerUpType.Shield);
    public bool HasMagnet => IsActive(PowerUp.PowerUpType.Magnet);
    public bool HasMultiplier => IsActive(PowerUp.PowerUpType.Multiplier);
    public bool HasSpeedBoost => IsActive(PowerUp.PowerUpType.SpeedBoost);
    public int ScoreMultiplier => HasMultiplier ? 2 : 1;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    void Update()
    {
        if (activeTimers.Count == 0) return;
        tickKeys.Clear();
        foreach (var kv in activeTimers) tickKeys.Add(kv.Key);
        for (int i = 0; i < tickKeys.Count; i++)
        {
            activeTimers[tickKeys[i]] -= Time.deltaTime;
            if (activeTimers[tickKeys[i]] <= 0f) activeTimers.Remove(tickKeys[i]);
        }
    }

    public void ActivatePowerUp(PowerUp.PowerUpType type, float duration)
    {
        if (activeTimers.ContainsKey(type)) activeTimers[type] += duration;
        else activeTimers[type] = duration;

        var gm = GameManager.Instance;
        if (type == PowerUp.PowerUpType.SpeedBoost && gm != null && gm.player != null)
        {
            var pc = gm.player.GetComponent<PlayerController>();
            if (pc != null) pc.forwardSpeed += boostAmount;
        }

        // feedback
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPowerUp();
        Haptics.Medium();
        if (FloatingTextManager.Instance != null)
            FloatingTextManager.Instance.ShowCenter(TypeLabel(type), new Color(0.3f, 0.95f, 1f), 1.1f);
        if (EffectsManager.Instance != null && gm != null && gm.player != null)
            EffectsManager.Instance.PowerBurst(gm.player.position + Vector3.up);
    }

    static string TypeLabel(PowerUp.PowerUpType t)
    {
        switch (t)
        {
            case PowerUp.PowerUpType.Magnet: return "Magnet!";
            case PowerUp.PowerUpType.Shield: return "Shield!";
            case PowerUp.PowerUpType.Multiplier: return "2x Score!";
            case PowerUp.PowerUpType.SpeedBoost: return "Speed Boost!";
            default: return t.ToString();
        }
    }

    public bool TryConsumeShield()
    {
        if (!HasShield) return false;
        activeTimers.Remove(PowerUp.PowerUpType.Shield);
        return true;
    }

    public bool IsActive(PowerUp.PowerUpType type)
    {
        return activeTimers.TryGetValue(type, out float t) && t > 0f;
    }

    public float GetRemainingTime(PowerUp.PowerUpType type)
    {
        return activeTimers.TryGetValue(type, out float t) ? t : 0f;
    }
}
