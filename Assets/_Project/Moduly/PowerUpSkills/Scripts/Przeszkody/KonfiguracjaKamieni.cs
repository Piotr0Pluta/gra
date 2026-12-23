using UnityEngine;

namespace Game.Przeszkody
{
    [System.Serializable]
    public struct WariantKamienia
    {
        public Kamien prefab;
        public float waga;
        public int rozmiarPuli;
        public int punkty;
    }

    /// <summary>
    /// Konfiguracja wariantów kamieni jako ScriptableObject.
    /// </summary>
    [CreateAssetMenu(fileName = "KonfiguracjaKamieni", menuName = "Game/Przeszkody/Konfiguracja Kamieni")]
    public class KonfiguracjaKamieni : ScriptableObject
    {
        public WariantKamienia[] warianty;

        /// <summary>
        /// Wysokość y wierzchu nawierzchni drogi. Pivot kamienia leży na spodzie, więc to jest y spawnu.
        /// </summary>
        public float wysokoscNawierzchni = 0.1f;

        /// <summary>
        /// Połowa szerokości drogi.
        /// </summary>
        public float polowaSzerokosciDrogi = 3f;
    }
}
