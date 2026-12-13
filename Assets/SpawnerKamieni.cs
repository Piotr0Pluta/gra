using UnityEngine;
using UnityEngine.Pool;
using Game.Przeszkody;

// Gracz stoi w miejscu, a kamienie pojawiaja sie losowo na drodze
// i przesuwaja sie w kierunku gracza (w strone ujemnej osi Z).
public class SpawnerKamieni : MonoBehaviour
{
    public string tagKamienia = "Kamien";
    public float predkoscKamieni = 10f;

    public float zRozpoczecia = 60f;
    public float zZnikniecia = -4f;

    [SerializeField]
    private KonfiguracjaKamieni konfiguracja;

    private ObjectPool<Kamien>[] pule;
    private float[] sumyWag;
    private RuchGracza gracz;
    private float odstepDoKolejnegoKamienia;
    private Transform kontener;

    private Kamien StworzKamien(int indeks)
    {
        WariantKamienia wariant = konfiguracja.warianty[indeks];
        Kamien kamien = Instantiate(wariant.prefab, kontener);
        kamien.Inicjalizuj(indeks, wariant.punkty, ZwolnijKamien);
        return kamien;
    }

    void OnDestroy()
    {
        // Rejestr jest statyczny - nie moze trzymac referencji do kamieni zniszczonych razem ze spawnerem
        RejestrKamieni.Wyczysc();
    }

    void Awake()
    {
        if (konfiguracja == null)
        {
            Debug.LogError("SpawnerKamieni: Brak konfiguracji kamieni.", this);
            enabled = false;
            return;
        }

        if (konfiguracja.warianty == null || konfiguracja.warianty.Length < 1)
        {
            Debug.LogError("SpawnerKamieni: Brak wariantów w konfiguracji.", this);
            enabled = false;
            return;
        }

        int liczbaWariantow = konfiguracja.warianty.Length;
        pule = new ObjectPool<Kamien>[liczbaWariantow];
        sumyWag = new float[liczbaWariantow];

        float suma = 0f;
        for (int i = 0; i < liczbaWariantow; i++)
        {
            suma += konfiguracja.warianty[i].waga;
            sumyWag[i] = suma;
        }

        if (suma <= 0f)
        {
            Debug.LogError("SpawnerKamieni: Suma wag wariantów musi by wiksza od zera.", this);
            enabled = false;
            return;
        }

        // Skumulowane wagi znormalizowane do [0, 1], zgodnie z LogikaKamieni.WybierzWariant
        for (int i = 0; i < liczbaWariantow; i++)
        {
            sumyWag[i] /= suma;
        }

        GameObject kontenerGO = new GameObject("KamieniePula");
        kontenerGO.transform.SetParent(transform, false);
        kontener = kontenerGO.transform;

        for (int i = 0; i < liczbaWariantow; i++)
        {
            int indeks = i;
            WariantKamienia wariant = konfiguracja.warianty[i];
            pule[i] = new ObjectPool<Kamien>(
                createFunc: () => StworzKamien(indeks),
                // Zniszczony kamien w puli nie moze wyrzucac MissingReferenceException
                actionOnGet: k =>
                {
                    if (k != null)
                    {
                        k.gameObject.SetActive(true);
                    }
                },
                actionOnRelease: k =>
                {
                    if (k != null)
                    {
                        k.gameObject.SetActive(false);
                    }
                },
                actionOnDestroy: k =>
                {
                    if (k != null)
                    {
                        Destroy(k.gameObject);
                    }
                },
                collectionCheck: false,
                defaultCapacity: wariant.rozmiarPuli,
                maxSize: wariant.rozmiarPuli * 2
            );

            // Prewarm: najpierw pobieramy wszystkie, potem oddajemy, zeby pula realnie utworzyla rozmiarPuli obiektow
            Kamien[] rozgrzane = new Kamien[wariant.rozmiarPuli];
            for (int j = 0; j < rozgrzane.Length; j++)
            {
                rozgrzane[j] = pule[i].Get();
            }
            for (int j = 0; j < rozgrzane.Length; j++)
            {
                pule[i].Release(rozgrzane[j]);
            }
        }
    }
    void Start()
    {
        gracz = FindAnyObjectByType<RuchGracza>();
        Reset();
    }

    // Wywolywane przy starcie gry i przy "Rozpocznij ponownie"
    public void Reset()
    {
        WylosujOdstep();
    }

    void Update()
    {
        // Po koncu gry kamienie staja w miejscu
        if (gracz != null && gracz.KoniecGry)
        {
            return;
        }

        odstepDoKolejnegoKamienia -= Time.deltaTime;
        if (odstepDoKolejnegoKamienia <= 0f)
        {
            SpawnKamien();
            WylosujOdstep();
        }

        PrzesuwajKamienie();
    }

    private void WylosujOdstep()
    {
        odstepDoKolejnegoKamienia = Random.Range(0.8f, 2f);
    }

    private void SpawnKamien()
    {
        int indeksWariantu = LogikaKamieni.WybierzWariant(Random.value, sumyWag);
        Kamien kamien = pule[indeksWariantu].Get();
        if (kamien == null)
        {
            // Obiekt z puli zostal zniszczony - tworzymy nowa instancje
            kamien = StworzKamien(indeksWariantu);
        }

        float limitX = LogikaKamieni.LimitX(konfiguracja.polowaSzerokosciDrogi, kamien.RozmiarKolizji.x);
        float losowyX = Random.Range(-limitX, limitX);
        float pozycjaY = LogikaKamieni.WysokoscSpawnu(konfiguracja.wysokoscNawierzchni);

        kamien.Transform.position = new Vector3(losowyX, pozycjaY, zRozpoczecia);

        // Obrót tylko dziecka Model dla różnorodności
        Transform model = kamien.Model;
        if (model != null)
        {
            float obrot = Random.value < 0.5f ? 0f : 180f;
            model.localRotation = Quaternion.Euler(0f, obrot, 0f);
        }

        RejestrKamieni.Dodaj(kamien);
    }

    private void PrzesuwajKamienie()
    {
        bool spowolnienie = gracz != null && gracz.Bonusy != null && gracz.Bonusy.SpowolnienieAktywne;
        float predkosc = LogikaBonusow.PredkoscToru(predkoscKamieni, spowolnienie);

        for (int i = RejestrKamieni.Aktywne.Count - 1; i >= 0; i--)
        {
            Kamien kamien = RejestrKamieni.Aktywne[i];
            if (kamien == null)
            {
                RejestrKamieni.Usun(kamien);
                continue;
            }
            Transform t = kamien.Transform;

            t.position += Vector3.back * predkosc * Time.deltaTime;

            if (t.position.z <= zZnikniecia)
            {
                if (gracz != null)
                {
                    gracz.DodajPunkt(kamien, konfiguracja);
                }
                ZwolnijKamien(kamien);
            }
        }
    }

    private void ZwolnijKamien(Kamien kamien)
    {
        // Ochrona przed podwojnym zwolnieniem tego samego kamienia
        if (!RejestrKamieni.Usun(kamien))
        {
            return;
        }

        if (kamien == null)
        {
            return;
        }
        int indeks = kamien.IndeksWariantu;
        if (indeks >= 0 && indeks < pule.Length)
        {
            pule[indeks].Release(kamien);
        }
    }

    public void ZwolnijWszystkie()
    {
        for (int i = RejestrKamieni.Aktywne.Count - 1; i >= 0; i--)
        {
            ZwolnijKamien(RejestrKamieni.Aktywne[i]);
        }
    }

    // --- Nowe metody dla SpawnerDrzew ---

    public float AktualnaPredkoscToru()
    {
        if (gracz == null)
        {
            return predkoscKamieni;
        }

        bool spowolnienie = gracz.Bonusy != null && gracz.Bonusy.SpowolnienieAktywne;
        return LogikaBonusow.PredkoscToru(predkoscKamieni, spowolnienie);
    }

    public float PolowaSzerokosciDrogi => konfiguracja.polowaSzerokosciDrogi;

    public bool KoniecGry => gracz != null && gracz.KoniecGry;
}
