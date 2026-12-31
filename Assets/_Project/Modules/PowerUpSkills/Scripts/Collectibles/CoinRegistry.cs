using System.Collections.Generic;
using UnityEngine;

namespace Game.Collectibles
{
    /// <summary>
    /// Static registry of active coins (instead of GameObject.FindGameObjectsWithTag).
    /// Remove() uses swap-remove method.
    /// </summary>
    public static class CoinRegistry
    {
        private static readonly List<Coin> _active = new List<Coin>(64);

        public static List<Coin> Active => _active;

        public static void Add(Coin coin)
        {
            _active.Add(coin);
        }

        /// <summary>
        /// Removes coin from registry (swap-remove). Returns false if coin was not in registry.
        /// </summary>
        public static bool Remove(Coin coin)
        {
            int index = _active.IndexOf(coin);
            if (index < 0)
            {
                return false;
            }

            int lastIndex = _active.Count - 1;
            _active[index] = _active[lastIndex];
            _active.RemoveAt(lastIndex);
            return true;
        }

        public static void Clear()
        {
            _active.Clear();
        }

        // Enter Play Mode without domain reload: static list would retain references from previous session.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic()
        {
            Clear();
        }
    }
}