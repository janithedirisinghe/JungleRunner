using UnityEngine;

/// <summary>
/// Local achievements with on-screen toasts. Progress persists in PlayerPrefs.
/// Hook real Google Play Games achievements later via the GPGS notes in
/// LeaderboardManager.
/// </summary>
public static class AchievementManager
{
    class Def
    {
        public string id; public string title; public float target; public string stat;
        public Def(string id, string title, float target, string stat)
        { this.id = id; this.title = title; this.target = target; this.stat = stat; }
    }

    static readonly Def[] defs =
    {
        new Def("dist500",   "First Steps — run 500m",        500f,   "StatDistance"),
        new Def("dist2000",  "Jungle Explorer — run 2,000m",  2000f,  "StatDistance"),
        new Def("dist10000", "Marathon Runner — run 10,000m", 10000f, "StatDistance"),
        new Def("coin100",   "Pocket Money — 100 coins",      100f,   "StatCoins"),
        new Def("coin1000",  "Treasure Hunter — 1,000 coins", 1000f,  "StatCoins"),
        new Def("coin5000",  "Jungle King — 5,000 coins",     5000f,  "StatCoins"),
        new Def("runs10",    "Regular — 10 runs",             10f,    "StatRuns"),
        new Def("runs50",    "Addicted — 50 runs",            50f,    "StatRuns"),
    };

    public static void NotifyCoins(int amount)
    {
        PlayerPrefs.SetFloat("StatCoins", PlayerPrefs.GetFloat("StatCoins", 0f) + amount);
    }

    public static void OnRunEnd(float distance, int coins)
    {
        PlayerPrefs.SetFloat("StatDistance", PlayerPrefs.GetFloat("StatDistance", 0f) + distance);
        PlayerPrefs.SetFloat("StatRuns", PlayerPrefs.GetFloat("StatRuns", 0f) + 1f);
        CheckAll();
        PlayerPrefs.Save();
    }

    static void CheckAll()
    {
        foreach (var d in defs)
        {
            if (PlayerPrefs.GetInt("Ach_" + d.id, 0) == 1) continue;
            if (PlayerPrefs.GetFloat(d.stat, 0f) < d.target) continue;

            PlayerPrefs.SetInt("Ach_" + d.id, 1);
            if (FloatingTextManager.Instance != null)
                FloatingTextManager.Instance.ShowCenter(
                    "Achievement: " + d.title, new Color(1f, 0.8f, 0.2f), 2.2f);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayAchievement();
        }
    }

    /// <summary>Rich-text progress lines for the records screen.</summary>
    public static System.Collections.Generic.List<string> ProgressLines()
    {
        var list = new System.Collections.Generic.List<string>();
        foreach (var d in defs)
        {
            bool done = PlayerPrefs.GetInt("Ach_" + d.id, 0) == 1;
            float cur = Mathf.Min(PlayerPrefs.GetFloat(d.stat, 0f), d.target);
            if (done)
                list.Add("<color=#7CE38B>" + d.title + " - DONE</color>");
            else
                list.Add("<color=#9FB8A0>" + d.title + "  (" +
                    Mathf.FloorToInt(cur) + "/" + Mathf.FloorToInt(d.target) + ")</color>");
        }
        return list;
    }

    public static int UnlockedCount()
    {
        int n = 0;
        foreach (var d in defs)
            if (PlayerPrefs.GetInt("Ach_" + d.id, 0) == 1) n++;
        return n;
    }

    public static int TotalCount() => defs.Length;
}
