using System;
using UnityEngine;

/// <summary>
/// Daily login reward with streak (day 1 → 25 coins up to day 7+ → 300).
/// Call TryClaim once when the main menu opens; it handles everything.
/// </summary>
public static class DailyRewardManager
{
    static readonly int[] rewards = { 25, 50, 75, 100, 150, 200, 300 };

    public static bool TryClaim(out int amount, out int streak)
    {
        amount = 0;
        streak = PlayerPrefs.GetInt("DailyStreak", 0);

        string last = PlayerPrefs.GetString("DailyLast", "");
        string today = DateTime.UtcNow.Date.ToString("yyyy-MM-dd");
        if (last == today) return false;   // already claimed today

        string yesterday = DateTime.UtcNow.Date.AddDays(-1).ToString("yyyy-MM-dd");
        streak = (last == yesterday) ? streak + 1 : 1;
        amount = rewards[Mathf.Min(streak - 1, rewards.Length - 1)];

        PlayerPrefs.SetString("DailyLast", today);
        PlayerPrefs.SetInt("DailyStreak", streak);
        CurrencyManager.AddCoins(amount);
        PlayerPrefs.Save();
        return true;
    }
}
