using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Scrolls water texture UVs across the sky ocean to keep the world alive.
    /// </summary>
    public class SeaWaveAnimator : MonoBehaviour
    {
        [SerializeField] private Vector2 scrollSpeed = new Vector2(0.035f, 0.022f);

        private Renderer _renderer;
        private Material _materialInstance;
        private Vector2 _offset;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            if (_renderer != null)
            {
                _materialInstance = _renderer.material;
            }
        }

        private void Update()
        {
            if (_materialInstance == null) return;
            _offset += scrollSpeed * Time.deltaTime;
            _offset.x %= 1f;
            _offset.y %= 1f;
            if (_materialInstance.HasProperty("_BaseMap"))
            {
                _materialInstance.SetTextureOffset("_BaseMap", _offset);
            }
        }
    }
}
