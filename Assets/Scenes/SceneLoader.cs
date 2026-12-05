using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Scene loading with a black fade transition. Call SceneLoader.Load("Name").
/// Builds its own fade overlay — no setup needed.
/// </summary>
public static class SceneLoader
{
    public static void Load(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("[SceneLoader] Scene '" + sceneName +
                "' is not in Build Settings — add it via File > Build Settings");
            return;
        }
        var go = new GameObject("SceneFader");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<SceneFader>().Begin(sceneName);
    }
}

public class SceneFader : MonoBehaviour
{
    private CanvasGroup group;

    public void Begin(string sceneName)
    {
        var cgo = new GameObject("FadeCanvas");
        cgo.transform.SetParent(transform);
        var canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        group = cgo.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = true;

        var img = new GameObject("Black").AddComponent<Image>();
        img.transform.SetParent(cgo.transform, false);
        img.color = Color.black;
        var rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        StartCoroutine(Run(sceneName));
    }

    IEnumerator Run(string sceneName)
    {
        // fade to black
        while (group.alpha < 1f)
        {
            group.alpha += Time.unscaledDeltaTime * 3f;
            yield return null;
        }

        Time.timeScale = 1f;
        var op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        // fade back in
        while (group.alpha > 0f)
        {
            group.alpha -= Time.unscaledDeltaTime * 3f;
            yield return null;
        }
        Destroy(gameObject);
    }
}
