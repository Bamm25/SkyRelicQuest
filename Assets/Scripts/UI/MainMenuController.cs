using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace SkyRelicQuest
{
    /// <summary>
    /// Controls the MainMenu uGUI shell: Play transition with 0.3s fade,
    /// Story/Controls modal, Music & SFX sliders, Mute toggle, Quit, and pulsing prompt.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private UnityEngine.UI.Button playButton;
        [SerializeField] private UnityEngine.UI.Button controlsButton;
        [SerializeField] private UnityEngine.UI.Button closeControlsButton;
        [SerializeField] private UnityEngine.UI.Button quitButton;

        [Header("Audio Controls")]
        [SerializeField] private UnityEngine.UI.Slider musicSlider;
        [SerializeField] private UnityEngine.UI.Slider sfxSlider;
        [SerializeField] private UnityEngine.UI.Toggle muteToggle;
        [SerializeField] private TextMeshProUGUI musicValueText;
        [SerializeField] private TextMeshProUGUI sfxValueText;

        [Header("Panels & Visuals")]
        [SerializeField] private GameObject controlsPanel;
        [SerializeField] private TextMeshProUGUI promptText;
        [SerializeField] private CanvasGroup fadeOverlay;

        private bool _starting;

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (controlsPanel != null) controlsPanel.SetActive(false);

            if (playButton != null) playButton.onClick.AddListener(OnPlayClicked);
            if (controlsButton != null) controlsButton.onClick.AddListener(OnControlsClicked);
            if (closeControlsButton != null) closeControlsButton.onClick.AddListener(OnCloseControlsClicked);
            if (quitButton != null) quitButton.onClick.AddListener(OnQuitClicked);

            SyncAudioUI();

            if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
            if (muteToggle != null) muteToggle.onValueChanged.AddListener(OnMuteToggled);

            if (fadeOverlay != null)
            {
                fadeOverlay.alpha = 1f;
                fadeOverlay.blocksRaycasts = false;
                StartCoroutine(SimpleJuice.Tween(0.3f, v =>
                {
                    if (fadeOverlay != null) fadeOverlay.alpha = 1f - v;
                }, SimpleJuice.EaseOutCubic, true));
            }
        }

        private void Update()
        {
            if (promptText != null)
            {
                float pulse = 0.55f + 0.45f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Mathf.PI / 0.8f));
                Color c = Palette.UiTextLight;
                c.a = pulse;
                promptText.color = c;
            }

            if (!_starting && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            {
                OnPlayClicked();
            }
        }

        private void SyncAudioUI()
        {
            var audio = AudioManager.Instance;
            float mVol = audio != null ? audio.MusicVolume : 0.65f;
            float sVol = audio != null ? audio.SfxVolume : 0.85f;
            bool muted = audio != null && audio.IsMuted;

            if (musicSlider != null) musicSlider.SetValueWithoutNotify(mVol);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sVol);
            if (muteToggle != null) muteToggle.SetIsOnWithoutNotify(muted);

            UpdateVolumeLabels(mVol, sVol);
        }

        private void UpdateVolumeLabels(float mVol, float sVol)
        {
            if (musicValueText != null) musicValueText.text = $"{Mathf.RoundToInt(mVol * 100f)}%";
            if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(sVol * 100f)}%";
        }

        private void OnPlayClicked()
        {
            if (_starting) return;
            _starting = true;
            AudioManager.Instance?.PlayUIClick();
            GameManager.ResetCampaignScore();
            StartCoroutine(FadeAndLoad(1));
        }

        private void OnControlsClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            if (controlsPanel != null) controlsPanel.SetActive(!controlsPanel.activeSelf);
        }

        private void OnCloseControlsClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            if (controlsPanel != null) controlsPanel.SetActive(false);
        }

        private void OnQuitClicked()
        {
            AudioManager.Instance?.PlayUIClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void OnMusicSliderChanged(float value)
        {
            AudioManager.Instance?.SetMusicVolume(value);
            UpdateVolumeLabels(value, sfxSlider != null ? sfxSlider.value : 0.85f);
        }

        private void OnSfxSliderChanged(float value)
        {
            AudioManager.Instance?.SetSfxVolume(value);
            UpdateVolumeLabels(musicSlider != null ? musicSlider.value : 0.65f, value);
        }

        private void OnMuteToggled(bool muted)
        {
            AudioManager.Instance?.SetMuted(muted);
        }

        private IEnumerator FadeAndLoad(int buildIndex)
        {
            if (fadeOverlay != null)
            {
                fadeOverlay.blocksRaycasts = true;
                yield return SimpleJuice.Tween(0.3f, v =>
                {
                    if (fadeOverlay != null) fadeOverlay.alpha = v;
                }, SimpleJuice.EaseOutCubic, true);
            }
            SceneManager.LoadScene(buildIndex);
        }
    }
}
