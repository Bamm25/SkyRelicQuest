using System.Collections;
using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Handles enemy/hazard collisions, sea-fall respawn, knockback, damage SFX,
    /// and invulnerability feedback (Modul 2 Latihan & Tugas Kreativitas).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private AudioSource damageSound;
        [SerializeField] private float fallThresholdY = -3.5f;
        [SerializeField] private float invulnerableDuration = 1.15f;
        [SerializeField] private float knockbackForce = 6.5f;
        [SerializeField] private Renderer[] blinkRenderers;

        private Rigidbody _rb;
        private Vector3 _respawnPoint;
        private float _invulnTimer;
        private Coroutine _blinkRoutine;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _respawnPoint = transform.position;
            if (blinkRenderers == null || blinkRenderers.Length == 0)
            {
                blinkRenderers = GetComponentsInChildren<Renderer>();
            }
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
            if (damageSound != null && AudioManager.Instance != null)
            {
                damageSound.volume = AudioManager.Instance.EffectiveSfxVolume;
            }
        }

        public void SetRespawnPoint(Vector3 pos)
        {
            _respawnPoint = pos;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
            {
                return;
            }

            if (_invulnTimer > 0f)
            {
                _invulnTimer -= Time.deltaTime;
            }

            if (transform.position.y < fallThresholdY)
            {
                HandleSeaFall();
            }
        }

        private void HandleSeaFall()
        {
            PlayHitSfx();
            SimpleJuice.SpawnBurst(transform.position + Vector3.up * 0.5f, Palette.WaterDay, 16, 5f, 0.2f);
            _rb.linearVelocity = Vector3.zero;
            transform.position = _respawnPoint + Vector3.up * 0.6f;
            _invulnTimer = invulnerableDuration;
            StartBlink();
            GameManager.Instance?.ApplyDamage(1, 20);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.CompareTag("Enemy") || collision.collider.CompareTag("Hazard"))
            {
                Vector3 away = transform.position - collision.collider.transform.position;
                away.y = 0f;
                if (away.sqrMagnitude < 0.01f) away = -transform.forward;
                TakeHit(away.normalized);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Enemy") || other.CompareTag("Hazard"))
            {
                Vector3 away = transform.position - other.transform.position;
                away.y = 0f;
                if (away.sqrMagnitude < 0.01f) away = -transform.forward;
                TakeHit(away.normalized);
            }
        }

        private void TakeHit(Vector3 knockDir)
        {
            if (_invulnTimer > 0f) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            _invulnTimer = invulnerableDuration;
            PlayHitSfx();
            SimpleJuice.SpawnBurst(transform.position + Vector3.up * 0.8f, Palette.EnemyPrimary, 16, 5.5f, 0.18f);

            _rb.linearVelocity = new Vector3(0f, 3.8f, 0f);
            _rb.AddForce(knockDir * knockbackForce, ForceMode.VelocityChange);

            StartBlink();
            GameManager.Instance?.ApplyDamage(1, 25);
        }

        private void PlayHitSfx()
        {
            if (damageSound != null && damageSound.clip != null)
            {
                damageSound.pitch = Random.Range(0.92f, 1.05f);
                damageSound.Play();
            }
        }

        private void StartBlink()
        {
            if (_blinkRoutine != null) StopCoroutine(_blinkRoutine);
            _blinkRoutine = StartCoroutine(BlinkRoutine());
        }

        private IEnumerator BlinkRoutine()
        {
            float elapsed = 0f;
            bool visible = true;
            while (elapsed < invulnerableDuration)
            {
                visible = !visible;
                SetRenderersVisible(visible);
                yield return new WaitForSeconds(0.1f);
                elapsed += 0.1f;
            }
            SetRenderersVisible(true);
            _blinkRoutine = null;
        }

        private void SetRenderersVisible(bool visible)
        {
            if (blinkRenderers == null) return;
            for (int i = 0; i < blinkRenderers.Length; i++)
            {
                if (blinkRenderers[i] != null) blinkRenderers[i].enabled = visible;
            }
        }
    }
}
