using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// First-run tutorial: pauses the game and teaches swipe controls one at a
/// time, advancing when the player actually performs each action.
/// Builds its own overlay — zero scene setup. Auto-created by GameManager.
/// Shows once (PlayerPrefs "TutorialDone"); set forceShow to test again.
/// </summary>
public class TutorialManager : MonoBehaviour
{
    public bool forceShow = false;

    private CanvasGroup group;
    private TextMeshProUGUI label;
    private int step = -1;

    void Start()
    {
        if (!forceShow && PlayerPrefs.GetInt("TutorialDone", 0) == 1)
        {
            Destroy(gameObject);
            return;
        }
        StartCoroutine(Run());
    }

    void OnEnable()
    {
        PlayerController.LaneChanged += OnLane;
        PlayerController.Jumped += OnJump;
        PlayerController.Slid += OnSlide;
    }

    void OnDisable()
    {
        PlayerController.LaneChanged -= OnLane;
        PlayerController.Jumped -= OnJump;
        PlayerController.Slid -= OnSlide;
    }

    void OnLane()  { if (step == 0) step = 1; }
    void OnJump()  { if (step == 1) step = 2; }
    void OnSlide() { if (step == 2) step = 3; }

    IEnumerator Run()
    {
        // wait until the player presses Play (start panel unfreezes the game)
        yield return new WaitUntil(() => Time.timeScale > 0.5f);
        yield return null;

        BuildOverlay();
        Time.timeScale = 0f;

        step = 0;
        SetText("SWIPE LEFT / RIGHT\nto change lanes");
        yield return new WaitUntil(() => step >= 1);

        SetText("SWIPE UP\nto jump");
        yield return new WaitUntil(() => step >= 2);

        SetText("SWIPE DOWN\nto slide");
        yield return new WaitUntil(() => step >= 3);

        SetText("Collect coins, dodge obstacles.\nGO!");
        if (AudioManager.Instance != null) AudioManager.Instance.PlayAchievement();
        yield return new WaitForSecondsRealtime(1.2f);

        Time.timeScale = 1f;
        PlayerPrefs.SetInt("TutorialDone", 1);
        PlayerPrefs.Save();
        Destroy(gameObject);
    }

    void SetText(string msg)
    {
        if (label != null) label.text = msg;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButton();
    }

    void BuildOverlay()
    {
        var cgo = new GameObject("TutorialCanvas");
        cgo.transform.SetParent(transform);
        var canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        cgo.AddComponent<CanvasScaler>();
        group = cgo.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;   // swipes pass through to the game

        // dim background strip
        var bg = new GameObject("Dim");
        bg.transform.SetParent(cgo.transform, false);
        var img = bg.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.45f);
        img.raycastTarget = false;
        var bgRt = img.rectTransform;
        bgRt.anchorMin = new Vector2(0f, 0.3f);
        bgRt.anchorMax = new Vector2(1f, 0.6f);
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;

        // instruction text
        var tgo = new GameObject("Text");
        tgo.transform.SetParent(cgo.transform, false);
        label = tgo.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 52f;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.raycastTarget = false;
        var rt = label.rectTransform;
        rt.anchorMin = new Vector2(0f, 0.3f);
        rt.anchorMax = new Vector2(1f, 0.6f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
