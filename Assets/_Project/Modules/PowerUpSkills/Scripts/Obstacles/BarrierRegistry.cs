using System.Collections.Generic;
using UnityEngine;

namespace Game.Obstacles
{
    /// <summary>
    /// Static registry of active barriers (instead of GameObject.FindGameObjectsWithTag).
    /// Remove() uses swap-remove method.
    /// </summary>
    public static class BarrierRegistry
    {
        private static readonly List<Barrier> _active = new List<Barrier>(32);

        public static List<Barrier> Active => _active;

        public static void Add(Barrier barrier)
        {
            _active.Add(barrier);
        }

        /// <summary>
        /// Removes barrier from registry (swap-remove). Returns false if barrier was not in registry.
        /// </summary>
        public static bool Remove(Barrier barrier)
        {
            int index = _active.IndexOf(barrier);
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