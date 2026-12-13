using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Game.Sceneria;

// Spawner segmentów terenu – lewa i prawa strona, ciągły pas bez szpar
namespace Game.Sceneria
{
    [DefaultExecutionOrder(100)]
    public class SpawnerTerenu : MonoBehaviour
    {
        // Pula nigdy nie może przekroczyć maxSize, bo wtedy zwalniany segment byłby porzucony.
        private const int MinimalnyMaxSizePuli = 64;

        [SerializeField]
        private KonfiguracjaTerenu konfiguracja;

        [SerializeField]
        private SpawnerKamieni spawnerKamieni;

        [SerializeField]
        private SpawnerDrzew spawnerDrzew;

        private ObjectPool<SegmentTerenu>[] puleSegmentow;
        private float[] skumulowaneWagi;
        private List<SegmentTerenu>[] lancuchySegmentow;
        private int[] indeksyWariantow;
        private float[] pozycjeZ;
        private Transform[] kontenery;
        private int liczbaWariantow;
        private WariantSegmentu[] warianty;

        private const int liczbaLancuchow = 2;

        void Awake()
        {
            if (konfiguracja == null)
            {
                Debug.LogError("SpawnerTerenu: Brak konfiguracji terenu.", this);
                enabled = false;
                return;
            }

            if (spawnerKamieni == null)
            {
                Debug.LogWarning("SpawnerTerenu: Brak referencji do SpawnerKamieni. Wyszukiwanie automatyczne...", this);
                spawnerKamieni = FindAnyObjectByType<SpawnerKamieni>();
                if (spawnerKamieni == null)
                {
                    Debug.LogError("SpawnerTerenu: Nie znaleziono SpawnerKamieni.", this);
                    enabled = false;
                    return;
                }
            }

            if (spawnerDrzew == null)
            {
                Debug.LogWarning("SpawnerTerenu: Brak referencji do SpawnerDrzew. Wyszukiwanie automatyczne...", this);
                spawnerDrzew = FindAnyObjectByType<SpawnerDrzew>();
                if (spawnerDrzew == null)
                {
                    Debug.LogWarning("SpawnerTerenu: Nie znaleziono SpawnerDrzew.", this);
                }
            }

            warianty = konfiguracja.Warianty;
            if (warianty == null || warianty.Length == 0)
            {
                Debug.LogError("SpawnerTerenu: Brak wariantów w konfiguracji.", this);
                enabled = false;
                return;
            }

            liczbaWariantow = warianty.Length;
            puleSegmentow = new ObjectPool<SegmentTerenu>[liczbaWariantow];
            skumulowaneWagi = new float[liczbaWariantow];

            float sumaWag = 0f;
            for (int i = 0; i < liczbaWariantow; i++)
            {
                sumaWag += warianty[i].waga;
                skumulowaneWagi[i] = sumaWag;
            }

            if (sumaWag <= 0f)
            {
                Debug.LogError("SpawnerTerenu: Suma wag wariantów musi być większa od zera.", this);
                enabled = false;
                return;
            }

            for (int i = 0; i < liczbaWariantow; i++)
            {
                skumulowaneWagi[i] /= sumaWag;
            }

            kontenery = new Transform[liczbaLancuchow];
            for (int i = 0; i < liczbaLancuchow; i++)
            {
                kontenery[i] = new GameObject("TerenKontener" + (i == 0 ? "Lewy" : "Prawy")).transform;
                kontenery[i].SetParent(transform, false);
            }

            lancuchySegmentow = new List<SegmentTerenu>[liczbaLancuchow];
            indeksyWariantow = new int[liczbaLancuchow];
            pozycjeZ = new float[liczbaLancuchow];

            for (int i = 0; i < liczbaLancuchow; i++)
            {
                lancuchySegmentow[i] = new List<SegmentTerenu>(64);
                indeksyWariantow[i] = -1;
                pozycjeZ[i] = float.MinValue;
            }

            for (int i = 0; i < liczbaWariantow; i++)
            {
                WariantSegmentu wariant = warianty[i];
                // Brak actionOnDestroy: segmenty nigdy nie są niszczone w runtime.
                puleSegmentow[i] = new ObjectPool<SegmentTerenu>(
                    createFunc: () =>
                    {
                        GameObject go = Instantiate(wariant.prefab, kontenery[0], false);
                        go.SetActive(false);
                        return go.GetComponent<SegmentTerenu>();
                    },
                    actionOnGet: s =>
                    {
                        if (s != null)
                        {
                            s.transform.SetParent(null, false);
                            s.gameObject.SetActive(true);
                        }
                    },
                    actionOnRelease: s =>
                    {
                        if (s != null)
                        {
                            s.transform.SetParent(kontenery[0], false);
                            s.gameObject.SetActive(false);
                        }
                    },
                    collectionCheck: false,
                    defaultCapacity: wariant.rozmiarPuli,
                    maxSize: Mathf.Max(MinimalnyMaxSizePuli, wariant.rozmiarPuli * 4)
                );
            }

            // Prewarm: najpierw pobieramy wszystkie, potem oddajemy, żeby pula realnie utworzyła rozmiarPuli obiektów.
            for (int i = 0; i < liczbaWariantow; i++)
            {
                SegmentTerenu[] rozgrzane = new SegmentTerenu[warianty[i].rozmiarPuli];
                for (int j = 0; j < rozgrzane.Length; j++)
                {
                    rozgrzane[j] = puleSegmentow[i].Get();
                }
                for (int j = 0; j < rozgrzane.Length; j++)
                {
                    puleSegmentow[i].Release(rozgrzane[j]);
                }
            }
        }

        void Start()
        {
            if (spawnerKamieni == null || konfiguracja == null)
            {
                return;
            }

            float zRozpoczecia = spawnerKamieni.zRozpoczecia;
            float zZnikniecia = spawnerKamieni.zZnikniecia;
            float L = konfiguracja.DlugoscSegmentu;
            int zapasPrzod = konfiguracja.ZapasPrzod;

            float offset = konfiguracja.OffsetOdDrogi;
            float polowaDrogi = spawnerKamieni.PolowaSzerokosciDrogi;

            // Pojemność list wyliczona z rzeczywistego dystansu, żeby Add/Insert w Update nie realokowały bufora.
            int wymaganaPojemnosc = Mathf.CeilToInt((zRozpoczecia - zZnikniecia) / L) + zapasPrzod + 8;

            for (int i = 0; i < liczbaLancuchow; i++)
            {
                if (lancuchySegmentow[i].Capacity < wymaganaPojemnosc)
                {
                    lancuchySegmentow[i].Capacity = wymaganaPojemnosc;
                }

                float strona = i == 0 ? -1f : 1f;
                float x = strona * (polowaDrogi + offset);
                float obrótY = i == 0 ? 180f : 0f;

                float z = zRozpoczecia + L * zapasPrzod;

                while (z > zZnikniecia - L)
                {
                    int indeksWariantu = (i + Mathf.FloorToInt(z / L)) % liczbaWariantow;
                    if (indeksWariantu < 0) indeksWariantu = 0;
                    SegmentTerenu segment = PobierzSegment(indeksWariantu);
                    segment.CachedTransform.position = new Vector3(x, 0f, z);
                    segment.CachedTransform.rotation = Quaternion.Euler(0f, obrótY, 0f);
                    segment.IndeksWariantu = indeksWariantu;

                    lancuchySegmentow[i].Add(segment);
                    ObsadzSegment(segment);

                    z -= L;
                }

                if (lancuchySegmentow[i].Count > 0)
                {
                    pozycjeZ[i] = lancuchySegmentow[i][lancuchySegmentow[i].Count - 1].CachedTransform.position.z;
                }
            }
        }

        SegmentTerenu PobierzSegment(int indeksWariantu)
        {
            if (indeksWariantu < 0 || indeksWariantu >= puleSegmentow.Length)
            {
                indeksWariantu = 0;
            }

            SegmentTerenu segment = puleSegmentow[indeksWariantu].Get();
            if (segment != null)
            {
                segment.IndeksWariantu = indeksWariantu;
            }
            return segment;
        }

        void Update()
        {
            if (spawnerKamieni == null || spawnerKamieni.KoniecGry)
            {
                return;
            }

            float predkosc = spawnerKamieni.AktualnaPredkoscToru();
            float dz = predkosc * Time.deltaTime;
            float L = konfiguracja.DlugoscSegmentu;
            int zapasPrzod = konfiguracja.ZapasPrzod;

            float zRozpoczecia = spawnerKamieni.zRozpoczecia;
            float zZnikniecia = spawnerKamieni.zZnikniecia;

            // Obie strony przechodzą dokładnie ten sam kod; różni je tylko indeks łańcucha (x i obrót).
            for (int i = 0; i < liczbaLancuchow; i++)
            {
                // Kolejność listy: indeks 0 = segment najdalej z przodu (największe Z),
                // ostatni indeks = segment najbliżej linii zniknięcia (najmniejsze Z).
                List<SegmentTerenu> lancuch = lancuchySegmentow[i];

                for (int j = lancuch.Count - 1; j >= 0; j--)
                {
                    SegmentTerenu s = lancuch[j];
                    if (s == null)
                    {
                        lancuch.RemoveAt(j);
                        continue;
                    }

                    Transform tr = s.CachedTransform;
                    if (tr == null)
                    {
                        lancuch.RemoveAt(j);
                        continue;
                    }

                    tr.Translate(0f, 0f, -dz, Space.World);
                }

                // Usuwanie od końca listy (segment, który faktycznie minął zZnikniecia).
                while (lancuch.Count > 0)
                {
                    int ostatni = lancuch.Count - 1;
                    SegmentTerenu segment = lancuch[ostatni];
                    if (segment == null)
                    {
                        lancuch.RemoveAt(ostatni);
                        continue;
                    }

                    if (segment.CachedTransform.position.z + L * 0.5f > zZnikniecia)
                    {
                        break;
                    }

                    lancuch.RemoveAt(ostatni);
                    puleSegmentow[segment.IndeksWariantu].Release(segment);
                }

                // Pozycja następnego segmentu z przodu; przy pustej liście odbudowa łańcucha od linii zniknięcia.
                float zNowego = lancuch.Count > 0
                    ? lancuch[0].CachedTransform.position.z + L
                    : zZnikniecia;

                float zMaxPrzod = zRozpoczecia + zapasPrzod * L;

                if (zNowego - L < zMaxPrzod)
                {
                    float strona = i == 0 ? -1f : 1f;
                    float x = strona * (spawnerKamieni.PolowaSzerokosciDrogi + konfiguracja.OffsetOdDrogi);
                    float obrótY = i == 0 ? 180f : 0f;

                    while (zNowego - L < zMaxPrzod)
                    {
                        int indeksWariantu = (i + Mathf.FloorToInt(zNowego / L)) % liczbaWariantow;
                        if (indeksWariantu < 0) indeksWariantu = 0;

                        SegmentTerenu segment = PobierzSegment(indeksWariantu);
                        segment.CachedTransform.position = new Vector3(x, 0f, zNowego);
                        segment.CachedTransform.rotation = Quaternion.Euler(0f, obrótY, 0f);
                        segment.IndeksWariantu = indeksWariantu;

                        lancuch.Insert(0, segment);

                        // Drzewa sadzimy raz, w chwili pojawienia się segmentu (nie co klatkę).
                        ObsadzSegment(segment);

                        zNowego += L;
                    }
                }

                if (lancuch.Count > 0)
                {
                    pozycjeZ[i] = lancuch[lancuch.Count - 1].CachedTransform.position.z;
                }
            }
        }

        void ObsadzSegment(SegmentTerenu segment)
        {
            if (spawnerDrzew == null || segment == null)
            {
                return;
            }

            Transform[] punkty = segment.PunktySadzenia;
            if (punkty == null || punkty.Length == 0)
            {
                return;
            }

            float szansa = konfiguracja.SzansaObsadzeniaPunktu;
            int maxDrzew = konfiguracja.MaxDrzewNaSegment;
            float minimalneX = spawnerKamieni.PolowaSzerokosciDrogi + 1.4f;

            int liczbaDrzew = 0;
            for (int j = 0; j < punkty.Length; j++)
            {
                Transform tr = punkty[j];
                if (tr == null)
                {
                    continue;
                }

                if (liczbaDrzew >= maxDrzew)
                {
                    break;
                }

                if (Random.value >= szansa)
                {
                    continue;
                }

                // Bez rozrzutu X/Z: punkt leży dokładnie na powierzchni terenu, a lekkie obniżenie Y zakopuje podstawę pnia.
                Vector3 pozycja = tr.position - new Vector3(0f, 0.15f, 0f);

                // Pomiń, jeśli drzewo wejdzie na drogę
                if (Mathf.Abs(pozycja.x) < minimalneX)
                {
                    continue;
                }

                if (spawnerDrzew.PosadzDrzewo(pozycja))
                {
                    liczbaDrzew++;
                }
            }
        }

        public void ZwolnijWszystkie()
        {
            for (int i = 0; i < liczbaLancuchow; i++)
            {
                List<SegmentTerenu> lancuch = lancuchySegmentow[i];
                for (int j = lancuch.Count - 1; j >= 0; j--)
                {
                    if (lancuch[j] == null)
                    {
                        continue;
                    }
                    puleSegmentow[lancuch[j].IndeksWariantu].Release(lancuch[j]);
                }
                lancuch.Clear();
                pozycjeZ[i] = float.MinValue;
            }
        }
    }
}
