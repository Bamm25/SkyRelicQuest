using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SkyRelicQuest
{
    public enum GameState
    {
        Title,
        Playing,
        Paused,
        Victory,
        GameOver
    }

    /// <summary>
    /// Single run-state owner for Sky Relic Quest: tracks relics, score, lives,
    /// portal unlock state, pause state, win/lose conditions, and scene transitions.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        private static int s_campaignScoreAtLevelStart;

        [Header("Level Configuration")]
        [SerializeField] private string levelDisplayName = "Pulau Siang - Level 01";
        [SerializeField] private int targetRelics = 5;
        [SerializeField] private int maxLives = 3;
        [SerializeField] private AudioClip levelBgmClip;
        [SerializeField] private bool isMainMenuScene;

        public GameState State { get; private set; } = GameState.Playing;
        public string LevelDisplayName => levelDisplayName;
        public int TargetRelics => targetRelics;
        public int CollectedRelics { get; private set; }
        public int Score { get; private set; }
        public int MaxLives => maxLives;
        public int CurrentLives { get; private set; }
        public float ElapsedTime { get; private set; }
        public bool IsPortalUnlocked { get; private set; }

        public event Action OnHudChanged;
        public event Action OnPortalUnlocked;
        public event Action<GameState> OnStateChanged;
        public event Action<string, Color> OnFeedbackBanner;
        public event Action<Action> OnFadeOutRequested;

        private bool _isTransitioning;

        public static void ResetCampaignScore()
        {
            s_campaignScoreAtLevelStart = 0;
        }

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;

            CurrentLives = maxLives;
            Score = isMainMenuScene ? 0 : s_campaignScoreAtLevelStart;
            State = isMainMenuScene ? GameState.Title : GameState.Playing;
        }

        private void Start()
        {
            if (AudioManager.Instance != null && levelBgmClip != null)
            {
                AudioManager.Instance.FadeToMusic(levelBgmClip, 0.7f);
            }

            OnHudChanged?.Invoke();
            OnStateChanged?.Invoke(State);

            if (!isMainMenuScene)
            {
                ShowBanner($"{levelDisplayName}: Kumpulkan {targetRelics} Relik!", Palette.RelicGold);
            }
        }

        private void Update()
        {
            if (State == GameState.Playing)
            {
                ElapsedTime += Time.deltaTime;
            }
        }

        public void AddRelic(int points = 100)
        {
            if (State != GameState.Playing) return;

            CollectedRelics++;
            Score += points;
            OnHudChanged?.Invoke();

            if (!IsPortalUnlocked && CollectedRelics >= targetRelics)
            {
                IsPortalUnlocked = true;
                AudioManager.Instance?.PlayPortalUnlock();
                OnPortalUnlocked?.Invoke();
                OnHudChanged?.Invoke();
                ShowBanner("PORTAL TERBUKA! Menuju Gerbang Akhir!", Palette.PortalOpen);
            }
            else
            {
                ShowBanner($"Relik {CollectedRelics}/{targetRelics} (+{points})", Palette.RelicGold);
            }
        }

        public void AddBonusScore(int points, string message)
        {
            if (State != GameState.Playing) return;

            Score += points;
            OnHudChanged?.Invoke();
            if (!string.IsNullOrEmpty(message))
            {
                ShowBanner(message, Palette.TotemActive);
            }
        }

        public void ApplyDamage(int damage, int scorePenalty = 25)
        {
            if (State != GameState.Playing) return;

            CurrentLives = Mathf.Max(0, CurrentLives - damage);
            Score = Mathf.Max(0, Score - scorePenalty);
            OnHudChanged?.Invoke();

            if (CurrentLives <= 0)
            {
                TriggerGameOver();
            }
            else
            {
                ShowBanner($"Terkena! -{scorePenalty} Skor  (Sisa {CurrentLives} Nyawa)", Palette.UiDanger);
            }
        }

        public void OnReachFinish(int nextBuildIndex, bool isFinalLevel)
        {
            if (State != GameState.Playing || _isTransitioning) return;

            if (!IsPortalUnlocked)
            {
                ShowBanner($"Portal Terkunci! Kumpulkan {targetRelics - CollectedRelics} Relik lagi", Palette.PortalLocked);
                return;
            }

            if (isFinalLevel)
            {
                TriggerVictory();
                return;
            }

            s_campaignScoreAtLevelStart = Score + 250;
            Score = s_campaignScoreAtLevelStart;
            OnHudChanged?.Invoke();
            ShowBanner("LEVEL SELESAI! Bonus +250", Palette.UiSuccess);
            LoadSceneWithFade(nextBuildIndex);
        }

        public void TriggerVictory()
        {
            if (State == GameState.Victory) return;
            Score += 500;
            State = GameState.Victory;
            Time.timeScale = 0f;
            UnlockCursor();
            AudioManager.Instance?.PlayVictory();
            OnHudChanged?.Invoke();
            OnStateChanged?.Invoke(State);
        }

        public void TriggerGameOver()
        {
            if (State == GameState.GameOver) return;
            State = GameState.GameOver;
            Time.timeScale = 0f;
            UnlockCursor();
            AudioManager.Instance?.PlayGameOver();
            OnHudChanged?.Invoke();
            OnStateChanged?.Invoke(State);
        }

        public void TogglePause()
        {
            if (isMainMenuScene || _isTransitioning) return;
            if (State == GameState.Playing)
            {
                State = GameState.Paused;
                Time.timeScale = 0f;
                UnlockCursor();
                AudioManager.Instance?.PlayUIClick();
                OnStateChanged?.Invoke(State);
            }
            else if (State == GameState.Paused)
            {
                State = GameState.Playing;
                Time.timeScale = 1f;
                AudioManager.Instance?.PlayUIClick();
                OnStateChanged?.Invoke(State);
            }
        }

        public void RestartLevel()
        {
            if (_isTransitioning) return;
            Time.timeScale = 1f;
            if (State == GameState.GameOver || State == GameState.Victory)
            {
                // Keep score from start of this level on retry, or reset to 0 after victory
                if (State == GameState.Victory)
                {
                    s_campaignScoreAtLevelStart = 0;
                }
            }
            LoadSceneWithFade(SceneManager.GetActiveScene().buildIndex);
        }

        public void ReturnToMainMenu()
        {
            if (_isTransitioning) return;
            Time.timeScale = 1f;
            s_campaignScoreAtLevelStart = 0;
            UnlockCursor();
            LoadSceneWithFade(0);
        }

        public void LoadSceneWithFade(int buildIndex)
        {
            if (_isTransitioning) return;
            _isTransitioning = true;
            Time.timeScale = 1f;

            if (OnFadeOutRequested != null)
            {
                OnFadeOutRequested.Invoke(() => SceneManager.LoadScene(buildIndex));
            }
            else
            {
                StartCoroutine(LoadNextFrame(buildIndex));
            }
        }

        public void ShowBanner(string text, Color color)
        {
            OnFeedbackBanner?.Invoke(text, color);
        }

        private IEnumerator LoadNextFrame(int buildIndex)
        {
            yield return null;
            SceneManager.LoadScene(buildIndex);
        }

        private static void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
