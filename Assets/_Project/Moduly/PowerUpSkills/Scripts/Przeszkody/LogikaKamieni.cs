using UnityEngine;

namespace Game.Przeszkody
{
    /// <summary>
    /// Czysta logika do wyboru wariantów, obliczania pozycji spawnu i limitów.
    /// Zgodnie z zasadą zero GC Alloc: bez alokacji, bez API Unity poza Mathf.
    /// </summary>
    public static class LogikaKamieni
    {
        /// <summary>
        /// Wybiera indeks wariantu na podstawie losu z zakresu [0, 1) i sumy wag kumulatywnych.
        /// Zakłada, że ostatni element sumyWag jest 1.0.
        /// </summary>
        public static int WybierzWariant(float los01, float[] sumyWag)
        {
            for (int i = 0; i < sumyWag.Length; i++)
            {
                if (los01 < sumyWag[i])
                {
                    return i;
                }
            }
            return sumyWag.Length - 1;
        }

        /// <summary>
        /// Oblicza y pivota kamienia, który powinien leżeć na spodzie (pivot na spodzie).
        /// WysokoscNawierzchni to y wierzchu drogi, więc pivot = wysokoscNawierzchni.
        /// </summary>
        public static float WysokoscSpawnu(float wysokoscNawierzchni)
        {
            return wysokoscNawierzchni;
        }

        /// <summary>
        /// Daje maksymalny zakres X, w którym kamień nie wystaje poza drogę.
        /// Formula: polowaSzerokosciDrogi - polowaSzerokosciKamieniaX
        /// </summary>
        public static float LimitX(float polowaSzerokosciDrogi, float szerokoscKamieniaX)
        {
            return Mathf.Max(0f, polowaSzerokosciDrogi - (szerokoscKamieniaX * 0.5f));
        }
    }
}