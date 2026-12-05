using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Character roster: names + coin prices, unlocks saved in PlayerPrefs.
/// Character 0 is always free. Place in the menu scene (and gameplay scene
/// if you want — it's per-scene).
/// </summary>
public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance { get; private set; }

    [Serializable]
    public class CharacterDef
    {
        public string name = "Runner";
        public int price = 0;
    }

    public CharacterDef[] characters = { new CharacterDef { name = "Runner", price = 0 } };

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    public static int Selected
    {
        get => PlayerPrefs.GetInt("SelectedChar", 0);
        set { PlayerPrefs.SetInt("SelectedChar", value); PlayerPrefs.Save(); }
    }

    public bool IsUnlocked(int i) =>
        i == 0 || PlayerPrefs.GetInt("CharUnlocked_" + i, 0) == 1;

    public bool TryBuy(int i)
    {
        if (i < 0 || i >= characters.Length || IsUnlocked(i)) return false;
        if (!CurrencyManager.SpendCoins(characters[i].price)) return false;
        PlayerPrefs.SetInt("CharUnlocked_" + i, 1);
        PlayerPrefs.Save();
        return true;
    }

    public void Select(int i)
    {
        if (i >= 0 && i < characters.Length && IsUnlocked(i)) Selected = i;
    }
}

/// <summary>
/// Put on the Player in the gameplay scene. Assign one model per character
/// (children of the player). Activates the selected one and rewires the
/// PlayerController's animator/model references.
/// </summary>
public class CharacterApplier : MonoBehaviour
{
    public GameObject[] models;

    void Start()
    {
        if (models == null || models.Length == 0) return;
        int s = Mathf.Clamp(CharacterManager.Selected, 0, models.Length - 1);

        for (int i = 0; i < models.Length; i++)
            if (models[i] != null) models[i].SetActive(i == s);

        var pc = GetComponent<PlayerController>();
        if (pc != null && models[s] != null)
        {
            pc.characterModel = models[s].transform;
            var anim = models[s].GetComponentInChildren<Animator>();
            if (anim != null) pc.animator = anim;
        }
    }
}
