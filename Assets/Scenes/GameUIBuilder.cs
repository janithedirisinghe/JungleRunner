using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Builds the entire game UI from code — jungle-styled home screen, pause,
/// revive, game over, settings, and records screens. Rounded-corner sprites
/// and gradients are generated at runtime, so no art assets are needed.
/// Called by UIManager.Awake when useGeneratedUI is on.
/// </summary>
public static class GameUIBuilder
{
    // ── Jungle palette ────────────────────────────────────────────
    static readonly Color BgTop   = new Color(0.10f, 0.30f, 0.17f);
    static readonly Color BgBot   = new Color(0.03f, 0.12f, 0.07f);
    static readonly Color Card    = new Color(0.07f, 0.19f, 0.11f, 0.97f);
    static readonly Color Dim     = new Color(0f, 0f, 0f, 0.65f);
    static readonly Color Green   = new Color(0.30f, 0.72f, 0.34f);
    static readonly Color DarkBtn = new Color(0.16f, 0.36f, 0.23f);
    static readonly Color Gold    = new Color(1f, 0.84f, 0.29f);
    static readonly Color Sub     = new Color(0.75f, 0.88f, 0.76f);

    static Sprite roundedSprite, circleSprite;

    public static void Build(UIManager ui)
    {
        // hide old hand-made panels so the generated UI replaces them
        Deactivate(ui.startPanel);
        Deactivate(ui.pausePanel);
        Deactivate(ui.gameOverPanel);
        Deactivate(ui.revivePanel);
        Deactivate(ui.settingsPanel);
        if (ui.scoreText != null) Deactivate(ui.scoreText.gameObject);
        Deactivate(ui.pauseButton);

        EnsureEventSystem();
        var canvas = CreateCanvas();

        BuildHUD(canvas, ui);
        ui.startPanel       = BuildStartPanel(canvas, ui);
        ui.pausePanel       = BuildPausePanel(canvas, ui);
        ui.revivePanel      = BuildRevivePanel(canvas, ui);
        ui.gameOverPanel    = BuildGameOverPanel(canvas, ui);
        ui.settingsPanel    = BuildSettingsPanel(canvas, ui);
        ui.leaderboardPanel = BuildRecordsPanel(canvas, ui);
    }

    // ── Screens ───────────────────────────────────────────────────
    static void BuildHUD(Transform canvas, UIManager ui)
    {
        // score, top center
        var score = MakeText(canvas, "Score", "0", 72f, Color.white);
        Anchor(score.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(500f, 110f));
        ui.scoreText = score;

        // coin chip, top left
        var chip = MakePanel(canvas, "CoinChip", new Color(0f, 0f, 0f, 0.35f), Rounded());
        Anchor(chip, new Vector2(0f, 1f), new Vector2(170f, -85f), new Vector2(270f, 92f));
        var icon = MakePanel(chip, "Icon", Gold, Circle());
        Anchor(icon, new Vector2(0.5f, 0.5f), new Vector2(-85f, 0f), new Vector2(56f, 56f));
        var count = MakeText(chip, "Count", "0", 56f, Gold);
        Anchor(count.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(35f, 0f), new Vector2(160f, 90f));
        ui.coinsText = count;

        // pause button, top right
        var pause = MakeButton(canvas, "PauseBtn", "II", new Color(0f, 0f, 0f, 0.4f), 52f,
            () => ui.OnPauseButton());
        Anchor(pause.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-115f, -85f), new Vector2(130f, 110f));
        ui.pauseButton = pause;
    }

    static GameObject BuildStartPanel(Transform canvas, UIManager ui)
    {
        var root = MakePanel(canvas, "StartPanel", Color.white, GradientSprite());
        Fill(root);
        AddDecorLeaves(root);

        var title = MakeText(root, "Title", "<color=#FFD64A>JUNGLE</color>\nRUNNER", 135f, Color.white);
        title.lineSpacing = -30f;
        Anchor(title.rectTransform, new Vector2(0.5f, 0.78f), Vector2.zero, new Vector2(1000f, 420f));

        var tag = MakeText(root, "Tagline", "Run the wild trail", 44f, Sub, FontStyles.Italic);
        Anchor(tag.rectTransform, new Vector2(0.5f, 0.63f), Vector2.zero, new Vector2(900f, 80f));

        var play = MakeButton(root, "PlayBtn", "PLAY", Green, 68f, () => ui.OnPlayButton());
        Anchor(play.GetComponent<RectTransform>(), new Vector2(0.5f, 0.45f), Vector2.zero, new Vector2(560f, 170f));
        play.AddComponent<UIPulse>();

        var stats = MakeText(root, "Stats",
            "BEST <color=#FFD64A>" + PlayerPrefs.GetInt("HighScore", 0) +
            "</color>    COINS <color=#FFD64A>" + CurrencyManager.Coins + "</color>",
            46f, Sub);
        Anchor(stats.rectTransform, new Vector2(0.5f, 0.31f), Vector2.zero, new Vector2(1000f, 90f));

        var ranks = MakeButton(root, "RanksBtn", "RECORDS", DarkBtn, 40f, () =>
        {
            Click();
            if (ui.leaderboardPanel != null) ui.leaderboardPanel.SetActive(true);
        });
        Anchor(ranks.GetComponent<RectTransform>(), new Vector2(0.5f, 0.18f), new Vector2(-290f, 0f), new Vector2(330f, 115f));

        var sound = MakeButton(root, "SoundBtn", "SETTINGS", DarkBtn, 40f, () => ui.OnSettingsButton());
        Anchor(sound.GetComponent<RectTransform>(), new Vector2(0.5f, 0.18f), new Vector2(70f, 0f), new Vector2(330f, 115f));

        var quit = MakeButton(root, "QuitBtn", "QUIT", DarkBtn, 40f, () => { Click(); Application.Quit(); });
        Anchor(quit.GetComponent<RectTransform>(), new Vector2(0.5f, 0.18f), new Vector2(385f, 0f), new Vector2(240f, 115f));

        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    static GameObject BuildPausePanel(Transform canvas, UIManager ui)
    {
        var root = MakeDim(canvas, "PausePanel");
        var card = MakeCard(root, 760f, 940f);

        var t = MakeText(card, "Title", "PAUSED", 82f, Gold);
        Anchor(t.rectTransform, Half, new Vector2(0f, 340f), new Vector2(600f, 110f));

        PlaceBtn(card, "RESUME", Green, 54f, new Vector2(0f, 110f), new Vector2(560f, 150f), () => ui.OnResumeButton());
        PlaceBtn(card, "RESTART", DarkBtn, 50f, new Vector2(0f, -90f), new Vector2(560f, 150f), () => ui.OnRestartButton());
        PlaceBtn(card, "HOME", DarkBtn, 50f, new Vector2(0f, -290f), new Vector2(560f, 150f), () => ui.OnHomeButton());

        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    static GameObject BuildRevivePanel(Transform canvas, UIManager ui)
    {
        var root = MakeDim(canvas, "RevivePanel");
        var card = MakeCard(root, 800f, 1020f);

        var t = MakeText(card, "Title", "CONTINUE?", 84f, Gold);
        Anchor(t.rectTransform, Half, new Vector2(0f, 390f), new Vector2(700f, 110f));

        var count = MakeText(card, "Countdown", "5", 170f, Color.white);
        Anchor(count.rectTransform, Half, new Vector2(0f, 190f), new Vector2(400f, 220f));
        ui.reviveCountdownText = count;

        PlaceBtn(card, "USE COINS", Green, 52f, new Vector2(0f, -40f), new Vector2(560f, 150f), () => ui.OnReviveCoinsButton());

        var cost = MakeText(card, "Cost", "100 coins", 40f, Gold);
        Anchor(cost.rectTransform, Half, new Vector2(0f, -150f), new Vector2(500f, 60f));
        ui.reviveCostText = cost;

        PlaceBtn(card, "WATCH AD", DarkBtn, 50f, new Vector2(0f, -260f), new Vector2(560f, 145f), () => ui.OnReviveAdButton());

        var skip = MakeButton(card, "Skip", "No thanks", new Color(0f, 0f, 0f, 0f), 42f, () => ui.OnSkipReviveButton());
        Anchor(skip.GetComponent<RectTransform>(), Half, new Vector2(0f, -410f), new Vector2(400f, 90f));

        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    static GameObject BuildGameOverPanel(Transform canvas, UIManager ui)
    {
        var root = MakeDim(canvas, "GameOverPanel");
        var card = MakeCard(root, 820f, 1120f);

        var t = MakeText(card, "Title", "GAME OVER", 90f, Gold);
        Anchor(t.rectTransform, Half, new Vector2(0f, 440f), new Vector2(760f, 120f));

        var score = MakeText(card, "Final", "Score: 0", 66f, Color.white);
        Anchor(score.rectTransform, Half, new Vector2(0f, 290f), new Vector2(700f, 90f));
        ui.finalScoreText = score;

        var best = MakeText(card, "Best", "Best: 0", 50f, Sub);
        Anchor(best.rectTransform, Half, new Vector2(0f, 195f), new Vector2(700f, 70f));
        ui.highScoreText = best;

        var coins = MakeText(card, "Coins", "+0", 54f, Gold);
        Anchor(coins.rectTransform, Half, new Vector2(0f, 105f), new Vector2(700f, 75f));
        ui.runCoinsText = coins;

        PlaceBtn(card, "RESTART", Green, 58f, new Vector2(0f, -90f), new Vector2(560f, 165f), () => ui.OnRestartButton());
        PlaceBtn(card, "HOME", DarkBtn, 50f, new Vector2(0f, -290f), new Vector2(560f, 145f), () => ui.OnHomeButton());

        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    static GameObject BuildSettingsPanel(Transform canvas, UIManager ui)
    {
        var root = MakeDim(canvas, "SettingsPanel");
        var card = MakeCard(root, 820f, 1000f);

        var t = MakeText(card, "Title", "SETTINGS", 80f, Gold);
        Anchor(t.rectTransform, Half, new Vector2(0f, 380f), new Vector2(700f, 110f));

        var settings = card.gameObject.AddComponent<SettingsPanel>();
        settings.musicToggle   = MakeToggle(card, "Music",     new Vector2(0f, 210f));
        settings.sfxToggle     = MakeToggle(card, "Sound FX",  new Vector2(0f, 70f));
        settings.hapticsToggle = MakeToggle(card, "Vibration", new Vector2(0f, -70f));

        PlaceBtn(card, "CLOSE", DarkBtn, 48f, new Vector2(0f, -320f), new Vector2(460f, 135f), () => ui.OnCloseSettingsButton());

        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    static GameObject BuildRecordsPanel(Transform canvas, UIManager ui)
    {
        var root = MakeDim(canvas, "RecordsPanel");
        var card = MakeCard(root, 880f, 1340f);
        var panel = card.gameObject.AddComponent<RecordsPanelUI>();

        var t = MakeText(card, "Title", "YOUR RECORDS", 72f, Gold);
        Anchor(t.rectTransform, Half, new Vector2(0f, 560f), new Vector2(800f, 100f));

        var bl = MakeText(card, "BestLabel", "BEST SCORE", 42f, Sub);
        Anchor(bl.rectTransform, Half, new Vector2(0f, 460f), new Vector2(700f, 60f));
        var best = MakeText(card, "Best", "0", 120f, Color.white);
        Anchor(best.rectTransform, Half, new Vector2(0f, 360f), new Vector2(700f, 150f));
        panel.bestText = best;

        var cl = MakeText(card, "CoinLabel", "TOTAL COINS", 42f, Sub);
        Anchor(cl.rectTransform, Half, new Vector2(0f, 240f), new Vector2(700f, 60f));
        var coins = MakeText(card, "Coins", "0", 90f, Gold);
        Anchor(coins.rectTransform, Half, new Vector2(0f, 155f), new Vector2(700f, 110f));
        panel.coinsText = coins;

        var al = MakeText(card, "AchLabel", "ACHIEVEMENTS", 42f, Sub);
        Anchor(al.rectTransform, Half, new Vector2(0f, 45f), new Vector2(700f, 60f));
        var ach = MakeText(card, "AchList", "", 38f, Color.white, FontStyles.Normal, TextAlignmentOptions.TopLeft);
        Anchor(ach.rectTransform, Half, new Vector2(0f, -270f), new Vector2(740f, 540f));
        panel.achText = ach;

        PlaceBtn(card, "CLOSE", DarkBtn, 48f, new Vector2(0f, -590f), new Vector2(460f, 130f),
            () => { Click(); root.gameObject.SetActive(false); });

        root.gameObject.SetActive(false);
        return root.gameObject;
    }

    // ── Factory helpers ───────────────────────────────────────────
    static readonly Vector2 Half = new Vector2(0.5f, 0.5f);

    static void EnsureEventSystem()
    {
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
    }

    static Transform CreateCanvas()
    {
        var go = new GameObject("GeneratedUI");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return go.transform;
    }

    static RectTransform MakePanel(Transform parent, string name, Color color, Sprite sprite)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = (sprite != null && sprite.border.sqrMagnitude > 0f) ? Image.Type.Sliced : Image.Type.Simple;
        img.color = color;
        return img.rectTransform;
    }

    static RectTransform MakeDim(Transform parent, string name)
    {
        var rt = MakePanel(parent, name, Dim, null);
        Fill(rt);
        return rt;
    }

    static RectTransform MakeCard(RectTransform dim, float w, float h)
    {
        var card = MakePanel(dim, "Card", Card, Rounded());
        Anchor(card, Half, Vector2.zero, new Vector2(w, h));
        return card;
    }

    static TextMeshProUGUI MakeText(Transform parent, string name, string content, float size,
        Color color, FontStyles style = FontStyles.Bold,
        TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.fontStyle = style;
        t.alignment = align;
        t.raycastTarget = false;
        return t;
    }

    static GameObject MakeButton(Transform parent, string name, string label, Color bg,
        float fontSize, UnityAction onClick)
    {
        var rt = MakePanel(parent, name, bg, Rounded());
        var img = rt.GetComponent<Image>();
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.pressedColor = new Color(0.72f, 0.72f, 0.72f);
        colors.highlightedColor = new Color(0.92f, 0.92f, 0.92f);
        btn.colors = colors;
        btn.onClick.AddListener(onClick);

        var t = MakeText(rt, "Label", label, fontSize, Color.white);
        Fill(t.rectTransform);
        return rt.gameObject;
    }

    static void PlaceBtn(Transform parent, string label, Color bg, float fontSize,
        Vector2 pos, Vector2 size, UnityAction onClick)
    {
        var go = MakeButton(parent, label + "Btn", label, bg, fontSize, onClick);
        Anchor(go.GetComponent<RectTransform>(), Half, pos, size);
    }

    static Toggle MakeToggle(Transform parent, string label, Vector2 pos)
    {
        var row = new GameObject(label + "Row").AddComponent<RectTransform>();
        row.SetParent(parent, false);
        Anchor(row, Half, pos, new Vector2(680f, 110f));

        var t = MakeText(row, "Label", label, 50f, Color.white, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
        Anchor(t.rectTransform, Half, new Vector2(-110f, 0f), new Vector2(440f, 100f));

        var box = MakePanel(row, "Box", new Color(0f, 0f, 0f, 0.45f), Rounded());
        Anchor(box, Half, new Vector2(260f, 0f), new Vector2(96f, 96f));
        var check = MakePanel(box, "Check", Green, Rounded());
        Anchor(check, Half, Vector2.zero, new Vector2(58f, 58f));

        var toggle = box.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = box.GetComponent<Image>();
        toggle.graphic = check.GetComponent<Image>();
        return toggle;
    }

    static void AddDecorLeaves(RectTransform root)
    {
        float[,] leaves = {
            {-430f,  800f,  55f, 300f, 140f}, { 450f,  740f, -35f, 340f, 150f},
            {-480f, -680f,  25f, 360f, 160f}, { 430f, -620f, -45f, 320f, 150f},
            {-350f,  200f,  70f, 220f, 100f}, { 470f,  100f, -60f, 240f, 110f},
            {-460f, -220f, -20f, 260f, 120f}, { 380f, -250f,  40f, 230f, 100f},
        };
        for (int i = 0; i < leaves.GetLength(0); i++)
        {
            var leaf = MakePanel(root, "Leaf" + i,
                new Color(0.25f, 0.55f, 0.28f, 0.16f + 0.02f * (i % 4)), Circle());
            Anchor(leaf, Half, new Vector2(leaves[i, 0], leaves[i, 1]),
                new Vector2(leaves[i, 3], leaves[i, 4]));
            leaf.localEulerAngles = new Vector3(0f, 0f, leaves[i, 2]);
            leaf.GetComponent<Image>().raycastTarget = false;
        }
    }

    static void Click()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButton();
    }

    static void Deactivate(GameObject go) { if (go != null) go.SetActive(false); }

    static void Fill(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void Anchor(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    // ── Generated sprites ─────────────────────────────────────────
    static Sprite Rounded()
    {
        if (roundedSprite != null) return roundedSprite;
        int S = 64; float r = 22f;
        var tex = new Texture2D(S, S, TextureFormat.ARGB32, false);
        for (int y = 0; y < S; y++)
            for (int x = 0; x < S; x++)
            {
                float dx = Mathf.Max(Mathf.Max(r - x, x - (S - 1 - r)), 0f);
                float dy = Mathf.Max(Mathf.Max(r - y, y - (S - 1 - r)), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(r - d + 0.5f)));
            }
        tex.Apply();
        roundedSprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f),
            100f, 0, SpriteMeshType.FullRect, new Vector4(26f, 26f, 26f, 26f));
        return roundedSprite;
    }

    static Sprite Circle()
    {
        if (circleSprite != null) return circleSprite;
        int S = 64; float R = 30f;
        var tex = new Texture2D(S, S, TextureFormat.ARGB32, false);
        for (int y = 0; y < S; y++)
            for (int x = 0; x < S; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(S / 2f - 0.5f, S / 2f - 0.5f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(R - d + 0.5f)));
            }
        tex.Apply();
        circleSprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f);
        return circleSprite;
    }

    static Sprite GradientSprite()
    {
        var tex = new Texture2D(1, 256, TextureFormat.ARGB32, false);
        for (int y = 0; y < 256; y++)
            tex.SetPixel(0, y, Color.Lerp(BgBot, BgTop, y / 255f));
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Clamp;
        return Sprite.Create(tex, new Rect(0, 0, 1, 256), new Vector2(0.5f, 0.5f));
    }
}

/// <summary>Gentle scale pulse for the Play button (uses unscaled time).</summary>
public class UIPulse : MonoBehaviour
{
    public float amount = 0.05f;
    public float speed = 2.5f;
    private Vector3 baseScale;

    void OnEnable() { baseScale = transform.localScale; }
    void Update()
    {
        transform.localScale = baseScale * (1f + amount * Mathf.Sin(Time.unscaledTime * speed));
    }
}

/// <summary>Fills the records screen each time it opens.</summary>
public class RecordsPanelUI : MonoBehaviour
{
    public TMPro.TextMeshProUGUI bestText;
    public TMPro.TextMeshProUGUI coinsText;
    public TMPro.TextMeshProUGUI achText;

    void OnEnable()
    {
        if (bestText != null) bestText.text = PlayerPrefs.GetInt("HighScore", 0).ToString();
        if (coinsText != null) coinsText.text = CurrencyManager.Coins.ToString();
        if (achText != null)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var line in AchievementManager.ProgressLines())
                sb.AppendLine(line);
            achText.text = sb.ToString();
        }
    }
}
