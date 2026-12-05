using System.Collections;
using UnityEngine;

/// <summary>
/// Splash scene controller: optional logo fade-in, then loads the main menu.
/// Put on any GameObject in your Splash scene. Assign a CanvasGroup with your
/// logo for the fade (optional — works without it).
/// </summary>
public class SplashScreen : MonoBehaviour
{
    public string nextScene = "MainMenu";
    public float displayTime = 2f;
    public CanvasGroup logoGroup;   // optional

    IEnumerator Start()
    {
        if (logoGroup != null)
        {
            logoGroup.alpha = 0f;
            while (logoGroup.alpha < 1f)
            {
                logoGroup.alpha += Time.unscaledDeltaTime * 2f;
                yield return null;
            }
        }
        yield return new WaitForSecondsRealtime(displayTime);
        SceneLoader.Load(nextScene);
    }
}
