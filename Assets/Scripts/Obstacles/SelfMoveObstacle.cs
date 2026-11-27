using UnityEngine;

namespace SkyRelicQuest
{
    public enum AutoMovePattern
    {
        PingPong,
        Circular,
        ZigZagBounded
    }

    /// <summary>
    /// Implements Modul 1 Percobaan 4 automated NPC/obstacle motion patterns:
    /// 1) PingPong (back-and-forth)
    /// 2) Circular (Cos/Sin orbit)
    /// 3) ZigZagBounded (Sin lateral sway + forward/back bounce at boundaries)
    /// </summary>
    public class SelfMoveObstacle : MonoBehaviour
    {
        [Header("Pattern")]
        [SerializeField] private AutoMovePattern pattern = AutoMovePattern.PingPong;
        [SerializeField] private float speed = 2.6f;
        [SerializeField] private float distance = 5.0f;
        [SerializeField] private float radius = 3.0f;
        [SerializeField] private float zigZagAmplitude = 2.0f;
        [SerializeField] private float zigZagFrequency = 3.2f;
        [SerializeField] private Vector3 moveAxis = Vector3.right;
        [SerializeField] private bool faceMovementDirection = true;

        private Vector3 _startPosition;
        private float _progress;
        private float _direction = 1f;

        private void Start()
        {
            _startPosition = transform.position;
            if (moveAxis.sqrMagnitude < 0.0001f) moveAxis = Vector3.right;
            moveAxis.Normalize();
        }

        private void Update()
        {
            Vector3 previousPos = transform.position;
            Vector3 nextPos = _startPosition;

            switch (pattern)
            {
                case AutoMovePattern.PingPong:
                {
                    float offset = Mathf.PingPong(Time.time * speed, distance);
                    nextPos = _startPosition + moveAxis * offset;
                    break;
                }
                case AutoMovePattern.Circular:
                {
                    float angle = Time.time * speed;
                    float x = Mathf.Cos(angle) * radius;
                    float z = Mathf.Sin(angle) * radius;
                    nextPos = _startPosition + new Vector3(x, 0f, z);
                    break;
                }
                case AutoMovePattern.ZigZagBounded:
                {
                    _progress += _direction * speed * Time.deltaTime;
                    if (_progress >= distance)
                    {
                        _progress = distance;
                        _direction = -1f;
                    }
                    else if (_progress <= 0f)
                    {
                        _progress = 0f;
                        _direction = 1f;
                    }

                    Vector3 lateralAxis = Vector3.Cross(Vector3.up, moveAxis).normalized;
                    if (lateralAxis.sqrMagnitude < 0.001f) lateralAxis = Vector3.right;
                    float sway = Mathf.Sin(Time.time * zigZagFrequency) * zigZagAmplitude;
                    nextPos = _startPosition + moveAxis * _progress + lateralAxis * sway;
                    break;
                }
            }

            transform.position = nextPos;

            if (faceMovementDirection)
            {
                Vector3 delta = nextPos - previousPos;
                delta.y = 0f;
                if (delta.sqrMagnitude > 0.00001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(delta.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
                }
            }
        }
    }
}
