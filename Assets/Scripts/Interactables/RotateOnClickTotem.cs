using UnityEngine;
using UnityEngine.InputSystem;

namespace SkyRelicQuest
{
    /// <summary>
    /// Interactive imported 3D model (Modul 1 Percobaan 3 + Modul 4 Latihan 3):
    /// Left-clicking rotates around Y; Right-clicking rotates around X.
    /// Rotating past 90 degrees activates the ancient Totem, swaps its material,
    /// triggers Audio/VFX feedback, awards bonus score, and reveals an optional bonus object.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class RotateOnClickTotem : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 120f;
        [SerializeField] private float activationDegrees = 90f;
        [SerializeField] private int bonusPoints = 150;
        [SerializeField] private Material activeMaterial;
        [SerializeField] private AudioSource clickAudioSource;
        [SerializeField] private GameObject optionalRevealedBridge;

        private Renderer _renderer;
        private float _accumulatedRotation;
        private float _clickSoundCooldown;
        private bool _isDraggingY;
        private bool _isDraggingX;
        private bool _isActivated;

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
            if (optionalRevealedBridge != null)
            {
                optionalRevealedBridge.SetActive(false);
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
            if (clickAudioSource != null && AudioManager.Instance != null)
            {
                clickAudioSource.volume = AudioManager.Instance.EffectiveSfxVolume;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            var mouse = Mouse.current;
            if (mouse == null) return;

            if (_clickSoundCooldown > 0f) _clickSoundCooldown -= Time.deltaTime;

            if (mouse.leftButton.wasPressedThisFrame && IsPointerOverTotem(mouse.position.ReadValue()))
            {
                _isDraggingY = true;
                NotifyPlayerInteract();
            }
            if (mouse.rightButton.wasPressedThisFrame && IsPointerOverTotem(mouse.position.ReadValue()))
            {
                _isDraggingX = true;
                NotifyPlayerInteract();
            }

            if (!mouse.leftButton.isPressed) _isDraggingY = false;
            if (!mouse.rightButton.isPressed) _isDraggingX = false;

            float deltaDeg = 0f;
            if (_isDraggingY)
            {
                deltaDeg = rotationSpeed * Time.deltaTime;
                transform.Rotate(Vector3.up * deltaDeg, Space.World);
            }
            else if (_isDraggingX)
            {
                deltaDeg = rotationSpeed * Time.deltaTime;
                transform.Rotate(Vector3.left * deltaDeg, Space.Self);
            }

            if (deltaDeg > 0f)
            {
                _accumulatedRotation += deltaDeg;
                if (_clickSoundCooldown <= 0f && clickAudioSource != null && clickAudioSource.clip != null)
                {
                    clickAudioSource.pitch = Random.Range(0.92f, 1.08f);
                    clickAudioSource.Play();
                    _clickSoundCooldown = 0.14f;
                }

                if (!_isActivated && _accumulatedRotation >= activationDegrees)
                {
                    ActivateTotem();
                }
            }
        }

        public void ActivateTotem()
        {
            if (_isActivated) return;
            _isActivated = true;

            if (_renderer != null && activeMaterial != null)
            {
                _renderer.sharedMaterial = activeMaterial;
            }

            if (optionalRevealedBridge != null)
            {
                optionalRevealedBridge.SetActive(true);
                SimpleJuice.SpawnBurst(optionalRevealedBridge.transform.position, Palette.TotemActive, 18, 4.8f, 0.2f);
            }

            SimpleJuice.SpawnBurst(transform.position + Vector3.up * 1.3f, Palette.TotemActive, 20, 5.5f, 0.2f);
            AudioManager.Instance?.PlayPortalUnlock();
            GameManager.Instance?.AddBonusScore(bonusPoints, $"Ancient Totem Aligned! +{bonusPoints}");
        }

        private bool IsPointerOverTotem(Vector2 screenPos)
        {
            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null) return false;

            Ray ray = cam.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 80f))
            {
                return hit.collider.transform == transform || hit.collider.transform.IsChildOf(transform);
            }
            return false;
        }

        private static void NotifyPlayerInteract()
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                var pm = player.GetComponent<PlayerMovement>();
                pm?.TriggerInteract();
            }
        }
    }
}
