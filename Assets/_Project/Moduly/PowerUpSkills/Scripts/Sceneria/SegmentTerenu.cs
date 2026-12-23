using UnityEngine;
using Game.Sceneria;

// Segment terenu – MonoBehaviour na prefabie, brak Update
namespace Game.Sceneria
{
    public class SegmentTerenu : MonoBehaviour
    {
        private const string NazwaKontenaraPunktow = "PunktySadzenia";

        [SerializeField]
        private Transform[] punktySadzenia;

        private Transform cachedTransform;

        public Transform[] PunktySadzenia => punktySadzenia ??= ZbudujPunktySadzenia();

        public Transform CachedTransform => cachedTransform ??= transform;

        public int IndeksWariantu { get; set; }

        void Awake()
        {
            cachedTransform = transform;
            punktySadzenia = OczyscPunkty(punktySadzenia);

            // Tablica przypisana w edytorze ma pierwszeństwo, w przeciwnym razie budujemy ją z potomków kontenera.
            if (punktySadzenia.Length == 0)
            {
                punktySadzenia = ZbudujPunktySadzenia();
            }
        }

        // Usuwa puste elementy (brakujące referencje), żeby spawner nie trafiał na null w pętli.
        private static Transform[] OczyscPunkty(Transform[] zrodlo)
        {
            if (zrodlo == null || zrodlo.Length == 0)
            {
                return System.Array.Empty<Transform>();
            }

            int poprawne = 0;
            for (int i = 0; i < zrodlo.Length; i++)
            {
                if (zrodlo[i] != null)
                {
                    poprawne++;
                }
            }

            if (poprawne == zrodlo.Length)
            {
                return zrodlo;
            }

            Transform[] wynik = new Transform[poprawne];
            int indeks = 0;
            for (int i = 0; i < zrodlo.Length; i++)
            {
                if (zrodlo[i] != null)
                {
                    wynik[indeks++] = zrodlo[i];
                }
            }
            return wynik;
        }

        // Wywoływane tylko w Awake (lub jednorazowo przy braku tablicy), nie w pętli gry.
        private Transform[] ZbudujPunktySadzenia()
        {
            Transform kontener = transform.Find(NazwaKontenaraPunktow);
            if (kontener == null)
            {
                return System.Array.Empty<Transform>();
            }

            // GetComponentsInChildren zwraca najpierw sam kontener, pomijamy go.
            Transform[] wszystkie = kontener.GetComponentsInChildren<Transform>();
            if (wszystkie.Length <= 1)
            {
                return System.Array.Empty<Transform>();
            }

            Transform[] punkty = new Transform[wszystkie.Length - 1];
            System.Array.Copy(wszystkie, 1, punkty, 0, punkty.Length);
            return punkty;
        }
    }
}
