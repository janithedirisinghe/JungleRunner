using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Settings panel: music / SFX / vibration toggles + optional music slider.
/// Put on your settings panel object and wire the toggles in the Inspector.
/// Works in both the main menu and gameplay scenes.
/// </summary>
public class SettingsPanel : MonoBehaviour
{
    public Toggle musicToggle;
    public Toggle sfxToggle;
    public Toggle hapticsToggle;
    public Slider musicVolumeSlider;   // optional

    void OnEnable()
    {
        var audio = AudioManager.Instance;

        if (musicToggle != null)
        {
            musicToggle.SetIsOnWithoutNotify(audio == null || audio.MusicOn);
            musicToggle.onValueChanged.RemoveAllListeners();
            musicToggle.onValueChanged.AddListener(v => { if (AudioManager.Instance != null) AudioManager.Instance.MusicOn = v; });
        }

        if (sfxToggle != null)
        {
            sfxToggle.SetIsOnWithoutNotify(audio == null || audio.SfxOn);
            sfxToggle.onValueChanged.RemoveAllListeners();
            sfxToggle.onValueChanged.AddListener(v => { if (AudioManager.Instance != null) AudioManager.Instance.SfxOn = v; });
        }

        if (hapticsToggle != null)
        {
            hapticsToggle.SetIsOnWithoutNotify(Haptics.Enabled);
            hapticsToggle.onValueChanged.RemoveAllListeners();
            hapticsToggle.onValueChanged.AddListener(v => Haptics.Enabled = v);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.SetValueWithoutNotify(audio != null ? audio.musicVolume : 0.3f);
            musicVolumeSlider.onValueChanged.RemoveAllListeners();
            musicVolumeSlider.onValueChanged.AddListener(v => { if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(v); });
        }
    }
}
