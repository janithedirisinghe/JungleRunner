using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gameplay UI: HUD, pause, revive offer with countdown, game over, settings.
/// Every reference is optional (null-safe) — assign what you have, add the
/// rest when you build the panels.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("In-game HUD")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI coinsText;        // coins collected this run
    public GameObject pauseButton;

    [Header("Start")]
    public GameObject startPanel;

    [Header("Pause")]
    public GameObject pausePanel;

    [Header("Revive")]
    public GameObject revivePanel;
    public TextMeshProUGUI reviveCountdownText;
    public TextMeshProUGUI reviveCostText;
    public float reviveWindow = 5f;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI runCoinsText;

    [Header("Settings")]
    public GameObject settingsPanel;

    [Header("Scenes")]
    public string mainMenuScene = "MainMenu";

    [Header("Generated UI")]
    public bool useGeneratedUI = true;
    public GameObject leaderboardPanel;

    private static bool skipStartScreen = false;
    private bool deathHandled;
    private bool reviveShowing;
    private float reviveTimer;
    private int lastScore = -1;
    private int lastCoins = -1;

    void Awake()
    {
        if (useGeneratedUI) GameUIBuilder.Build(this);
    }

    void Start()
    {
        SetActiveSafe(pausePanel, false);
        SetActiveSafe(gameOverPanel, false);
        SetActiveSafe(revivePanel, false);
        SetActiveSafe(settingsPanel, false);
        SetActiveSafe(leaderboardPanel, false);

        if (skipStartScreen || startPanel == null)
        {
            skipStartScreen = false;
            SetActiveSafe(startPanel, false);
            SetActiveSafe(pauseButton, true);
            Time.timeScale = 1f;
        }
        else
        {
            startPanel.SetActive(true);
            SetActiveSafe(pauseButton, false);
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        // HUD — only rebuild strings when values change (no per-frame garbage)
        if (scoreText != null && gm.Score != lastScore)
        {
            lastScore = gm.Score;
            scoreText.text = lastScore.ToString();
        }
        if (coinsText != null && gm.RunCoins != lastCoins)
        {
            lastCoins = gm.RunCoins;
            coinsText.text = lastCoins.ToString();
        }

        // revive countdown (unscaled — game is frozen)
        if (reviveShowing)
        {
            if (!gm.IsGameOver)   // player revived
            {
                reviveShowing = false;
                deathHandled = false;
                SetActiveSafe(revivePanel, false);
                SetActiveSafe(pauseButton, true);
                return;
            }
            reviveTimer -= Time.unscaledDeltaTime;
            if (reviveCountdownText != null)
                reviveCountdownText.text = Mathf.CeilToInt(Mathf.Max(0f, reviveTimer)).ToString();
            if (reviveTimer <= 0f) SkipRevive();
            return;
        }

        if (gm.IsGameOver && !deathHandled)
        {
            deathHandled = true;
            SetActiveSafe(pauseButton, false);

            if (gm.CanRevive && revivePanel != null)
            {
                reviveShowing = true;
                reviveTimer = reviveWindow;
                if (reviveCostText != null)
                    reviveCostText.text = gm.reviveCoinCost + " coins";
                revivePanel.SetActive(true);
            }
            else ShowGameOver();
        }
    }

    void ShowGameOver()
    {
        var gm = GameManager.Instance;
        SetActiveSafe(revivePanel, false);
        SetActiveSafe(gameOverPanel, true);
        if (finalScoreText != null) finalScoreText.text = "Score: " + gm.Score;
        if (highScoreText != null) highScoreText.text = "Best: " + gm.HighScore;
        if (runCoinsText != null) runCoinsText.text = "+" + gm.RunCoins;
        if (AdsManager.Instance != null)
        {
            AdsManager.Instance.ShowBanner();
            AdsManager.Instance.MaybeShowInterstitial();
        }
    }

    void SkipRevive()
    {
        reviveShowing = false;
        ShowGameOver();
    }

    // ── Button handlers (wire these to your UI buttons) ───────────
    public void OnPlayButton()
    {
        Click();
        SetActiveSafe(startPanel, false);
        SetActiveSafe(pauseButton, true);
        Time.timeScale = 1f;
    }

    public void OnPauseButton()
    {
        Click();
        SetActiveSafe(pausePanel, true);
        Time.timeScale = 0f;
    }

    public void OnResumeButton()
    {
        Click();
        SetActiveSafe(pausePanel, false);
        var gm = GameManager.Instance;
        if (gm == null || !gm.IsGameOver) Time.timeScale = 1f;
    }

    public void OnRestartButton()
    {
        Click();
        if (AdsManager.Instance != null) AdsManager.Instance.HideBanner();
        skipStartScreen = true;
        GameManager.Instance.Restart();
    }

    public void OnReviveCoinsButton() { Click(); GameManager.Instance.ReviveWithCoins(); }
    public void OnReviveAdButton()    { Click(); GameManager.Instance.ReviveWithAd(); }
    public void OnSkipReviveButton()  { Click(); SkipRevive(); }
    public void OnSettingsButton()    { Click(); SetActiveSafe(settingsPanel, true); }
    public void OnCloseSettingsButton() { Click(); SetActiveSafe(settingsPanel, false); }

    public void OnHomeButton()
    {
        Click();
        if (AdsManager.Instance != null) AdsManager.Instance.HideBanner();
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded(mainMenuScene))
            SceneManager.LoadScene(mainMenuScene);
        else
        {
            skipStartScreen = false;
            GameManager.Instance.Restart();
        }
    }

    void Click()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButton();
    }

    static void SetActiveSafe(GameObject go, bool on)
    {
        if (go != null && go.activeSelf != on) go.SetActive(on);
    }
}
