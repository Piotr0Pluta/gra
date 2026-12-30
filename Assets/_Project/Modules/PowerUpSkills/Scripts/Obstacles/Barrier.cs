using UnityEngine;

namespace Game.Obstacles
{
    /// <summary>
    /// Component on barrier prefab root. Caches Transform, BoxCollider,
    /// provides collision data and return-to-pool mechanism.
    /// </summary>
    public class Barrier : MonoBehaviour
    {
        private Transform _transform;
        private BoxCollider _boxCollider;
        private System.Action<Barrier> _returnCallback;

        public Transform Transform => _transform;
        public BoxCollider BoxCollider => _boxCollider;

        /// <summary>
        /// Collision center in world space (position + collider center).
        /// </summary>
        public Vector3 ColliderCenter => _transform.position + _boxCollider.center;

        /// <summary>
        /// Collision size (collider size, root has scale 1).
        /// </summary>
        public Vector3 ColliderSize => _boxCollider.size;

        /// <summary>
        /// Sets return callback. Called once by spawner when creating barrier.
        /// </summary>
        public void Initialize(System.Action<Barrier> returnCallback)
        {
            _returnCallback = returnCallback;
        }

        /// <summary>
        /// Returns barrier to spawner pool.
        /// </summary>
        public void Release()
        {
            _returnCallback?.Invoke(this);
        }

        private void Awake()
        {
            _transform = transform;
            _boxCollider = GetComponent<BoxCollider>();
        }
    }
}