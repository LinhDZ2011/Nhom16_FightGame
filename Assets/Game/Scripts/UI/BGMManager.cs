using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    private AudioSource audioSource;

    public static void EnsureExists()
    {
        if (Instance != null) return;
        GameObject obj = new GameObject("BGMManager");
        obj.AddComponent<BGMManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 0.22f;
        audioSource.clip = GenerateArcadeLoopClip();

        bool enabled = PlayerPrefs.GetInt("BGMEnabled", 1) == 1;
        if (enabled)
        {
            audioSource.Play();
        }
    }

    public void SetEnabled(bool enabled)
    {
        PlayerPrefs.SetInt("BGMEnabled", enabled ? 1 : 0);
        PlayerPrefs.Save();
        if (audioSource == null) return;

        if (enabled && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (!enabled && audioSource.isPlaying)
        {
            audioSource.Pause();
        }
    }

    public bool IsEnabled()
    {
        return PlayerPrefs.GetInt("BGMEnabled", 1) == 1;
    }

    AudioClip GenerateArcadeLoopClip()
    {
        int sampleRate = 22050;
        float bpm = 128f;
        float beatSec = 60f / bpm;
        float loopDuration = beatSec * 16f; // 4 bars of 4/4
        int totalSamples = Mathf.RoundToInt(sampleRate * loopDuration);
        float[] data = new float[totalSamples];

        // Driving minor arcade bassline notes (E2, E2, G2, A2, B2, A2, G2, D2)
        float[] bassFreqs = { 82.41f, 82.41f, 98.00f, 110.00f, 123.47f, 110.00f, 98.00f, 73.42f };
        float stepSec = beatSec * 0.5f; // eighth notes

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / sampleRate;
            int stepIdx = Mathf.FloorToInt(t / stepSec);
            float stepT = t - stepIdx * stepSec;
            float env = Mathf.Exp(-stepT * 7.5f);

            // Synth bass (saw-like harmonic blend)
            float freq = bassFreqs[(stepIdx / 2) % bassFreqs.Length];
            float bass = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f +
                          Mathf.Sin(4f * Mathf.PI * freq * t) * 0.25f) * env * 0.45f;

            // Kick drum on every quarter beat
            float beatT = t % beatSec;
            float kick = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(110f, 38f, Mathf.Clamp01(beatT * 10f)) * beatT) *
                         Mathf.Exp(-beatT * 18f) * 0.45f;

            // Subtle lead arpeggio on off-beats
            float arpFreq = bassFreqs[stepIdx % bassFreqs.Length] * 4f;
            float arpEnv = (stepIdx % 2 == 1) ? Mathf.Exp(-stepT * 11f) * 0.14f : 0f;
            float arp = Mathf.Sin(2f * Mathf.PI * arpFreq * t) * arpEnv;

            data[i] = Mathf.Clamp(bass + kick + arp, -0.9f, 0.9f);
        }

        AudioClip clip = AudioClip.Create("ArcadeFightLoop", totalSamples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
