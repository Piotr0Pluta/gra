using UnityEngine;

namespace Game.Obstacles
{
    /// <summary>
    /// Component on stone prefab root. Caches Transform, BoxCollider, and child Model,
    /// provides collision data and return-to-pool mechanism.
    /// </summary>
    public class Stone : MonoBehaviour
    {
        [SerializeField]
        private int _variantIndex;
        private int _points;

        private Transform _transform;
        private Transform _model;
        private BoxCollider _boxCollider;
        private System.Action<Stone> _returnCallback;

        public Transform Transform => _transform;
        public Transform Model => _model;
        public BoxCollider BoxCollider => _boxCollider;
        public int VariantIndex => _variantIndex;
        public int Points => _points;

        /// <summary>
        /// Collision center in world space (position + collider center).
        /// </summary>
        public Vector3 ColliderCenter => _transform.position + _boxCollider.center;

        /// <summary>
        /// Collision size (collider size, root has scale 1).
        /// </summary>
        public Vector3 ColliderSize => _boxCollider.size;

        /// <summary>
        /// Sets variant index, points, and return callback. Called once by spawner when creating stone.
        /// </summary>
        public void Initialize(int variantIndex, int points, System.Action<Stone> returnCallback)
        {
            _variantIndex = variantIndex;
            _points = points;
            _returnCallback = returnCallback;
        }

        /// <summary>
        /// Returns stone to spawner pool.
        /// </summary>
        public void Release()
        {
            _returnCallback?.Invoke(this);
        }

        private void Awake()
        {
            _transform = transform;
            _model = _transform.Find("Model");
            _boxCollider = GetComponent<BoxCollider>();
        }
    }
}
