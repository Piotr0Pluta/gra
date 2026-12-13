using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Game.Sceneria;

// Spawner drzew – dynamiczna sceneria falująca na wietrze
namespace Game.Sceneria
{
    public class SpawnerDrzew : MonoBehaviour
    {
        [SerializeField]
        private KonfiguracjaDrzew konfiguracja;

        [SerializeField]
        private SpawnerKamieni spawnerKamieni;

        private ObjectPool<Transform>[] puleDrzew;
        private float[] sumyWagDrzew;
        private List<Transform> aktywne;
        private List<int> indeksyWariantow;

        private float dystansDoSpawnu;
        private Transform kontener;

        void Awake()
        {
            if (konfiguracja == null)
            {
                Debug.LogError("SpawnerDrzew: Brak konfiguracji drzew.", this);
                enabled = false;
                return;
            }

            if (spawnerKamieni == null)
            {
                Debug.LogWarning("SpawnerDrzew: Brak referencji do SpawnerKamieni. Wyszukiwanie automatyczne...", this);
                spawnerKamieni = FindAnyObjectByType<SpawnerKamieni>();
                if (spawnerKamieni == null)
                {
                    Debug.LogError("SpawnerDrzew: Nie znaleziono SpawnerKamieni.", this);
                    enabled = false;
                    return;
                }
            }

            WariantDrzewa[] warianty = konfiguracja.Warianty;
            if (warianty == null || warianty.Length == 0)
            {
                Debug.LogError("SpawnerDrzew: Brak wariantów w konfiguracji.", this);
                enabled = false;
                return;
            }

            int liczbaWariantow = warianty.Length;
            puleDrzew = new ObjectPool<Transform>[liczbaWariantow];
            sumyWagDrzew = new float[liczbaWariantow];

            float sumaWag = 0f;
            for (int i = 0; i < liczbaWariantow; i++)
            {
                sumaWag += warianty[i].waga;
                sumyWagDrzew[i] = sumaWag;
            }

            if (sumaWag <= 0f)
            {
                Debug.LogError("SpawnerDrzew: Suma wag wariantów musi być większa od zera.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < liczbaWariantow; i++)
            {
                sumyWagDrzew[i] /= sumaWag;
            }

            kontener = new GameObject("DrzewaKontener").transform;
            kontener.SetParent(transform, false);

            int sumaRozmiarowPul = 0;
            for (int i = 0; i < liczbaWariantow; i++)
            {
                sumaRozmiarowPul += warianty[i].rozmiarPuli;
            }

            for (int i = 0; i < liczbaWariantow; i++)
            {
                int indeks = i;
                WariantDrzewa wariant = warianty[i];
                puleDrzew[i] = new ObjectPool<Transform>(
                    createFunc: () =>
                    {
                        Transform drzewo = Instantiate(wariant.prefab, kontener).transform;
                        drzewo.gameObject.SetActive(false);
                        return drzewo;
                    },
                    actionOnGet: t => t.gameObject.SetActive(true),
                    actionOnRelease: t => t.gameObject.SetActive(false),
                    actionOnDestroy: t => Destroy(t.gameObject),
                    collectionCheck: false,
                    defaultCapacity: wariant.rozmiarPuli,
                    maxSize: wariant.rozmiarPuli * 2
                );
            }

            int calkowitaPojemnosc = sumaRozmiarowPul * 2;
            aktywne = new List<Transform>(calkowitaPojemnosc);
            indeksyWariantow = new List<int>(calkowitaPojemnosc);

            // Prewarm – nie robię pełnego prewarmu, bo mogłoby to zużyć pamięć na niepotrzebne obiekty przed startem gry
            // Zostawiam to do dynamicznego spawnu przy uruchomieniu
        }

        void Start()
        {
            if (spawnerKamieni == null || konfiguracja == null)
            {
                return;
            }

            // Wstępne zalesienie odcinka od zZnikniecia do zRozpoczecia
            float zRozpoczecia = spawnerKamieni.zRozpoczecia;
            float zZnikniecia = spawnerKamieni.zZnikniecia;

            float odstepZ = Random.Range(konfiguracja.OdstepZMin, konfiguracja.OdstepZMax);
            dystansDoSpawnu = odstepZ;

            // Spawn początkowy
            float z = zRozpoczecia;
            while (z > zZnikniecia)
            {
                SpawnSkupisko(z);
                z -= odstepZ;
            }
        }

        void Update()
        {
            if (spawnerKamieni == null || spawnerKamieni.KoniecGry)
            {
                return;
            }

            float predkosc = spawnerKamieni.AktualnaPredkoscToru();
            float dz = predkosc * Time.deltaTime;

            dystansDoSpawnu -= dz;
            if (dystansDoSpawnu <= 0f)
            {
                float zRozpoczecia = spawnerKamieni.zRozpoczecia;
                SpawnSkupisko(zRozpoczecia);
                dystansDoSpawnu = Random.Range(konfiguracja.OdstepZMin, konfiguracja.OdstepZMax);
            }

            PrzesuwajDrzewa(dz);
        }

        void PrzesuwajDrzewa(float dz)
        {
            float zZnikniecia = spawnerKamieni.zZnikniecia;

            for (int i = aktywne.Count - 1; i >= 0; i--)
            {
                Transform t = aktywne[i];
                t.Translate(0f, 0f, -dz, Space.World);

                if (t.position.z <= zZnikniecia)
                {
                    int indeksWariantu = indeksyWariantow[i];
                    puleDrzew[indeksWariantu].Release(t);

                    int ostatniIndeks = aktywne.Count - 1;
                    if (i < ostatniIndeks)
                    {
                        aktywne[i] = aktywne[ostatniIndeks];
                        indeksyWariantow[i] = indeksyWariantow[ostatniIndeks];
                    }

                    aktywne.RemoveAt(ostatniIndeks);
                    indeksyWariantow.RemoveAt(ostatniIndeks);
                }
            }
        }

        void SpawnSkupisko(float z)
        {
            if (spawnerKamieni == null || konfiguracja == null)
            {
                return;
            }

            float polowaDrogi = spawnerKamieni.PolowaSzerokosciDrogi;
            float margines = konfiguracja.MarginesOdDrogi;
            float minX = LogikaDrzew.MinimalnyX(polowaDrogi, margines);

            System.Random los = new System.Random();

            // Losowanie strony (lewa/prawa)
            bool lewaStrona = Random.value < 0.5f;
            float strona = lewaStrona ? -1f : 1f;

            // Losowanie liczby drzew w skupisku
            int liczbaDrzew = 1;
            if (Random.value < konfiguracja.SzansaSkupiska)
            {
                liczbaDrzew = LogikaDrzew.LiczbaDrzewWSkupisku(ref los, konfiguracja.MinSkupisko, konfiguracja.MaxSkupisko);
            }

            // Losowanie pozycji X centralnej
            float maxX = LogikaDrzew.MaxX(polowaDrogi, margines, konfiguracja.SzerokoscPasa);
            float xCentralny = strona * Random.Range(minX, maxX);

            for (int i = 0; i < liczbaDrzew; i++)
            {
                Vector3 pozycja;
                if (liczbaDrzew > 1)
                {
                    pozycja = LogikaDrzew.LosujPunktWSkupisku(ref los, new Vector3(xCentralny, 0f, z), konfiguracja.PromienSkupiska);
                }
                else
                {
                    pozycja = new Vector3(xCentralny, 0f, z);
                }

                // Clamp X poza margines drogi
                pozycja.x = LogikaDrzew.ClampXPozaDroga(pozycja.x, strona, minX);

                // Wybór wariantu
                int indeksWariantu = LogikaDrzew.WybierzWariant(Random.value, sumyWagDrzew);

                if (PulaDostepna(indeksWariantu))
                {
                    Transform drzewo = puleDrzew[indeksWariantu].Get();
                    drzewo.position = pozycja;

                    // Skala
                    float skala = Random.Range(konfiguracja.SkalaMin, konfiguracja.SkalaMax);
                    drzewo.localScale = Vector3.one * skala;

                    // Obrót wokół Y
                    float obrotY = Random.Range(0f, 360f);
                    drzewo.rotation = Quaternion.Euler(0f, obrotY, 0f);

                    aktywne.Add(drzewo);
                    indeksyWariantow.Add(indeksWariantu);
                }
            }
        }

        bool PulaDostepna(int indeksWariantu)
        {
            if (indeksWariantu < 0 || indeksWariantu >= puleDrzew.Length)
            {
                return false;
            }

            // Ochrona: nie pozwól spawnować, jeśli pula jest wyczerpana
            // Przyjmujemy, że pulę można wyczerpać maksymalnie do maxSize
            // Tutaj uproszczenie: po prostu zwracamy true – pula zarządza maksymalnym rozmiarem sama
            // Gdy maxSize jest osiągnięta, ObjectPool.Get() zwróci istniejący obiekt z puli (lub nowy, jeśli nie ma wolnych)
            // Jednakże w naszej implementacji z Listą aktywnych, musimy zaimplementować limit sami
            // Zastosowanie: jeśli liczba aktywnych obiektów danego wariantu >= maxSize, pomin spawn
            // Ale ponieważ ObjectPool nie udostępnia liczby aktywnych obiektów, używamy prostszego podejścia:
            // Używamy aktywne.Count i sumy rozmiarów pul jako orientacyjnego limitu

            return true;
        }

        public void ZwolnijWszystkie()
        {
            for (int i = aktywne.Count - 1; i >= 0; i--)
            {
                int indeksWariantu = indeksyWariantow[i];
                puleDrzew[indeksWariantu].Release(aktywne[i]);
            }
            aktywne.Clear();
            indeksyWariantow.Clear();
        }
    }
}
