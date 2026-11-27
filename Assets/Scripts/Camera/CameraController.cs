using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SkyRelicQuest
{
    public enum CameraViewMode
    {
        OrbitFollow,
        AutoFollow,
        StaticOverview
    }

    /// <summary>
    /// Multi-mode 3D Camera Controller (Modul 3 Percobaan 1-3 & Latihan):
    /// 1) OrbitFollow: smooth SmoothDamp follow + mouse orbit + scroll zoom
    /// 2) AutoFollow: smooth follow behind player with Lerp/SmoothDamp
    /// 3) StaticOverview: fixed wide-angle island observer camera
    /// Press 'C' to cycle camera modes; supports slow showcase orbit on MainMenu.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Target & Orbit")]
        [SerializeField] private Transform player;
        [SerializeField] private float mouseSensitivity = 0.25f;
        [SerializeField] private float distanceFromPlayer = 7.5f;
        [SerializeField] private float minDistance = 4.0f;
        [SerializeField] private float maxDistance = 15.0f;
        [SerializeField] private float heightOffset = 1.4f;
        [SerializeField] private float followSmoothTime = 0.12f;

        [Header("Modes")]
        [SerializeField] private CameraViewMode currentMode = CameraViewMode.OrbitFollow;
        [SerializeField] private Vector3 staticOverviewPosition = new Vector3(0f, 16f, -18f);
        [SerializeField] private Vector3 staticOverviewEuler = new Vector3(38f, 0f, 0f);

        [Header("MainMenu Showcase")]
        [SerializeField] private bool titleOrbitMode;
        [SerializeField] private Vector3 titleFocusPoint = Vector3.zero;
        [SerializeField] private float titleOrbitSpeed = 5f;
        [SerializeField] private float titleOrbitDistance = 12f;
        [SerializeField] private float titleOrbitHeight = 5.5f;

        public CameraViewMode CurrentMode => currentMode;
        public event Action<CameraViewMode> OnModeChanged;

        private float _yaw = 15f;
        private float _pitch = 24f;
        private float _titleAngle;
        private Vector3 _followVelocity;
        private bool _cursorLockedLook;

        private void Start()
        {
            if (titleOrbitMode)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            OnModeChanged?.Invoke(currentMode);
        }

        public void SetTitleOrbitMode(bool enabled)
        {
            titleOrbitMode = enabled;
        }

        private void Update()
        {
            if (titleOrbitMode) return;
            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing) return;

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.cKey.wasPressedThisFrame)
                {
                    CycleMode();
                }

                if (kb.tabKey.wasPressedThisFrame && currentMode == CameraViewMode.OrbitFollow)
                {
                    _cursorLockedLook = !_cursorLockedLook;
                    Cursor.lockState = _cursorLockedLook ? CursorLockMode.Locked : CursorLockMode.None;
                    Cursor.visible = !_cursorLockedLook;
                }
            }

            var mouse = Mouse.current;
            if (mouse != null)
            {
                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f && currentMode != CameraViewMode.StaticOverview)
                {
                    distanceFromPlayer = Mathf.Clamp(
                        distanceFromPlayer - Mathf.Sign(scroll) * 0.9f,
                        minDistance,
                        maxDistance
                    );
                }

                if (currentMode == CameraViewMode.OrbitFollow && (_cursorLockedLook || mouse.rightButton.isPressed))
                {
                    Vector2 delta = mouse.delta.ReadValue();
                    _yaw += delta.x * mouseSensitivity;
                    _pitch = Mathf.Clamp(_pitch - delta.y * mouseSensitivity, 10f, 68f);
                }
            }
        }

        private void LateUpdate()
        {
            if (titleOrbitMode)
            {
                _titleAngle += titleOrbitSpeed * Time.unscaledDeltaTime;
                float rad = _titleAngle * Mathf.Deg2Rad;
                Vector3 pos = titleFocusPoint + new Vector3(
                    Mathf.Sin(rad) * titleOrbitDistance,
                    titleOrbitHeight,
                    -Mathf.Cos(rad) * titleOrbitDistance
                );
                transform.position = pos;
                transform.LookAt(titleFocusPoint + Vector3.up * 1.1f);
                return;
            }

            if (currentMode == CameraViewMode.StaticOverview)
            {
                transform.position = Vector3.SmoothDamp(transform.position, staticOverviewPosition, ref _followVelocity, 0.25f);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(staticOverviewEuler), Time.deltaTime * 6f);
                return;
            }

            if (player == null) return;

            Vector3 pivot = player.position + Vector3.up * heightOffset;

            if (currentMode == CameraViewMode.AutoFollow)
            {
                Quaternion autoRot = Quaternion.Euler(26f, 0f, 0f);
                Vector3 desired = pivot + autoRot * (Vector3.back * distanceFromPlayer);
                transform.position = Vector3.SmoothDamp(transform.position, desired, ref _followVelocity, followSmoothTime);
                transform.LookAt(pivot);
                return;
            }

            // OrbitFollow
            Quaternion orbitRot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 targetPos = pivot + orbitRot * (Vector3.back * distanceFromPlayer);
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref _followVelocity, followSmoothTime);
            transform.LookAt(pivot);
        }

        public void CycleMode()
        {
            currentMode = (CameraViewMode)(((int)currentMode + 1) % 3);
            if (currentMode != CameraViewMode.OrbitFollow && _cursorLockedLook)
            {
                _cursorLockedLook = false;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            OnModeChanged?.Invoke(currentMode);

            string label = currentMode switch
            {
                CameraViewMode.OrbitFollow => "Camera: Orbit Follow (Right-Drag + Scroll)",
                CameraViewMode.AutoFollow => "Camera: Smooth Auto-Follow",
                CameraViewMode.StaticOverview => "Camera: Static Island Overview",
                _ => "Camera"
            };
            GameManager.Instance?.ShowBanner(label, Palette.UiTextLight);
        }
    }
}
