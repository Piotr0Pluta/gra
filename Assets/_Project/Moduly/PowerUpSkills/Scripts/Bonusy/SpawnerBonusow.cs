using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;

// Losowo pojawia na drodze obiekty bonusow (pistolet, ochrona zycia,
// spowolnienie) i przesuwa je w strone gracza tak samo jak kamienie,
// z uwzglednieniem spowolnienia toru.
public class SpawnerBonusow : MonoBehaviour
{
    public string tagBonusu = "Bonus";
    public float minimalnyOdstepCzasowy = 4f;
    public float maksymalnyOdstepCzasowy = 8f;
    public float limitDrogi = 2.5f;
    public float zRozpoczecia = 60f;
    public float zZnikniecia = -4f;

    [SerializeField] private Game.Data.KonfiguracjaBonusow konfiguracja;
    [SerializeField] private SpawnerKamieni spawnerKamieni;

    private ObjectPool<BonusNaDrodze>[] pule;
    private RuchGracza gracz;
    private readonly List<BonusNaDrodze> aktywne = new List<BonusNaDrodze>(16);
    private float odstepDoKolejnegoBonusu;
    private GameObject kontenerBonusow;

    void Awake()
    {
        if (konfiguracja == null)
        {
            Debug.LogError("SpawnerBonusow: Brak konfiguracji bonusow.", this);
            enabled = false;
            return;
        }

        kontenerBonusow = new GameObject("BonusyPula");
        kontenerBonusow.transform.SetParent(transform, false);

        int rozgrzanie = konfiguracja.RozgrzaniePuli;
        int maks = konfiguracja.MaksPuli;

        pule = new ObjectPool<BonusNaDrodze>[3];
        for (int i = 0; i < 3; i++)
        {
            TypBonusu typ = (TypBonusu)i;
            Game.Data.KonfiguracjaBonusow.OpisBonusu opis = konfiguracja.Opis(typ);

            pule[i] = new ObjectPool<BonusNaDrodze>(
                () =>
                {
                    BonusNaDrodze bonus = Instantiate(opis.prefab, kontenerBonusow.transform);
                    bonus.gameObject.SetActive(true);
                    return bonus;
                },
                (bonus) => bonus.gameObject.SetActive(true),
                (bonus) => bonus.gameObject.SetActive(false),
                collectionCheck: false,
                defaultCapacity: rozgrzanie,
                maxSize: maks
            );
        }

        RozgrzejPule();
    }

    void Start()
    {
        gracz = FindAnyObjectByType<RuchGracza>();

        if (spawnerKamieni == null)
        {
            spawnerKamieni = FindAnyObjectByType<SpawnerKamieni>();
        }

        if (spawnerKamieni == null)
        {
            Debug.LogError("SpawnerBonusow: Brak referencji do SpawnerKamieni - predkosc bonusow musi byc taka sama jak kamieni i terenu.", this);
            enabled = false;
            return;
        }

        Reset();
    }

    public void Reset()
    {
        odstepDoKolejnegoBonusu = Random.Range(minimalnyOdstepCzasowy, maksymalnyOdstepCzasowy);
    }

    void Update()
    {
        if (gracz != null && gracz.KoniecGry)
        {
            return;
        }

        odstepDoKolejnegoBonusu -= Time.deltaTime;
        if (odstepDoKolejnegoBonusu <= 0f)
        {
            SpawnBonus();
            Reset();
        }

        PrzesuwajBonusy();
    }

    private void RozgrzejPule()
    {
        for (int i = 0; i < 3; i++)
        {
            int ile = konfiguracja.RozgrzaniePuli;
            for (int j = 0; j < ile; j++)
            {
                BonusNaDrodze bonus = pule[i].Get();
                pule[i].Release(bonus);
            }
        }
    }

    private void SpawnBonus()
    {
        TypBonusu wylosowany = (TypBonusu)Random.Range(0, 3);
        BonusNaDrodze bonus = pule[(int)wylosowany].Get();
        bonus.Typ = wylosowany;

        float losowyX = Random.Range(-limitDrogi, limitDrogi);
        bonus.CachedTransform.position = new Vector3(losowyX, konfiguracja.WysokoscNadDroga, zRozpoczecia);
        bonus.CachedTransform.rotation = Quaternion.identity;

        aktywne.Add(bonus);
    }

    private void PrzesuwajBonusy()
    {
        // Ta sama aktualna predkosc co kamienie i teren (uwzglednia spowolnienie).
        float predkosc = spawnerKamieni.AktualnaPredkoscToru();
        float obrot = konfiguracja.PredkoscObrotu * Time.deltaTime;

        for (int i = aktywne.Count - 1; i >= 0; i--)
        {
            BonusNaDrodze bonus = aktywne[i];
            Transform t = bonus.CachedTransform;

            t.position += Vector3.back * predkosc * Time.deltaTime;
            t.Rotate(0f, obrot, 0f, Space.World);

            if (t.position.z <= zZnikniecia)
            {
                pule[(int)bonus.Typ].Release(bonus);
                aktywne.RemoveAt(i);
                continue;
            }

            if (ZderzenieZGraczem(t.position))
            {
                if (gracz != null && gracz.Bonusy != null)
                {
                    gracz.Bonusy.PodniesBonus(bonus.Typ);
                }
                pule[(int)bonus.Typ].Release(bonus);
                aktywne.RemoveAt(i);
            }
        }
    }

    private bool ZderzenieZGraczem(Vector3 pozycjaBonusu)
    {
        if (gracz == null)
        {
            return false;
        }

        return LogikaGry.CzyZderzenieKamieniaZGraczem(
            pozycjaBonusu,
            konfiguracja.ObrysKolizji,
            gracz.transform.position.x,
            gracz.transform.position.z,
            0.5f,
            0.5f);
    }

    public void ZwrocWszystkie()
    {
        for (int i = 0; i < aktywne.Count; i++)
        {
            pule[(int)aktywne[i].Typ].Release(aktywne[i]);
        }
        aktywne.Clear();
    }
}
