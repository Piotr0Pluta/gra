using Game.Obstacles;
using UnityEngine;

namespace Game.Bonuses
{
    public class HatProjectile : MonoBehaviour
    {
        [SerializeField]
        private Transform cachedTransform;

        private Vector3 startPos;
        private Vector3 velocity;
        private float elapsed;
        private bool active;
        private Stone target;

        public bool Active => active;

        public Transform Transform => cachedTransform;

        public float Elapsed => elapsed;
        public Vector3 Velocity => velocity;

        // Stone the hat homes toward. Null means a flat throw without aiming.
        public Stone Target => target;

        void Awake()
        {
            cachedTransform = transform;
        }

        public void Launch(Vector3 origin, Vector3 velocityArg)
        {
            startPos = origin;
            velocity = velocityArg;
            elapsed = 0f;
            target = null;
            active = true;
            cachedTransform.SetPositionAndRotation(origin, Quaternion.identity);
            gameObject.SetActive(true);
        }

        public void SetTarget(Stone stone)
        {
            target = stone;
        }

        public void Advance(float dt)
        {
            elapsed += dt;
        }

        public void SetVelocity(Vector3 newVelocity)
        {
            velocity = newVelocity;
        }

        public void Deactivate()
        {
            active = false;
            target = null;
            gameObject.SetActive(false);
        }
    }
}