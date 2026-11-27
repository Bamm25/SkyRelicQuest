using System;
using System.Collections;
using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Persistent audio manager controlling looping BGM (with fade in/out),
    /// SFX one-shots, mute toggle, and Music/SFX volume sliders.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private const string PrefMusicVol = "SRQ_MusicVol";
        private const string PrefSfxVol = "SRQ_SfxVol";
        private const string PrefMuted = "SRQ_Muted";

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Default Clips")]
        [SerializeField] private AudioClip uiClickClip;
        [SerializeField] private AudioClip portalUnlockClip;
        [SerializeField] private AudioClip victoryClip;
        [SerializeField] private AudioClip gameOverClip;

        public float MusicVolume { get; private set; } = 0.65f;
        public float SfxVolume { get; private set; } = 0.85f;
        public bool IsMuted { get; private set; }

        public float EffectiveMusicVolume => IsMuted ? 0f : MusicVolume * _bgmFadeFactor;
        public float EffectiveSfxVolume => IsMuted ? 0f : SfxVolume;

        public event Action OnVolumeChanged;

        private float _bgmFadeFactor = 1f;
        private Coroutine _fadeRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                // Preserve persistent user audio settings while updating BGM track if scene provides a new clip
                if (bgmSource != null && bgmSource.clip != null)
                {
                    Instance.FadeToMusic(bgmSource.clip, 0.65f);
                }
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            MusicVolume = PlayerPrefs.GetFloat(PrefMusicVol, 0.65f);
            SfxVolume = PlayerPrefs.GetFloat(PrefSfxVol, 0.85f);
            IsMuted = PlayerPrefs.GetInt(PrefMuted, 0) == 1;

            EnsureSources();
            ApplyVolumes();

            if (bgmSource != null && bgmSource.clip != null && !bgmSource.isPlaying)
            {
                bgmSource.Play();
            }
        }

        private void EnsureSources()
        {
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
            }
            bgmSource.playOnAwake = true;
            bgmSource.loop = true;
            bgmSource.spatialBlend = 0f;

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
            }
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(PrefMusicVol, MusicVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(PrefSfxVol, SfxVolume);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void SetMuted(bool muted)
        {
            IsMuted = muted;
            PlayerPrefs.SetInt(PrefMuted, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyVolumes();
        }

        public void FadeToMusic(AudioClip newClip, float duration = 0.6f)
        {
            if (newClip == null || bgmSource == null) return;
            if (bgmSource.clip == newClip && bgmSource.isPlaying) return;

            if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);
            _fadeRoutine = StartCoroutine(FadeSwapRoutine(newClip, duration));
        }

        private IEnumerator FadeSwapRoutine(AudioClip newClip, float duration)
        {
            float half = Mathf.Max(0.1f, duration * 0.5f);
            if (bgmSource.isPlaying)
            {
                yield return SimpleJuice.Tween(half, v =>
                {
                    _bgmFadeFactor = 1f - v;
                    if (bgmSource != null) bgmSource.volume = EffectiveMusicVolume;
                }, SimpleJuice.EaseOutCubic, true);
            }

            bgmSource.clip = newClip;
            bgmSource.loop = true;
            bgmSource.Play();

            yield return SimpleJuice.Tween(half, v =>
            {
                _bgmFadeFactor = v;
                if (bgmSource != null) bgmSource.volume = EffectiveMusicVolume;
            }, SimpleJuice.EaseOutCubic, true);

            _bgmFadeFactor = 1f;
            ApplyVolumes();
            _fadeRoutine = null;
        }

        public void PlayUIClick() => PlayOneShot(uiClickClip, 0.04f, 0.85f);
        public void PlayPortalUnlock() => PlayOneShot(portalUnlockClip, 0f, 0.95f);
        public void PlayVictory() => PlayOneShot(victoryClip, 0f, 1.0f);
        public void PlayGameOver() => PlayOneShot(gameOverClip, 0f, 1.0f);

        public void PlayOneShot(AudioClip clip, float pitchJitter = 0.05f, float scale = 1f)
        {
            if (clip == null || sfxSource == null || IsMuted) return;
            sfxSource.pitch = pitchJitter > 0f ? UnityEngine.Random.Range(1f - pitchJitter, 1f + pitchJitter) : 1f;
            sfxSource.PlayOneShot(clip, EffectiveSfxVolume * scale);
        }

        public AudioSource GetBgmSource() => bgmSource;

        private void ApplyVolumes()
        {
            if (bgmSource != null) bgmSource.volume = EffectiveMusicVolume;
            if (sfxSource != null) sfxSource.volume = EffectiveSfxVolume;
            OnVolumeChanged?.Invoke();
        }
    }
}
