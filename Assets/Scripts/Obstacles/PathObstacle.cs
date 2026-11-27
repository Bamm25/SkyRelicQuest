using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Waypoint-based Path Obstacle / Moving Platform (Modul 3 Path Obstacle).
    /// Supports multi-point paths and carries the Player smoothly without slipping.
    /// </summary>
    public class PathObstacle : MonoBehaviour
    {
        [SerializeField] private Vector3[] localWaypoints =
        {
            Vector3.zero,
            new Vector3(0f, 0f, 6f)
        };
        [SerializeField] private float speed = 2.8f;
        [SerializeField] private float waitDuration = 0.4f;
        [SerializeField] private bool pingPong = true;
        [SerializeField] private bool carryPlayer = true;

        private Vector3 _origin;
        private int _currentIndex;
        private int _stepDir = 1;
        private float _waitTimer;
        private Vector3 _frameVelocity;

        private void Start()
        {
            _origin = transform.position;
            if (localWaypoints == null || localWaypoints.Length == 0)
            {
                localWaypoints = new[] { Vector3.zero };
            }
            transform.position = _origin + localWaypoints[0];
        }

        private void FixedUpdate()
        {
            if (localWaypoints.Length < 2)
            {
                _frameVelocity = Vector3.zero;
                return;
            }

            if (_waitTimer > 0f)
            {
                _waitTimer -= Time.fixedDeltaTime;
                _frameVelocity = Vector3.zero;
                return;
            }

            Vector3 prevPos = transform.position;
            Vector3 targetPos = _origin + localWaypoints[_currentIndex];
            Vector3 nextPos = Vector3.MoveTowards(prevPos, targetPos, speed * Time.fixedDeltaTime);
            transform.position = nextPos;

            _frameVelocity = (nextPos - prevPos) / Mathf.Max(Time.fixedDeltaTime, 0.0001f);

            if ((nextPos - targetPos).sqrMagnitude < 0.0004f)
            {
                _waitTimer = waitDuration;
                AdvanceWaypoint();
            }
        }

        private void AdvanceWaypoint()
        {
            if (pingPong)
            {
                if (_currentIndex >= localWaypoints.Length - 1) _stepDir = -1;
                else if (_currentIndex <= 0) _stepDir = 1;
                _currentIndex += _stepDir;
            }
            else
            {
                _currentIndex = (_currentIndex + 1) % localWaypoints.Length;
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            if (!carryPlayer) return;
            if (collision.collider.CompareTag("Player"))
            {
                var pm = collision.collider.GetComponent<PlayerMovement>();
                if (pm != null) pm.SetPlatformVelocity(_frameVelocity);
            }
        }
    }
}
