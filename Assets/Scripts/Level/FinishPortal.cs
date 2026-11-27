using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Trigger-based Finish Portal (Modul 6): locked until target relics are collected,
    /// then glows open and transitions to the next level or Victory screen.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class FinishPortal : MonoBehaviour
    {
        [SerializeField] private int nextSceneBuildIndex = 2;
        [SerializeField] private bool isFinalLevel;
        [SerializeField] private Renderer portalCoreRenderer;
        [SerializeField] private Material lockedMaterial;
        [SerializeField] private Material openMaterial;
        [SerializeField] private AudioSource unlockAudioSource;

        private bool _isOpen;

        private void Start()
        {
            var col = GetComponent<BoxCollider>();
            if (col != null) col.isTrigger = true;

            RefreshAudioVolume();
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.OnVolumeChanged += RefreshAudioVolume;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPortalUnlocked += HandlePortalUnlocked;
                SetPortalVisual(GameManager.Instance.IsPortalUnlocked);
            }
            else
            {
                SetPortalVisual(false);
            }
        }

        private void OnDestroy()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.OnVolumeChanged -= RefreshAudioVolume;
            }
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPortalUnlocked -= HandlePortalUnlocked;
            }
        }

        private void RefreshAudioVolume()
        {
            if (unlockAudioSource != null && AudioManager.Instance != null)
            {
                unlockAudioSource.volume = AudioManager.Instance.EffectiveSfxVolume;
            }
        }

        private void HandlePortalUnlocked()
        {
            SetPortalVisual(true);
            if (unlockAudioSource != null && unlockAudioSource.clip != null)
            {
                unlockAudioSource.Play();
            }
            SimpleJuice.SpawnBurst(transform.position + Vector3.up * 1.5f, Palette.PortalOpen, 24, 6f, 0.22f);
        }

        private void SetPortalVisual(bool open)
        {
            _isOpen = open;
            if (portalCoreRenderer != null)
            {
                Material mat = open ? openMaterial : lockedMaterial;
                if (mat != null) portalCoreRenderer.sharedMaterial = mat;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            if (GameManager.Instance != null)
            {
                if (_isOpen)
                {
                    SimpleJuice.SpawnBurst(transform.position + Vector3.up * 1.5f, Palette.RelicGold, 28, 7f, 0.22f);
                }
                GameManager.Instance.OnReachFinish(nextSceneBuildIndex, isFinalLevel);
            }
        }
    }
}
