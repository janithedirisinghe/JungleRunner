using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Character select panel: prev/next navigation, buy with coins, select.
/// Wire the texts/buttons you build; everything is optional/null-safe.
/// </summary>
public class CharacterSelectUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI coinsText;
    public Button actionButton;               // buy OR select
    public TextMeshProUGUI actionButtonText;

    private int index;

    void OnEnable()
    {
        index = CharacterManager.Selected;
        Refresh();
    }

    public void OnPrev()
    {
        var cm = CharacterManager.Instance;
        if (cm == null) return;
        index = (index - 1 + cm.characters.Length) % cm.characters.Length;
        Click(); Refresh();
    }

    public void OnNext()
    {
        var cm = CharacterManager.Instance;
        if (cm == null) return;
        index = (index + 1) % cm.characters.Length;
        Click(); Refresh();
    }

    public void OnAction()
    {
        var cm = CharacterManager.Instance;
        if (cm == null) return;
        Click();

        if (cm.IsUnlocked(index)) cm.Select(index);
        else if (cm.TryBuy(index))
        {
            cm.Select(index);
            if (AudioManager.Instance != null) AudioManager.Instance.PlayAchievement();
        }
        else if (FloatingTextManager.Instance != null)
        {
            FloatingTextManager.Instance.ShowCenter("Not enough coins!", new Color(1f, 0.4f, 0.3f), 1.2f);
        }
        Refresh();
    }

    void Refresh()
    {
        var cm = CharacterManager.Instance;
        if (cm == null || cm.characters.Length == 0) return;
        index = Mathf.Clamp(index, 0, cm.characters.Length - 1);
        var def = cm.characters[index];

        if (nameText != null) nameText.text = def.name;
        if (coinsText != null) coinsText.text = CurrencyManager.Coins.ToString();

        bool unlocked = cm.IsUnlocked(index);
        bool selected = CharacterManager.Selected == index;

        if (priceText != null)
            priceText.text = unlocked ? "" : def.price + " coins";
        if (actionButtonText != null)
            actionButtonText.text = selected ? "SELECTED" : unlocked ? "SELECT" : "BUY";
        if (actionButton != null)
            actionButton.interactable = !selected;
    }

    void Click()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButton();
    }
}
