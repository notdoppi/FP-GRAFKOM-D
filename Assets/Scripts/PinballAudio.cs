using UnityEngine;

namespace Pinball3D
{
    /// <summary>
    /// Procedural arcade sound effect synthesizer using AudioClip.Create
    /// so the project has rich audio feedback without external asset dependencies.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class PinballAudio : MonoBehaviour
    {
        public static PinballAudio Instance { get; private set; }

        public bool IsMuted { get; private set; }

        private AudioSource source;
        private AudioClip flipperClip;
        private AudioClip bumperClip;
        private AudioClip slingshotClip;
        private AudioClip targetClip;
        private AudioClip launchClip;
        private AudioClip spinnerClip;
        private AudioClip drainClip;
        private AudioClip bonusClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;

            GenerateClips();
        }

        private void GenerateClips()
        {
            flipperClip = CreateToneClip("Flipper", 220f, 120f, 0.06f, 0.35f);
            bumperClip = CreateToneClip("Bumper", 520f, 880f, 0.11f, 0.45f);
            slingshotClip = CreateToneClip("Slingshot", 360f, 620f, 0.09f, 0.4f);
            targetClip = CreateToneClip("Target", 660f, 990f, 0.12f, 0.4f);
            launchClip = CreateToneClip("Launch", 140f, 440f, 0.22f, 0.45f);
            spinnerClip = CreateToneClip("Spinner", 820f, 1040f, 0.04f, 0.22f);
            drainClip = CreateToneClip("Drain", 320f, 90f, 0.38f, 0.45f);
            bonusClip = CreateArpeggioClip("Bonus", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.36f, 0.4f);
        }

        private AudioClip CreateToneClip(string clipName, float startFreq, float endFreq, float duration, float volume)
        {
            int sampleRate = 22050;
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[sampleCount];
            float phase = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += 2f * Mathf.PI * freq / sampleRate;
                float env = Mathf.Pow(1f - t, 1.5f);
                data[i] = Mathf.Sin(phase) * env * volume;
            }

            AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private AudioClip CreateArpeggioClip(string clipName, float[] freqs, float duration, float volume)
        {
            int sampleRate = 22050;
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[sampleCount];
            float phase = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleCount;
                int noteIndex = Mathf.Min(freqs.Length - 1, Mathf.FloorToInt(t * freqs.Length));
                phase += 2f * Mathf.PI * freqs[noteIndex] / sampleRate;
                float env = 1f - t;
                data[i] = Mathf.Sin(phase) * env * volume;
            }

            AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
        }

        private void Play(AudioClip clip, float pitchVariance = 0.06f)
        {
            if (IsMuted || clip == null || source == null) return;
            source.pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
            source.PlayOneShot(clip);
        }

        public void PlayFlipper() => Play(flipperClip, 0.04f);
        public void PlayBumper() => Play(bumperClip, 0.1f);
        public void PlaySlingshot() => Play(slingshotClip, 0.08f);
        public void PlayTarget() => Play(targetClip, 0.06f);
        public void PlayLaunch() => Play(launchClip, 0.03f);
        public void PlaySpinner() => Play(spinnerClip, 0.12f);
        public void PlayDrain() => Play(drainClip, 0.02f);
        public void PlayBonusChime() => Play(bonusClip, 0.0f);
    }
}
