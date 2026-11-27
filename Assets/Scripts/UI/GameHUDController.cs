using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SkyRelicQuest
{
    /// <summary>
    /// Controls Gameplay HUD, feedback banners, Pause & Audio Settings overlay,
    /// Game Over screen, Victory screen, and 0.3s unscaled transitions.
    /// </summary>
    public class GameHUDController : MonoBehaviour
    {
        [Header("HUD Elements")]
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI livesText;
        [SerializeField] private TextMeshProUGUI relicsText;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI portalStatusText;
        [SerializeField] private TextMeshProUGUI cameraModeText;
        [SerializeField] private UnityEngine.UI.Image relicFillBar;
        [SerializeField] private UnityEngine.UI.Button pauseButton;
        [SerializeField] private UnityEngine.UI.Button cameraModeButton;

        [Header("Feedback Banner")]
        [SerializeField] private RectTransform bannerRoot;
        [SerializeField] private UnityEngine.UI.Image bannerBg;
        [SerializeField] private TextMeshProUGUI bannerText;

        [Header("Overlay Panels")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private CanvasGroup fadeOverlay;

        [Header("Pause Audio Controls")]
        [SerializeField] private UnityEngine.UI.Button resumeButton;
        [SerializeField] private UnityEngine.UI.Button pauseRestartButton;
        [SerializeField] private UnityEngine.UI.Button pauseMenuButton;
        [SerializeField] private UnityEngine.UI.Slider musicSlider;
        [SerializeField] private UnityEngine.UI.Slider sfxSlider;
        [SerializeField] private UnityEngine.UI.Toggle muteToggle;

        [Header("End Screen Stats & Buttons")]
        [SerializeField] private TextMeshProUGUI gameOverStatsText;
        [SerializeField] private UnityEngine.UI.Button retryButton;
        [SerializeField] private UnityEngine.UI.Button gameOverMenuButton;
        [SerializeField] private TextMeshProUGUI victoryStatsText;
        [SerializeField] private UnityEngine.UI.Button playAgainButton;
        [SerializeField] private UnityEngine.UI.Button victoryMenuButton;

        [Header("Optional References")]
        [SerializeField] private CameraController cameraController;

        private Coroutine _bannerRoutine;
        private float _displayedScore;
        private float _targetScore;
        private float _displayedRelicFill;
        private float _targetRelicFill;

        private void Start()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (bannerRoot != null) bannerRoot.localScale = Vector3.zero;

            if (pauseButton != null) pauseButton.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            if (cameraModeButton != null) cameraModeButton.onClick.AddListener(OnCameraButtonClicked);

            if (resumeButton != null) resumeButton.onClick.AddListener(() => GameManager.Instance?.TogglePause());
            if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(OnRestartClicked);
            if (pauseMenuButton != null) pauseMenuButton.onClick.AddListener(OnMainMenuClicked);

            if (retryButton != null) retryButton.onClick.AddListener(OnRestartClicked);
            if (gameOverMenuButton != null) gameOverMenuButton.onClick.AddListener(OnMainMenuClicked);

            if (playAgainButton != null) playAgainButton.onClick.AddListener(OnPlayAgainClicked);
            if (victoryMenuButton != null) victoryMenuButton.onClick.AddListener(OnMainMenuClicked);

            SyncAudioControls();
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetMusicVolume(v));
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetSfxVolume(v));
            if (muteToggle != null) muteToggle.onValueChanged.AddListener(m => AudioManager.Instance?.SetMuted(m));

            if (cameraController == null && UnityEngine.Camera.main != null)
            {
                cameraController = UnityEngine.Camera.main.GetComponent<CameraController>();
            }
            if (cameraController != null)
            {
                cameraController.OnModeChanged += HandleCameraModeChanged;
                HandleCameraModeChanged(cameraController.CurrentMode);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHudChanged += HandleHudChanged;
                GameManager.Instance.OnStateChanged += HandleStateChanged;
                GameManager.Instance.OnFeedbackBanner += HandleFeedbackBanner;
                GameManager.Instance.OnFadeOutRequested += HandleFadeOutRequested;
                _displayedScore = GameManager.Instance.Score;
                _targetScore = _displayedScore;
                HandleHudChanged();
                HandleStateChanged(GameManager.Instance.State);
            }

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

        private void OnDestroy()
        {
            if (cameraController != null)
            {
                cameraController.OnModeChanged -= HandleCameraModeChanged;
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHudChanged -= HandleHudChanged;
                GameManager.Instance.OnStateChanged -= HandleStateChanged;
                GameManager.Instance.OnFeedbackBanner -= HandleFeedbackBanner;
                GameManager.Instance.OnFadeOutRequested -= HandleFadeOutRequested;
            }
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                GameManager.Instance?.TogglePause();
            }

            if (Mathf.Abs(_displayedScore - _targetScore) > 0.5f)
            {
                _displayedScore = Mathf.MoveTowards(_displayedScore, _targetScore, Time.unscaledDeltaTime * 360f);
                if (scoreText != null) scoreText.text = $"SKOR  {Mathf.RoundToInt(_displayedScore)}";
            }
            else if (scoreText != null && Mathf.Abs(_displayedScore - _targetScore) > 0.001f)
            {
                _displayedScore = _targetScore;
                scoreText.text = $"SKOR  {Mathf.RoundToInt(_displayedScore)}";
            }

            if (relicFillBar != null && Mathf.Abs(_displayedRelicFill - _targetRelicFill) > 0.001f)
            {
                _displayedRelicFill = Mathf.MoveTowards(_displayedRelicFill, _targetRelicFill, Time.unscaledDeltaTime * 2.5f);
                relicFillBar.fillAmount = _displayedRelicFill;
            }
        }

        private void SyncAudioControls()
        {
            var audio = AudioManager.Instance;
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(audio != null ? audio.MusicVolume : 0.65f);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(audio != null ? audio.SfxVolume : 0.85f);
            if (muteToggle != null) muteToggle.SetIsOnWithoutNotify(audio != null && audio.IsMuted);
        }

        private void HandleHudChanged()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            if (levelText != null) levelText.text = gm.LevelDisplayName;

            if (livesText != null)
            {
                livesText.text = $"NYAWA  {gm.CurrentLives} / {gm.MaxLives}";
                livesText.color = gm.CurrentLives <= 1 ? Palette.UiDanger : Palette.UiTextLight;
            }

            if (relicsText != null)
            {
                relicsText.text = $"RELIK  {gm.CollectedRelics} / {gm.TargetRelics}";
            }

            _targetScore = gm.Score;
            if (scoreText != null && Mathf.Approximately(_displayedScore, _targetScore))
            {
                scoreText.text = $"SKOR  {gm.Score}";
            }

            _targetRelicFill = gm.TargetRelics > 0 ? Mathf.Clamp01((float)gm.CollectedRelics / gm.TargetRelics) : 1f;
            if (relicFillBar != null && Mathf.Approximately(_displayedRelicFill, _targetRelicFill))
            {
                relicFillBar.fillAmount = _targetRelicFill;
            }

            if (portalStatusText != null)
            {
                if (gm.IsPortalUnlocked)
                {
                    portalStatusText.text = "PORTAL: TERBUKA! MASUKI GERBANG";
                    portalStatusText.color = Palette.PortalOpen;
                }
                else
                {
                    int rem = Mathf.Max(0, gm.TargetRelics - gm.CollectedRelics);
                    portalStatusText.text = $"PORTAL: TERKUNCI ({rem} RELIK LAGI)";
                    portalStatusText.color = Palette.RelicGold;
                }
            }
        }

        private void HandleCameraModeChanged(CameraViewMode mode)
        {
            if (cameraModeText == null) return;
            cameraModeText.text = mode switch
            {
                CameraViewMode.OrbitFollow => "KAMERA [C]: ORBIT (KLIK KANAN + GULIR)",
                CameraViewMode.AutoFollow => "KAMERA [C]: IKUTI OTOMATIS",
                CameraViewMode.StaticOverview => "KAMERA [C]: TINJAUAN PULAU",
                _ => "KAMERA [C]"
            };
        }

        private void HandleStateChanged(GameState state)
        {
            if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
            if (gameOverPanel != null) gameOverPanel.SetActive(state == GameState.GameOver);
            if (victoryPanel != null) victoryPanel.SetActive(state == GameState.Victory);

            if (state == GameState.Paused) SyncAudioControls();

            var gm = GameManager.Instance;
            if (gm == null) return;

            if (state == GameState.GameOver && gameOverStatsText != null)
            {
                gameOverStatsText.text = $"Skor: {gm.Score}   |   Relik: {gm.CollectedRelics}/{gm.TargetRelics}";
            }

            if (state == GameState.Victory && victoryStatsText != null)
            {
                int mins = Mathf.FloorToInt(gm.ElapsedTime / 60f);
                int secs = Mathf.FloorToInt(gm.ElapsedTime % 60f);
                victoryStatsText.text = $"Skor Akhir: {gm.Score}   |   Waktu Level: {mins:00}:{secs:00}";
            }
        }

        private void HandleFeedbackBanner(string msg, Color accentColor)
        {
            if (bannerRoot == null || bannerText == null) return;
            bannerText.text = msg;
            bannerText.color = accentColor;
            if (bannerBg != null) bannerBg.color = Palette.UiPanelBg;

            if (_bannerRoutine != null) StopCoroutine(_bannerRoutine);
            _bannerRoutine = StartCoroutine(BannerRoutine());
        }

        private IEnumerator BannerRoutine()
        {
            yield return SimpleJuice.Tween(0.28f, v =>
            {
                if (bannerRoot != null) bannerRoot.localScale = Vector3.one * v;
            }, SimpleJuice.EaseOutBack, true);

            yield return new WaitForSecondsRealtime(1.65f);

            yield return SimpleJuice.Tween(0.22f, v =>
            {
                if (bannerRoot != null) bannerRoot.localScale = Vector3.one * (1f - v);
            }, SimpleJuice.EaseOutCubic, true);

            if (bannerRoot != null) bannerRoot.localScale = Vector3.zero;
            _bannerRoutine = null;
        }

        private void HandleFadeOutRequested(Action onComplete)
        {
            StartCoroutine(FadeOutRoutine(onComplete));
        }

        private IEnumerator FadeOutRoutine(Action onComplete)
        {
            if (fadeOverlay != null)
            {
                fadeOverlay.blocksRaycasts = true;
                yield return SimpleJuice.Tween(0.3f, v =>
                {
                    if (fadeOverlay != null) fadeOverlay.alpha = v;
                }, SimpleJuice.EaseOutCubic, true);
            }
            onComplete?.Invoke();
        }

        private void OnCameraButtonClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            cameraController?.CycleMode();
        }

        private void OnRestartClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            GameManager.Instance?.RestartLevel();
        }

        private void OnPlayAgainClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            GameManager.ResetCampaignScore();
            GameManager.Instance?.LoadSceneWithFade(1);
        }

        private void OnMainMenuClicked()
        {
            AudioManager.Instance?.PlayUIClick();
            GameManager.Instance?.ReturnToMainMenu();
        }
    }
}
