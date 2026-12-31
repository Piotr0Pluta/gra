using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

namespace Game.Collectibles
{
    public class Coin : MonoBehaviour
    {
        [SerializeField]
        private Transform cachedTransform;

        private int lane;
        private bool activeInRegistry;

        public int Lane => lane;

        public Transform Transform => cachedTransform;

        void Awake()
        {
            cachedTransform = transform;
        }

        public void Initialize(int laneIndex)
        {
            lane = laneIndex;
        }

        public void Spin(float degPerSecond, float deltaTime)
        {
            if (cachedTransform != null)
            {
                cachedTransform.Rotate(Vector3.up, degPerSecond * deltaTime, Space.Self);
            }
        }

        public void OnSpawned()
        {
            if (!activeInRegistry)
            {
                activeInRegistry = true;
                CoinRegistry.Add(this);
            }
        }

        public void OnDespawned()
        {
            if (activeInRegistry)
            {
                activeInRegistry = false;
                CoinRegistry.Remove(this);
            }
        }
    }
}