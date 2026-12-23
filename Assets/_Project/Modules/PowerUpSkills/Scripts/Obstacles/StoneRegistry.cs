using System.Collections.Generic;
using UnityEngine;

namespace Game.Obstacles
{
    /// <summary>
    /// Static registry of active stones (instead of GameObject.FindGameObjectsWithTag).
    /// Remove() uses swap-remove method.
    /// </summary>
    public static class StoneRegistry
    {
        private static readonly List<Stone> _active = new List<Stone>(32);

        public static List<Stone> Active => _active;

        public static void Add(Stone stone)
        {
            _active.Add(stone);
        }

        /// <summary>
        /// Removes stone from registry (swap-remove). Returns false if stone was not in registry.
        /// </summary>
        public static bool Remove(Stone stone)
        {
            int index = _active.IndexOf(stone);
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
