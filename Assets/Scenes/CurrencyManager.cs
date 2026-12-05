using System;
using UnityEngine;

/// <summary>
/// Persistent coin wallet (survives between runs and sessions).
/// Coins collected in a run are banked here; spend on revives, characters.
/// </summary>
public static class CurrencyManager
{
    public static event Action OnChanged;

    public static int Coins => PlayerPrefs.GetInt("TotalCoins", 0);

    public static void AddCoins(int amount)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt("TotalCoins", Coins + amount);
        OnChanged?.Invoke();
    }

    public static bool SpendCoins(int amount)
    {
        if (amount < 0 || Coins < amount) return false;
        PlayerPrefs.SetInt("TotalCoins", Coins - amount);
        PlayerPrefs.Save();
        OnChanged?.Invoke();
        return true;
    }
}
