using UnityEngine;

/// <summary>
/// Leaderboard wrapper. Local high score always works; Google Play Games
/// kicks in when you install the GPGS plugin.
///
/// TO GO LIVE WITH GOOGLE PLAY GAMES:
/// 1. Install play-games-plugin-for-unity (github.com/playgameservices/play-games-plugin-for-unity)
/// 2. Create a leaderboard in Play Console > Play Games Services
/// 3. Add GPGS to Scripting Define Symbols
/// 4. Put your leaderboard ID below
/// </summary>
public static class LeaderboardManager
{
    public const string LeaderboardId = "REPLACE_WITH_YOUR_GPGS_LEADERBOARD_ID";

    public static void SubmitScore(int score)
    {
#if GPGS
        Social.ReportScore(score, LeaderboardId, success => { });
#else
        // local best already stored in PlayerPrefs ("HighScore") by GameManager
#endif
    }

    public static void ShowLeaderboard()
    {
#if GPGS
        Social.ShowLeaderboardUI();
#else
        Debug.Log("[Leaderboard] Install Google Play Games plugin for global leaderboards");
#endif
    }
}
