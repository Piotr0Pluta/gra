using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Game.Sceneria;

// Spawner drzew – dynamiczna sceneria falująca na wietrze
namespace Game.Sceneria
{
    public class SpawnerDrzew : MonoBehaviour
    {
        // Pula nigdy nie może przekroczyć maxSize, bo wtedy zwalniane drzewo byłoby porzucone.
        private const int MinimalnyMaxSizePuli = 64;

        [SerializeField]
        private KonfiguracjaDrzew konfiguracja;

        [SerializeField]
        private SpawnerKamieni spawnerKamieni;

        [SerializeField]
        private bool losoweSkupiska = false;

        private ObjectPool<Transform>[] puleDrzew;
        private System.Random los;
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
                    collectionCheck: false,
                    defaultCapacity: wariant.rozmiarPuli,
                    maxSize: Mathf.Max(MinimalnyMaxSizePuli, wariant.rozmiarPuli * 4)
                );
            }

            int calkowitaPojemnosc = sumaRozmiarowPul * 2;
            aktywne = new List<Transform>(calkowitaPojemnosc);
            indeksyWariantow = new List<int>(calkowitaPojemnosc);

            los = new System.Random();

            // Prewarm – nie robię pełnego prewarmu, bo mogłoby to zużyć pamięć na niepotrzebne obiekty przed startem gry
            // Zostawiam to do dynamicznego spawnu przy uruchomieniu
        }

        void Start()
        {
            if (spawnerKamieni == null || konfiguracja == null)
            {
                return;
            }

            if (!losoweSkupiska)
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

            if (losoweSkupiska)
            {
                dystansDoSpawnu -= dz;
                if (dystansDoSpawnu <= 0f)
                {
                    float zRozpoczecia = spawnerKamieni.zRozpoczecia;
                    SpawnSkupisko(zRozpoczecia);
                    dystansDoSpawnu = Random.Range(konfiguracja.OdstepZMin, konfiguracja.OdstepZMax);
                }
            }

            PrzesuwajDrzewa(dz);
        }

        void PrzesuwajDrzewa(float dz)
        {
            float zZnikniecia = spawnerKamieni.zZnikniecia;

            for (int i = aktywne.Count - 1; i >= 0; i--)
            {
                Transform tr = aktywne[i];
                if (tr == null)
                {
                    UsunAktywne(i);
                    continue;
                }

                tr.Translate(0f, 0f, -dz, Space.World);

                if (tr.position.z <= zZnikniecia)
                {
                    puleDrzew[indeksyWariantow[i]].Release(tr);
                    UsunAktywne(i);
                }
            }
        }

        // Swap-remove z obu równoległych list (bez przesuwania elementów i bez alokacji).
        void UsunAktywne(int indeks)
        {
            int ostatniIndeks = aktywne.Count - 1;
            if (indeks < ostatniIndeks)
            {
                aktywne[indeks] = aktywne[ostatniIndeks];
                indeksyWariantow[indeks] = indeksyWariantow[ostatniIndeks];
            }

            aktywne.RemoveAt(ostatniIndeks);
            indeksyWariantow.RemoveAt(ostatniIndeks);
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

            return true;
        }

        public bool PosadzDrzewo(Vector3 pozycja)
        {
            if (spawnerKamieni == null || konfiguracja == null)
            {
                return false;
            }

            int indeksWariantu = LogikaDrzew.WybierzWariant(Random.value, sumyWagDrzew);

            if (PulaDostepna(indeksWariantu))
            {
                Transform drzewo = puleDrzew[indeksWariantu].Get();
                if (drzewo == null)
                {
                    return false;
                }

                drzewo.position = pozycja;

                float skala = Random.Range(konfiguracja.SkalaMin, konfiguracja.SkalaMax);
                drzewo.localScale = Vector3.one * skala;

                float obrotY = Random.Range(0f, 360f);
                drzewo.rotation = Quaternion.Euler(0f, obrotY, 0f);

                aktywne.Add(drzewo);
                indeksyWariantow.Add(indeksWariantu);

                return true;
            }

            return false;
        }

        public void ZwolnijWszystkie()
        {
            for (int i = aktywne.Count - 1; i >= 0; i--)
            {
                Transform tr = aktywne[i];
                if (tr == null)
                {
                    continue;
                }

                puleDrzew[indeksyWariantow[i]].Release(tr);
            }
            aktywne.Clear();
            indeksyWariantow.Clear();
        }
    }
}
