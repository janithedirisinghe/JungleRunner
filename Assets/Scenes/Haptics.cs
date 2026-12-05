using UnityEngine;

/// <summary>
/// Simple vibration helper. Light/Medium/Heavy taps on Android, no-ops in
/// the editor. Toggleable via the Settings screen (persisted).
/// </summary>
public static class Haptics
{
    public static bool Enabled
    {
        get => PlayerPrefs.GetInt("HapticsOn", 1) == 1;
        set => PlayerPrefs.SetInt("HapticsOn", value ? 1 : 0);
    }

    public static void Light()  => Vibrate(20);
    public static void Medium() => Vibrate(40);
    public static void Heavy()  => Vibrate(80);

#if UNITY_ANDROID && !UNITY_EDITOR
    private static AndroidJavaObject vibrator;

    static AndroidJavaObject GetVibrator()
    {
        if (vibrator == null)
        {
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                    vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            }
            catch { }
        }
        return vibrator;
    }

    static void Vibrate(long ms)
    {
        if (!Enabled) return;
        try
        {
            var v = GetVibrator();
            if (v == null) return;
            using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
            {
                if (version.GetStatic<int>("SDK_INT") >= 26)
                {
                    using (var effectClass = new AndroidJavaClass("android.os.VibrationEffect"))
                    {
                        var effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", ms, -1);
                        v.Call("vibrate", effect);
                    }
                }
                else v.Call("vibrate", ms);
            }
        }
        catch { }
    }
#else
    static void Vibrate(long ms) { /* editor / unsupported platform */ }
#endif
}
