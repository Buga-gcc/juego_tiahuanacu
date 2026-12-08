using System;
using System.Collections.Generic;
using UnityEngine;

namespace CoinAdventure3D
{
    /* GUÍA PARA EXPONER
     * Responsabilidad: concentra música y efectos, genera sonidos provisionales y conserva
     * volúmenes. Cue es el catálogo que utilizan los demás sistemas.
     * Qué modificar: musicVolume/sfxVolume cambian mezcla inicial; BuildClips cambia timbre,
     * frecuencia y duración; Play es 2D y PlayAt es espacial 3D. Alterar SampleRate cambia
     * calidad y memoria de todos los sonidos sintetizados.
     */
    /// <summary>
    /// Sistema central de audio. Genera efectos provisionales en memoria, separa ambiente/SFX
    /// y conserva los volúmenes elegidos para poder sustituir los clips sin cambiar el gameplay.
    /// </summary>
    public sealed class GameAudioManager : MonoBehaviour
    {
        public enum Cue
        {
            UiHover,
            UiConfirm,
            Jump,
            PuzzleRotate,
            PuzzleCorrect,
            Pickup,
            Damage,
            Checkpoint,
            ShieldEarned,
            ShieldBreak,
            SentinelCharge,
            SentinelShoot,
            SentinelImpact,
            StoneGuardianCrack,
            StoneGuardianBreak,
            EnemyDefeated,
            GateOpen,
            Milestone,
            GameOver
        }

        private const int SampleRate = 44100;
        private const string MusicVolumeKey = "Audio.MusicVolume";
        private const string SfxVolumeKey = "Audio.SfxVolume";

        private static GameAudioManager instance;

        private readonly Dictionary<Cue, AudioClip> clips = new Dictionary<Cue, AudioClip>();
        private AudioSource sfxSource;
        private AudioSource ambientSource;
        private bool ownsAmbientClip;
        private float musicVolume = 0.55f;
        private float sfxVolume = 0.8f;
        private bool ambientDucked;

        public static GameAudioManager Instance => instance;
        public static bool IsReady => instance != null && instance.clips.Count > 0;
        public float MusicVolume => musicVolume;
        public float SfxVolume => sfxVolume;
        public int GeneratedClipCount => clips.Count;
        public bool AmbientIsPlaying => ambientSource != null && ambientSource.isPlaying;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            EnsureExists();
        }

        public static GameAudioManager EnsureExists()
        {
            if (instance != null) return instance;

            GameAudioManager existing = FindAnyObjectByType<GameAudioManager>();
            if (existing != null)
            {
                instance = existing;
                return existing;
            }

            GameObject audioObject = new GameObject("GameAudioManager");
            return audioObject.AddComponent<GameAudioManager>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, musicVolume));
            sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, sfxVolume));

            BuildSources();
            BuildClips();
            StartAmbient();
        }

        public static void Play(Cue cue, float volumeScale = 1f)
        {
            GameAudioManager manager = EnsureExists();
            if (!manager.clips.TryGetValue(cue, out AudioClip clip) || clip == null) return;

            float variation = cue == Cue.Pickup ? UnityEngine.Random.Range(0.94f, 1.07f) : 1f;
            manager.sfxSource.pitch = variation;
            manager.sfxSource.PlayOneShot(clip, Mathf.Clamp01(volumeScale) * manager.sfxVolume);
        }

        public static void PlayAt(Cue cue, Vector3 position, float volumeScale = 1f)
        {
            GameAudioManager manager = EnsureExists();
            if (!manager.clips.TryGetValue(cue, out AudioClip clip) || clip == null) return;

            GameObject emitter = new GameObject($"Audio_{cue}");
            emitter.transform.position = position;
            AudioSource source = emitter.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1.5f;
            source.maxDistance = 20f;
            source.ignoreListenerPause = true;
            source.pitch = cue == Cue.PuzzleRotate ? UnityEngine.Random.Range(0.93f, 1.07f) : 1f;
            source.PlayOneShot(clip, Mathf.Clamp01(volumeScale) * manager.sfxVolume);
            Destroy(emitter, clip.length / Mathf.Max(0.01f, Mathf.Abs(source.pitch)) + 0.1f);
        }

        public static void SetPaused(bool paused)
        {
            if (instance == null || instance.ambientSource == null) return;
            instance.ambientDucked = paused;
            instance.ApplyAmbientVolume();
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicVolumeKey, musicVolume);
            PlayerPrefs.Save();
            ApplyAmbientVolume();
        }

        public void SetSfxVolume(float value)
        {
            sfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxVolumeKey, sfxVolume);
            PlayerPrefs.Save();
        }

        private void BuildSources()
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.ignoreListenerPause = true;

            ambientSource = gameObject.AddComponent<AudioSource>();
            ambientSource.playOnAwake = false;
            ambientSource.loop = true;
            ambientSource.spatialBlend = 0f;
            ambientSource.ignoreListenerPause = true;
        }

        private void BuildClips()
        {
            clips[Cue.UiHover] = CreateTone("UI_Hover", 0.055f, 520f, 610f, Waveform.Sine, 0.22f);
            clips[Cue.UiConfirm] = CreateNoiseClick("UI_Confirm", 0.045f, 0.34f);
            clips[Cue.Jump] = CreateTone("Player_Jump", 0.16f, 340f, 720f, Waveform.Triangle, 0.24f);
            clips[Cue.PuzzleRotate] = CreateStoneScrape("Puzzle_Stone_Rotate", 0.34f, 0.42f);
            clips[Cue.PuzzleCorrect] = CreateSequence("Puzzle_Stone_Correct", new[] { 392f, 523.25f }, 0.13f, 0.3f);
            clips[Cue.Pickup] = CreateTone("Chakana_Pickup", 0.11f, 880f, 1320f, Waveform.Sine, 0.42f);
            clips[Cue.Damage] = CreateTone("Player_Damage", 0.22f, 190f, 82f, Waveform.Saw, 0.34f);
            clips[Cue.Checkpoint] = CreateSequence("Checkpoint", new[] { 392f, 523.25f, 659.25f }, 0.12f, 0.32f);
            clips[Cue.ShieldEarned] = CreateSequence("Ceremonial_Shield_Earned", new[] { 440f, 554.37f, 659.25f, 880f }, 0.11f, 0.3f);
            clips[Cue.ShieldBreak] = CreateTone("Ceremonial_Shield_Break", 0.28f, 720f, 185f, Waveform.Triangle, 0.38f);
            clips[Cue.SentinelCharge] = CreateTone("Sentinel_Charge", 0.7f, 150f, 620f, Waveform.Sine, 0.2f);
            clips[Cue.SentinelShoot] = CreateStoneScrape("Sentinel_Shoot", 0.2f, 0.5f);
            clips[Cue.SentinelImpact] = CreateRumble("Sentinel_Impact", 0.18f, 0.28f);
            clips[Cue.StoneGuardianCrack] = CreateStoneScrape("Stone_Guardian_Crack", 0.3f, 0.58f);
            clips[Cue.StoneGuardianBreak] = CreateRumble("Stone_Guardian_Break", 0.52f, 0.46f);
            clips[Cue.EnemyDefeated] = CreateTone("Enemy_Defeated", 0.16f, 330f, 120f, Waveform.Square, 0.25f);
            clips[Cue.GateOpen] = CreateRumble("Gate_Open", 0.75f, 0.32f);
            clips[Cue.Milestone] = CreateSequence("Milestone", new[] { 523.25f, 659.25f, 783.99f }, 0.15f, 0.36f);
            clips[Cue.GameOver] = CreateSequence("Game_Over", new[] { 392f, 311.13f, 220f }, 0.18f, 0.28f);
        }

        private void StartAmbient()
        {
            AudioClip importedMusic = Resources.Load<AudioClip>("Audio/Music/LluviaEnPuna");
            if (importedMusic != null)
            {
                ambientSource.clip = importedMusic;
                ownsAmbientClip = false;
            }
            else
            {
                ambientSource.clip = CreateAmbient("Altiplano_Ambient", 6f);
                ownsAmbientClip = true;
                Debug.LogWarning("[GameAudioManager] No se encontró LluviaEnPuna; se usa el ambiente provisional.");
            }

            ApplyAmbientVolume();
            ambientSource.Play();
        }

        private void ApplyAmbientVolume()
        {
            if (ambientSource == null) return;
            ambientSource.volume = musicVolume * (ambientDucked ? 0.24f : 0.38f);
        }

        private static AudioClip CreateTone(string name, float duration, float startFrequency,
            float endFrequency, Waveform waveform, float amplitude)
        {
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[sampleCount];
            double phase = 0d;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)Mathf.Max(1, sampleCount - 1);
                float frequency = Mathf.Lerp(startFrequency, endFrequency, t);
                phase += 2d * Math.PI * frequency / SampleRate;
                float wave = SampleWave(waveform, phase);
                data[i] = wave * amplitude * Envelope(t, 0.05f, 1.8f);
            }

            return CreateClip(name, data);
        }

        private static AudioClip CreateSequence(string name, float[] frequencies, float noteDuration, float amplitude)
        {
            int noteSamples = Mathf.CeilToInt(noteDuration * SampleRate);
            float[] data = new float[noteSamples * frequencies.Length];

            for (int note = 0; note < frequencies.Length; note++)
            {
                double phase = 0d;
                for (int i = 0; i < noteSamples; i++)
                {
                    float t = i / (float)Mathf.Max(1, noteSamples - 1);
                    phase += 2d * Math.PI * frequencies[note] / SampleRate;
                    float fundamental = Mathf.Sin((float)phase);
                    float overtone = Mathf.Sin((float)(phase * 2d)) * 0.18f;
                    data[note * noteSamples + i] = (fundamental + overtone) * amplitude * Envelope(t, 0.04f, 1.5f);
                }
            }

            return CreateClip(name, data);
        }

        private static AudioClip CreateNoiseClick(string name, float duration, float amplitude)
        {
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[sampleCount];
            System.Random random = new System.Random(2147);
            float filtered = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)Mathf.Max(1, sampleCount - 1);
                float white = (float)(random.NextDouble() * 2d - 1d);
                filtered = Mathf.Lerp(filtered, white, 0.32f);
                data[i] = filtered * amplitude * Envelope(t, 0.1f, 3.4f);
            }

            return CreateClip(name, data);
        }

        private static AudioClip CreateRumble(string name, float duration, float amplitude)
        {
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[sampleCount];
            System.Random random = new System.Random(8421);
            float brown = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)Mathf.Max(1, sampleCount - 1);
                float white = (float)(random.NextDouble() * 2d - 1d);
                brown = Mathf.Clamp(brown * 0.985f + white * 0.045f, -1f, 1f);
                float lowTone = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(72f, 44f, t) * i / SampleRate) * 0.45f;
                data[i] = (brown + lowTone) * amplitude * Envelope(t, 0.04f, 1.2f);
            }

            return CreateClip(name, data);
        }

        private static AudioClip CreateStoneScrape(string name, float duration, float amplitude)
        {
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[sampleCount];
            System.Random random = new System.Random(4307);
            float filtered = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float time = i / (float)SampleRate;
                float normalized = i / (float)Mathf.Max(1, sampleCount - 1);
                float noise = (float)(random.NextDouble() * 2d - 1d);
                filtered = Mathf.Lerp(filtered, noise, 0.09f);
                float grit = filtered * (0.72f + 0.28f * Mathf.Sin(2f * Mathf.PI * 18f * time));
                float weight = Mathf.Sin(2f * Mathf.PI * 76f * time) * 0.22f;
                float envelope = Mathf.Sin(Mathf.PI * normalized);
                float edgeFade = Mathf.Min(1f, Mathf.Min(time, duration - time) / 0.005f);
                data[i] = (grit + weight) * envelope * edgeFade * amplitude;
            }

            return CreateClip(name, data);
        }

        private static AudioClip CreateAmbient(string name, float duration)
        {
            int sampleCount = Mathf.CeilToInt(duration * SampleRate);
            float[] data = new float[sampleCount];
            System.Random random = new System.Random(12121);
            float brown = 0f;

            for (int i = 0; i < sampleCount; i++)
            {
                float white = (float)(random.NextDouble() * 2d - 1d);
                brown = Mathf.Clamp(brown * 0.995f + white * 0.018f, -1f, 1f);
                float t = i / (float)SampleRate;
                float pulse = 0.82f + Mathf.Sin(2f * Mathf.PI * (1f / 6f) * t) * 0.18f;
                float drone = Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.18f;
                float fifth = Mathf.Sin(2f * Mathf.PI * 165f * t) * 0.11f;
                float octave = Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.065f;
                float wind = brown * 0.055f;
                data[i] = (drone + fifth + octave) * pulse + wind;
            }

            ApplyLoopFade(data, Mathf.RoundToInt(SampleRate * 0.25f));
            return CreateClip(name, data);
        }

        private static AudioClip CreateClip(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float Envelope(float normalizedTime, float attackFraction, float decayPower)
        {
            const float edge = 0.005f;
            float fadeIn = Mathf.Clamp01(normalizedTime / Mathf.Max(edge, attackFraction));
            float fadeOut = Mathf.Clamp01((1f - normalizedTime) / edge);
            return fadeIn * fadeOut * Mathf.Pow(1f - normalizedTime, decayPower);
        }

        private static void ApplyLoopFade(float[] data, int fadeSamples)
        {
            int count = Mathf.Min(fadeSamples, data.Length / 2);
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)Mathf.Max(1, count - 1);
                data[i] *= t;
                data[data.Length - 1 - i] *= t;
            }
        }

        private static float SampleWave(Waveform waveform, double phase)
        {
            float sine = Mathf.Sin((float)phase);
            switch (waveform)
            {
                case Waveform.Square:
                    return sine >= 0f ? 0.75f : -0.75f;
                case Waveform.Saw:
                    return (float)(2d * (phase / (2d * Math.PI) - Math.Floor(0.5d + phase / (2d * Math.PI))));
                case Waveform.Triangle:
                    return 0.72f * (2f / Mathf.PI) * Mathf.Asin(sine);
                default:
                    return sine;
            }
        }

        private void OnDestroy()
        {
            if (instance != this) return;

            foreach (AudioClip clip in clips.Values)
            {
                if (clip != null) Destroy(clip);
            }

            if (ownsAmbientClip && ambientSource != null && ambientSource.clip != null)
            {
                Destroy(ambientSource.clip);
            }

            instance = null;
        }

        private enum Waveform
        {
            Sine,
            Square,
            Saw,
            Triangle
        }
    }
}
