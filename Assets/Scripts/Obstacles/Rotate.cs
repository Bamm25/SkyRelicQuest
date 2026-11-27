using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Continuous 3D object rotation and gentle bobbing (Modul 2 Percobaan 2).
    /// </summary>
    public class Rotate : MonoBehaviour
    {
        [SerializeField] private float speedX;
        [SerializeField] private float speedY = 0.55f;
        [SerializeField] private float speedZ;
        [SerializeField] private float hoverAmplitude = 0.14f;
        [SerializeField] private float hoverSpeed = 2.2f;

        private Vector3 _baseLocalPos;
        private float _phase;

        private void Start()
        {
            _baseLocalPos = transform.localPosition;
            _phase = (transform.position.x + transform.position.z) * 0.45f;
        }

        private void Update()
        {
            transform.Rotate(
                360f * speedX * Time.deltaTime,
                360f * speedY * Time.deltaTime,
                360f * speedZ * Time.deltaTime,
                Space.Self
            );

            if (hoverAmplitude > 0.0001f)
            {
                float yOffset = Mathf.Sin(Time.time * hoverSpeed + _phase) * hoverAmplitude;
                transform.localPosition = _baseLocalPos + Vector3.up * yOffset;
            }
        }
    }
}
