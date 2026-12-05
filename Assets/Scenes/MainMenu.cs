using TMPro;
using UnityEngine;

/// <summary>
/// Main menu controller: play, coins, best score, daily reward, rate prompt.
/// All UI references optional — assign what you build.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("Scene")]
    public string gameplayScene = "SampleScene";

    [Header("UI (optional)")]
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI dailyRewardText;
    public GameObject settingsPanel;
    public GameObject charactersPanel;
    public GameObject ratePanel;

    [Header("Links")]
    public string privacyPolicyUrl = "https://YOUR-USERNAME.github.io/junglerunner-privacy/";

    void Start()
    {
        Time.timeScale = 1f;
        RefreshTexts();
        CurrencyManager.OnChanged += RefreshTexts;

        // daily reward
        if (DailyRewardManager.TryClaim(out int amount, out int streak))
        {
            if (dailyRewardText != null)
                dailyRewardText.text = "Daily reward: +" + amount + " coins (day " + streak + ")";
            if (FloatingTextManager.Instance != null)
                FloatingTextManager.Instance.ShowCenter(
                    "Daily reward: +" + amount + " coins!", new Color(1f, 0.85f, 0.2f), 2f);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayAchievement();
        }
        else if (dailyRewardText != null)
        {
            dailyRewardText.text = "";
        }

        // rate prompt
        if (RateUsManager.ShouldPrompt && ratePanel != null)
            ratePanel.SetActive(true);
    }

    void OnDestroy()
    {
        CurrencyManager.OnChanged -= RefreshTexts;
    }

    void RefreshTexts()
    {
        if (coinsText != null) coinsText.text = CurrencyManager.Coins.ToString();
        if (bestScoreText != null)
            bestScoreText.text = "Best: " + PlayerPrefs.GetInt("HighScore", 0);
    }

    // ── Buttons ───────────────────────────────────────────────────
    public void OnPlayButton()
    {
        Click();
        SceneLoader.Load(gameplayScene);
    }

    public void OnSettingsButton()      { Click(); if (settingsPanel != null) settingsPanel.SetActive(true); }
    public void OnCloseSettingsButton() { Click(); if (settingsPanel != null) settingsPanel.SetActive(false); }
    public void OnCharactersButton()      { Click(); if (charactersPanel != null) charactersPanel.SetActive(true); }
    public void OnCloseCharactersButton() { Click(); if (charactersPanel != null) charactersPanel.SetActive(false); }
    public void OnLeaderboardButton()   { Click(); LeaderboardManager.ShowLeaderboard(); }
    public void OnPrivacyButton()       { Click(); Application.OpenURL(privacyPolicyUrl); }
    public void OnRateYesButton()       { Click(); RateUsManager.OpenStore(); if (ratePanel != null) ratePanel.SetActive(false); }
    public void OnRateNoButton()        { Click(); RateUsManager.Dismiss(); if (ratePanel != null) ratePanel.SetActive(false); }
    public void OnQuitButton()          { Click(); Application.Quit(); }

    void Click()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButton();
    }
}
