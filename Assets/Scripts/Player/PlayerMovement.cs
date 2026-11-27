using UnityEngine;
using UnityEngine.InputSystem;

namespace SkyRelicQuest
{
    /// <summary>
    /// 3D Rigidbody player controller (Modul 1 & Modul 2 + Unity 6 InputSystem & Animator):
    /// supports WASD / Arrow movement, Space jump with coyote time, moving-platform carry,
    /// squash-and-stretch feel, jump/footstep SFX, and Animator parameter driving.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement & Jump")]
        public float moveSpeed = 6.5f;
        public float jumpForce = 7.2f;
        [SerializeField] private float turnSpeed = 12f;
        [SerializeField] private float groundCheckRadius = 0.28f;
        [SerializeField] private float groundCheckOffsetY = 0.08f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.12f;

        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private Transform rigRoot;
        [SerializeField] private AudioSource jumpSound;
        [SerializeField] private AudioSource footstepSound;
        [SerializeField] private ParticleSystem jumpDustParticles;

        private Rigidbody _rb;
        private Collider _selfCollider;
        private Vector3 _rigBaseScale = Vector3.one;
        private Vector3 _platformVelocity;

        private bool _isGrounded;
        private bool _wasGrounded;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private float _stepTimer;
        private float _squashTimer;
        private bool _hasPlatformContact;

        public bool IsGrounded => _isGrounded;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _selfCollider = GetComponent<Collider>();
            _rb.useGravity = true;
            _rb.constraints = RigidbodyConstraints.FreezeRotationX |
                              RigidbodyConstraints.FreezeRotationY |
                              RigidbodyConstraints.FreezeRotationZ;

            if (rigRoot != null)
            {
                _rigBaseScale = rigRoot.localScale;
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
            float vol = AudioManager.Instance != null ? AudioManager.Instance.EffectiveSfxVolume : 1f;
            if (jumpSound != null) jumpSound.volume = vol * 0.85f;
            if (footstepSound != null) footstepSound.volume = vol * 0.45f;
        }

        public void SetPlatformVelocity(Vector3 velocity)
        {
            _platformVelocity = velocity;
            _hasPlatformContact = true;
        }

        public void TriggerInteract()
        {
            if (animator != null)
            {
                animator.SetTrigger("Interact");
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
            {
                return;
            }

            UpdateGroundCheck();

            var kb = Keyboard.current;
            if (kb != null && kb.spaceKey.wasPressedThisFrame)
            {
                _jumpBufferTimer = jumpBufferTime;
            }
            else
            {
                _jumpBufferTimer -= Time.deltaTime;
            }

            Vector2 moveInput = ReadMoveInput(kb);
            Vector3 moveDir = ComputeWorldMoveDirection(moveInput);

            Vector3 targetHorizontal = moveDir * moveSpeed;
            Vector3 currentVel = _rb.linearVelocity;
            _rb.linearVelocity = new Vector3(
                targetHorizontal.x + _platformVelocity.x,
                currentVel.y,
                targetHorizontal.z + _platformVelocity.z
            );

            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
            {
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f;
                Vector3 v = _rb.linearVelocity;
                _rb.linearVelocity = new Vector3(v.x, jumpForce, v.z);

                if (jumpSound != null && jumpSound.clip != null)
                {
                    jumpSound.pitch = Random.Range(0.95f, 1.07f);
                    jumpSound.Play();
                }

                if (jumpDustParticles != null) jumpDustParticles.Play();
                if (animator != null) animator.SetTrigger("Jump");
                TriggerSquash(new Vector3(0.88f, 1.16f, 0.88f));
            }

            if (moveDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            }

            if (_isGrounded && moveDir.sqrMagnitude > 0.05f)
            {
                _stepTimer -= Time.deltaTime;
                if (_stepTimer <= 0f)
                {
                    _stepTimer = 0.34f;
                    if (footstepSound != null && footstepSound.clip != null)
                    {
                        footstepSound.pitch = Random.Range(0.9f, 1.12f);
                        footstepSound.Play();
                    }
                }
            }
            else
            {
                _stepTimer = 0.08f;
            }

            if (!_wasGrounded && _isGrounded)
            {
                TriggerSquash(new Vector3(1.14f, 0.84f, 1.14f));
                if (jumpDustParticles != null) jumpDustParticles.Play();
            }
            _wasGrounded = _isGrounded;

            UpdateRigVisualFeel(moveDir.magnitude);

            if (animator != null)
            {
                animator.SetFloat("Speed", moveDir.magnitude * moveSpeed);
                animator.SetBool("IsGrounded", _isGrounded);
            }
        }

        private void FixedUpdate()
        {
            if (!_hasPlatformContact)
            {
                _platformVelocity = Vector3.zero;
            }
            _hasPlatformContact = false;
        }

        private void UpdateGroundCheck()
        {
            Vector3 checkPos = transform.position + Vector3.up * groundCheckOffsetY;
            Collider[] hits = Physics.OverlapSphere(checkPos, groundCheckRadius, ~0, QueryTriggerInteraction.Ignore);
            bool grounded = false;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider c = hits[i];
                if (c != _selfCollider && !c.transform.IsChildOf(transform))
                {
                    grounded = true;
                    break;
                }
            }

            _isGrounded = grounded;
            if (_isGrounded)
            {
                _coyoteTimer = coyoteTime;
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }
        }

        private static Vector2 ReadMoveInput(Keyboard kb)
        {
            if (kb == null) return Vector2.zero;

            float x = 0f;
            float z = 0f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) z += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) z -= 1f;

            Vector2 v = new Vector2(x, z);
            if (v.sqrMagnitude > 1f) v.Normalize();
            return v;
        }

        private static Vector3 ComputeWorldMoveDirection(Vector2 input)
        {
            if (input.sqrMagnitude < 0.0001f) return Vector3.zero;

            UnityEngine.Camera cam = UnityEngine.Camera.main;
            if (cam == null)
            {
                return new Vector3(input.x, 0f, input.y).normalized;
            }

            Vector3 camForward = cam.transform.forward;
            Vector3 camRight = cam.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;

            if (camForward.sqrMagnitude < 0.001f) camForward = Vector3.forward;
            if (camRight.sqrMagnitude < 0.001f) camRight = Vector3.right;

            camForward.Normalize();
            camRight.Normalize();
            return (camForward * input.y + camRight * input.x).normalized;
        }

        private void TriggerSquash(Vector3 scaleMultiplier)
        {
            if (rigRoot == null) return;
            rigRoot.localScale = Vector3.Scale(_rigBaseScale, scaleMultiplier);
            _squashTimer = 0.14f;
        }

        private void UpdateRigVisualFeel(float moveMag)
        {
            if (rigRoot == null) return;

            if (_squashTimer > 0f)
            {
                _squashTimer -= Time.deltaTime;
            }
            rigRoot.localScale = Vector3.Lerp(rigRoot.localScale, _rigBaseScale, Time.deltaTime * 14f);

            float targetPitch = moveMag * 8f;
            Quaternion targetLocalRot = Quaternion.Euler(targetPitch, 0f, 0f);
            rigRoot.localRotation = Quaternion.Slerp(rigRoot.localRotation, targetLocalRot, Time.deltaTime * 10f);
        }
    }
}
