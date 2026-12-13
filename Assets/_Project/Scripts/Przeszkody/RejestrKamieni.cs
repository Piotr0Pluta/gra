using System.Collections.Generic;
using UnityEngine;

namespace Game.Przeszkody
{
    /// <summary>
    /// Statyczny rejestr aktywnych kamieni (zamiast GameObject.FindGameObjectsWithTag).
    /// Usun() działa metodą swap-remove.
    /// </summary>
    public static class RejestrKamieni
    {
        private static readonly List<Kamien> _aktywne = new List<Kamien>(32);

        public static List<Kamien> Aktywne => _aktywne;

        public static void Dodaj(Kamien kamien)
        {
            _aktywne.Add(kamien);
        }

        /// <summary>
        /// Usuwa kamień z rejestru (swap-remove). Zwraca false, jeśli kamienia nie było w rejestrze.
        /// </summary>
        public static bool Usun(Kamien kamien)
        {
            int index = _aktywne.IndexOf(kamien);
            if (index < 0)
            {
                return false;
            }

            int lastIndex = _aktywne.Count - 1;
            _aktywne[index] = _aktywne[lastIndex];
            _aktywne.RemoveAt(lastIndex);
            return true;
        }

        public static void Wyczysc()
        {
            _aktywne.Clear();
        }

        // Enter Play Mode bez domain reload: statyczna lista zachowałaby referencje z poprzedniej sesji.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatyczny()
        {
            Wyczysc();
        }
    }
}
