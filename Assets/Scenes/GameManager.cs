using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public Transform player;

    public bool IsGameOver { get; private set; }
    public bool IsDying { get; private set; }
    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int RunCoins { get; private set; }          // coins banked this run
    public bool PlayerInvincible { get; private set; }

    [Header("Death Sequence")]
    public float slowMoScale = 0.25f;
    public float slowMoRealtime = 1.1f;

    [Header("Revive")]
    public int reviveCoinCost = 100;
    public float invincibleTime = 2.5f;
    private bool reviveUsed;

    [Header("Coin Combo")]
    public float comboWindow = 2f;
    public int maxCombo = 5;
    private int combo;
    private float lastCoinTime = -99f;

    private int coinScore;

    public bool CanRevive => !reviveUsed;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        Time.timeScale = 1f;
        EnsureSceneSystems();
    }

    /// <summary>Auto-creates helper systems so no manual scene wiring is needed.</summary>
    void EnsureSceneSystems()
    {
        if (GetComponent<DifficultyManager>() == null) gameObject.AddComponent<DifficultyManager>();
        if (GetComponent<PowerUpManager>() == null) gameObject.AddComponent<PowerUpManager>();
        Ensure<EffectsManager>();
        Ensure<FloatingTextManager>();
        Ensure<WeatherManager>();
        Ensure<SkyCycler>();
        Ensure<CelestialBodies>();
        Ensure<TutorialManager>();
        Ensure<AmbienceManager>();
    }

    static void Ensure<T>() where T : Component
    {
        if (FindObjectOfType<T>() == null)
            new GameObject(typeof(T).Name).AddComponent<T>();
    }

    void Update()
    {
        if (IsGameOver || IsDying || player == null) return;
        Score = Mathf.FloorToInt(player.position.z) + coinScore;
    }

    // ── Scoring ───────────────────────────────────────────────────
    public void AddScore(int amount) => coinScore += amount;

    /// <summary>Central coin pickup: combo, wallet, popup, SFX, particles.</summary>
    public void CollectCoin(int baseValue, Vector3 worldPos)
    {
        combo = (Time.time - lastCoinTime <= comboWindow) ? Mathf.Min(combo + 1, maxCombo) : 1;
        lastCoinTime = Time.time;

        int mult = (PowerUpManager.Instance != null) ? PowerUpManager.Instance.ScoreMultiplier : 1;
        int gained = baseValue * combo * mult;
        coinScore += gained;
        RunCoins += baseValue;
        CurrencyManager.AddCoins(baseValue);

        if (FloatingTextManager.Instance != null)
            FloatingTextManager.Instance.Show(
                combo > 1 ? "+" + gained + " x" + combo : "+" + gained,
                worldPos, new Color(1f, 0.85f, 0.2f));

        if (EffectsManager.Instance != null) EffectsManager.Instance.CoinBurst(worldPos);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin(combo);
        Haptics.Light();
        AchievementManager.NotifyCoins(baseValue);
    }

    public void NearMiss(Vector3 worldPos)
    {
        coinScore += 10;
        if (FloatingTextManager.Instance != null)
            FloatingTextManager.Instance.Show("Close! +10", worldPos, new Color(0.4f, 0.9f, 1f));
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySwoosh();
    }

    // ── Death & Revive ────────────────────────────────────────────
    public void GameOver()
    {
        if (IsGameOver || IsDying || PlayerInvincible) return;
        StartCoroutine(DeathSequence());
    }

    IEnumerator DeathSequence()
    {
        IsDying = true;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayDeath();
        Haptics.Heavy();
        CameraFollow.Shake(0.5f, 0.35f);
        if (EffectsManager.Instance != null && player != null)
            EffectsManager.Instance.DeathBurst(player.position + Vector3.up);

        var pc = (player != null) ? player.GetComponent<PlayerController>() : null;
        if (pc != null) pc.OnDeath();

        Time.timeScale = slowMoScale;                       // dramatic slow-mo
        yield return new WaitForSecondsRealtime(slowMoRealtime);
        Time.timeScale = 0f;

        IsDying = false;
        IsGameOver = true;

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("HighScore", HighScore);
        }
        PlayerPrefs.Save();

        float dist = (player != null) ? player.position.z : 0f;
        AchievementManager.OnRunEnd(dist, RunCoins);
        LeaderboardManager.SubmitScore(Score);
        RateUsManager.NotifyRunEnded();
    }

    public void ReviveWithCoins()
    {
        if (!CanRevive) return;
        if (!CurrencyManager.SpendCoins(reviveCoinCost)) return;
        DoRevive();
    }

    public void ReviveWithAd()
    {
        if (!CanRevive) return;
        if (AdsManager.Instance != null) AdsManager.Instance.ShowRewarded(DoRevive, null);
        else DoRevive();
    }

    void DoRevive()
    {
        reviveUsed = true;
        IsGameOver = false;
        ClearObstaclesAhead();

        var pc = (player != null) ? player.GetComponent<PlayerController>() : null;
        if (pc != null) pc.ReviveReset();

        Time.timeScale = 1f;
        StartCoroutine(InvincibilityWindow());
        if (AudioManager.Instance != null) AudioManager.Instance.PlayPowerUp();
        if (EffectsManager.Instance != null && player != null)
            EffectsManager.Instance.PowerBurst(player.position + Vector3.up);
    }

    IEnumerator InvincibilityWindow()
    {
        PlayerInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        PlayerInvincible = false;
    }

    void ClearObstaclesAhead()
    {
        if (player == null) return;
        Vector3 center = player.position + Vector3.forward * 25f;
        Collider[] hits = Physics.OverlapBox(center, new Vector3(4f, 6f, 28f));
        foreach (var h in hits)
            if (h.CompareTag("Obstacle")) h.gameObject.SetActive(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
