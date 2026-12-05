using System;
using UnityEngine;

/// <summary>
/// Central audio system. Synthesizes placeholder SFX + a jungle music loop
/// (drums, marimba melody, bass) in code so the game is fully audible with
/// ZERO audio assets. Drop real clips into the public slots to override.
/// Auto-created at startup by GameBootstrap.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Optional real clips (override synthesized placeholders)")]
    public AudioClip musicClip;
    public AudioClip coinClip;
    public AudioClip jumpClip;
    public AudioClip slideClip;
    public AudioClip swooshClip;
    public AudioClip deathClip;
    public AudioClip powerUpClip;
    public AudioClip buttonClip;
    public AudioClip achievementClip;
    public AudioClip birdClip;
    public AudioClip cricketClip;

    [Range(0f, 1f)] public float musicVolume = 0.35f;
    [Range(0f, 1f)] public float sfxVolume = 0.9f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioClip _coin, _jump, _slide, _swoosh, _death, _power, _button, _achieve, _music, _bird, _cricket;

    public bool MusicOn
    {
        get => PlayerPrefs.GetInt("MusicOn", 1) == 1;
        set { PlayerPrefs.SetInt("MusicOn", value ? 1 : 0); ApplyMusic(); }
    }
    public bool SfxOn
    {
        get => PlayerPrefs.GetInt("SfxOn", 1) == 1;
        set => PlayerPrefs.SetInt("SfxOn", value ? 1 : 0);
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicVolume = PlayerPrefs.GetFloat("MusicVol", musicVolume);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        BuildClips();
        ApplyMusic();
    }

    // ── Public play methods ───────────────────────────────────────
    public void PlayCoin(int combo = 1) => Sfx(_coin, 1f + 0.06f * Mathf.Clamp(combo - 1, 0, 6));
    public void PlayJump()        => Sfx(_jump);
    public void PlaySlide()       => Sfx(_slide);
    public void PlaySwoosh()      => Sfx(_swoosh);
    public void PlayDeath()       => Sfx(_death);
    public void PlayPowerUp()     => Sfx(_power);
    public void PlayButton()      => Sfx(_button);
    public void PlayAchievement() => Sfx(_achieve);
    public void PlayBird()        => Sfx(_bird, UnityEngine.Random.Range(0.9f, 1.2f));
    public void PlayCricket()     => Sfx(_cricket, UnityEngine.Random.Range(0.95f, 1.1f));

    public void SetMusicVolume(float v)
    {
        musicVolume = Mathf.Clamp01(v);
        if (musicSource != null) musicSource.volume = musicVolume;
        PlayerPrefs.SetFloat("MusicVol", musicVolume);
    }

    void Sfx(AudioClip c, float pitch = 1f)
    {
        if (!SfxOn || c == null || sfxSource == null) return;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(c, sfxVolume);
    }

    void ApplyMusic()
    {
        if (musicSource == null) return;
        musicSource.clip = _music;
        musicSource.volume = musicVolume;
        if (MusicOn) { if (!musicSource.isPlaying) musicSource.Play(); }
        else musicSource.Stop();
    }

    // ── SFX synthesis ─────────────────────────────────────────────
    void BuildClips()
    {
        _coin = coinClip != null ? coinClip : Make("sfx_coin", 0.14f, t =>
            Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(1046f, 1568f, t / 0.14f) * t) * Env(t, 0.14f) * 0.5f);

        _jump = jumpClip != null ? jumpClip : Make("sfx_jump", 0.22f, t =>
            Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(300f, 640f, t / 0.22f) * t) * Env(t, 0.22f) * 0.45f);

        _slide = slideClip != null ? slideClip : Make("sfx_slide", 0.25f, t =>
            (Mathf.PerlinNoise(t * 600f, 0.3f) * 2f - 1f) * Env(t, 0.25f, 0.02f) * 0.4f);

        _swoosh = swooshClip != null ? swooshClip : Make("sfx_swoosh", 0.16f, t =>
            (Mathf.PerlinNoise(t * 900f, 7.7f) * 2f - 1f) * Env(t, 0.16f, 0.02f) * 0.35f);

        _death = deathClip != null ? deathClip : Make("sfx_death", 0.7f, t =>
        {
            float f = Mathf.Lerp(320f, 55f, t / 0.7f);
            float saw = 2f * (f * t - Mathf.Floor(f * t + 0.5f));
            float ns = (Mathf.PerlinNoise(t * 500f, 3.3f) * 2f - 1f) * 0.4f;
            return (saw * 0.5f + ns) * Env(t, 0.7f) * 0.7f;
        });

        _power = powerUpClip != null ? powerUpClip : Make("sfx_power", 0.45f, t =>
        {
            float seg = Mathf.Floor(t / 0.15f);
            float tt = t - seg * 0.15f;
            float f = seg < 1f ? 523f : seg < 2f ? 659f : 784f;
            return Mathf.Sin(2f * Mathf.PI * f * t) * Env(tt, 0.15f) * 0.45f;
        });

        _button = buttonClip != null ? buttonClip : Make("sfx_button", 0.07f, t =>
            Mathf.Sin(2f * Mathf.PI * 740f * t) * Env(t, 0.07f) * 0.4f);

        _achieve = achievementClip != null ? achievementClip : Make("sfx_achieve", 0.4f, t =>
        {
            float seg = Mathf.Floor(t / 0.2f);
            float tt = t - seg * 0.2f;
            float f = seg < 1f ? 659f : 988f;
            return Mathf.Sin(2f * Mathf.PI * f * t) * Env(tt, 0.2f) * 0.45f;
        });

        // two quick descending whistles
        _bird = birdClip != null ? birdClip : Make("sfx_bird", 0.32f, t =>
        {
            float v = 0f;
            v += Chirp(t, 0.00f, 0.09f, 3200f, 2300f);
            v += Chirp(t, 0.15f, 0.10f, 2900f, 2100f);
            return v * 0.22f;
        });

        // pulsed high-frequency trill
        _cricket = cricketClip != null ? cricketClip : Make("sfx_cricket", 0.5f, t =>
        {
            float gate = Mathf.Sin(2f * Mathf.PI * 28f * t) > 0.2f ? 1f : 0f;
            return Mathf.Sin(2f * Mathf.PI * 4300f * t) * gate * Env(t, 0.5f, 0.05f) * 0.1f;
        });

        _music = musicClip != null ? musicClip : MakeJungleMusic();
    }

    static float Chirp(float t, float start, float dur, float f0, float f1)
    {
        float tt = t - start;
        if (tt < 0f || tt > dur) return 0f;
        float f = Mathf.Lerp(f0, f1, tt / dur);
        return Mathf.Sin(2f * Mathf.PI * f * tt) * Env(tt, dur, 0.01f);
    }

    // ── Jungle music loop: drums + marimba + bass, 16 beats @ 100bpm ──
    AudioClip MakeJungleMusic()
    {
        int sr = 44100;
        float beat = 60f / 100f;              // 0.6s per beat
        int beats = 16;
        int n = (int)(sr * beat * beats);
        float[] d = new float[n];
        var rnd = new System.Random(1234);

        int S(float b) => (int)(b * beat * sr);

        void Tone(float startB, float durB, float f, float vol, float harm)
        {
            int s0 = S(startB);
            float durS = durB * beat;
            int len = (int)(durS * sr);
            for (int i = 0; i < len && s0 + i < n; i++)
            {
                float t = i / (float)sr;
                float env = Mathf.Clamp01(t / 0.004f) * Mathf.Exp(-4f * t / durS);
                float v = Mathf.Sin(2f * Mathf.PI * f * t);
                if (harm > 0f) v += harm * Mathf.Sin(2f * Mathf.PI * f * 3f * t);
                d[s0 + i] += v * vol * env;
            }
        }

        void Drum(float startB, float f0, float f1, float durS, float vol)
        {
            int s0 = S(startB);
            int len = (int)(durS * sr);
            for (int i = 0; i < len && s0 + i < n; i++)
            {
                float t = i / (float)sr;
                float f = Mathf.Lerp(f0, f1, t / durS);
                d[s0 + i] += Mathf.Sin(2f * Mathf.PI * f * t) * vol * Mathf.Exp(-9f * t / durS);
            }
        }

        void Shaker(float startB, float vol)
        {
            int s0 = S(startB);
            int len = (int)(0.045f * sr);
            for (int i = 0; i < len && s0 + i < n; i++)
            {
                float t = i / (float)sr;
                d[s0 + i] += ((float)(rnd.NextDouble() * 2.0 - 1.0)) * vol * Mathf.Exp(-10f * t / 0.045f);
            }
        }

        // kick pulse + tom offbeats
        for (int b = 0; b < beats; b += 2) Drum(b, 120f, 45f, 0.14f, 0.5f);
        for (float b = 1.5f; b < beats; b += 2f) Drum(b, 200f, 130f, 0.1f, 0.25f);

        // shaker eighths
        for (float b = 0f; b < beats; b += 0.5f) Shaker(b, 0.1f);

        // bass (A2 / G2)
        Tone(0f, 3.5f, 110f, 0.2f, 0f);
        Tone(4f, 3.5f, 98f, 0.2f, 0f);
        Tone(8f, 3.5f, 110f, 0.2f, 0f);
        Tone(12f, 3.5f, 98f, 0.2f, 0f);

        // marimba melody (A minor pentatonic)
        float[,] mel = {
            {0,440,1},{1,523,1},{2,659,2},{4,392,1},{5,440,1},{6,587,2},
            {8,659,1},{9,587,1},{10,523,2},{12,440,1},{13,523,1},{14,440,2}
        };
        for (int i = 0; i < mel.GetLength(0); i++)
            Tone(mel[i, 0], mel[i, 2], mel[i, 1], 0.18f, 0.35f);

        // normalize
        float peak = 0f;
        for (int i = 0; i < n; i++) peak = Mathf.Max(peak, Mathf.Abs(d[i]));
        if (peak > 0.85f)
        {
            float g = 0.85f / peak;
            for (int i = 0; i < n; i++) d[i] *= g;
        }

        var clip = AudioClip.Create("music_jungle", n, 1, sr, false);
        clip.SetData(d, 0);
        return clip;
    }

    static AudioClip Make(string name, float dur, Func<float, float> gen)
    {
        int sr = 44100;
        int n = Mathf.Max(1, (int)(sr * dur));
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            data[i] = Mathf.Clamp(gen(t), -1f, 1f);
        }
        var clip = AudioClip.Create(name, n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    static float Env(float t, float dur, float attack = 0.008f)
    {
        float a = Mathf.Clamp01(t / attack);
        float r = Mathf.Clamp01(1f - (t / dur));
        return a * r * r;
    }
}

/// <summary>Creates persistent managers automatically on app launch.</summary>
public static class GameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        Ensure<AudioManager>();
        Ensure<AdsManager>();
    }

    static void Ensure<T>() where T : Component
    {
        if (UnityEngine.Object.FindObjectOfType<T>() == null)
            new GameObject(typeof(T).Name).AddComponent<T>();
    }
}
