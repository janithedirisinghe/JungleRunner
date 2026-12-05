using UnityEngine;

/// <summary>
/// Asks for a Play Store review after enough runs. UIManager/MainMenu can
/// check ShouldPrompt and show a panel; OpenStore() jumps to the listing.
/// </summary>
public static class RateUsManager
{
    const int PromptAfterRuns = 7;

    public static void NotifyRunEnded()
    {
        int runs = PlayerPrefs.GetInt("RateRuns", 0) + 1;
        PlayerPrefs.SetInt("RateRuns", runs);
    }

    public static bool ShouldPrompt =>
        PlayerPrefs.GetInt("Rated", 0) == 0 &&
        PlayerPrefs.GetInt("RateDismissed", 0) == 0 &&
        PlayerPrefs.GetInt("RateRuns", 0) >= PromptAfterRuns;

    public static void MarkRated()
    {
        PlayerPrefs.SetInt("Rated", 1);
        PlayerPrefs.Save();
    }

    public static void Dismiss()
    {
        PlayerPrefs.SetInt("RateDismissed", 1);
        PlayerPrefs.Save();
    }

    public static void OpenStore()
    {
        MarkRated();
#if UNITY_ANDROID && !UNITY_EDITOR
        Application.OpenURL("market://details?id=" + Application.identifier);
#else
        Application.OpenURL("https://play.google.com/store/apps/details?id=" + Application.identifier);
#endif
    }
}
