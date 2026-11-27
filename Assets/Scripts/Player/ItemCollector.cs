using System.Collections.Generic;
using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Collectible detector (Modul 2 Percobaan 2): uses OnTriggerEnter against tag "Coin",
    /// plays collection AudioSource, spawns particle burst, pops collector scale, and updates GameManager.
    /// </summary>
    public class ItemCollector : MonoBehaviour
    {
        [SerializeField] private AudioSource collectionSound;
        [SerializeField] private Transform scalePopTarget;
        [SerializeField] private int pointsPerRelic = 100;

        private readonly HashSet<GameObject> _collectedObjects = new HashSet<GameObject>();
        private Vector3 _popBaseline = Vector3.one;
        private Coroutine _popRoutine;

        private void Awake()
        {
            if (scalePopTarget == null) scalePopTarget = transform;
            _popBaseline = scalePopTarget.localScale;
        }

        private void Start()
        {
            RefreshAudioVolume();
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.OnVolumeChanged += RefreshAudioVolume;
            }
        }

        private void OnDestroy()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.OnVolumeChanged -= RefreshAudioVolume;
            }
        }

        private void RefreshAudioVolume()
        {
            if (collectionSound != null && AudioManager.Instance != null)
            {
                collectionSound.volume = AudioManager.Instance.EffectiveSfxVolume;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Coin")) return;

            if (!_collectedObjects.Add(other.gameObject)) return;

            if (collectionSound != null && collectionSound.clip != null)
            {
                collectionSound.pitch = Random.Range(0.95f, 1.07f);
                collectionSound.Play();
            }

            SimpleJuice.SpawnBurst(other.transform.position, Palette.RelicGold, 16, 5.2f, 0.18f);

            if (scalePopTarget != null)
            {
                if (_popRoutine != null) StopCoroutine(_popRoutine);
                _popRoutine = StartCoroutine(SimpleJuice.PunchScale(scalePopTarget, _popBaseline, 1.22f, 0.16f));
            }

            Destroy(other.gameObject);
            GameManager.Instance?.AddRelic(pointsPerRelic);
        }
    }
}
