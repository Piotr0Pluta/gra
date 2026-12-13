using UnityEngine;

// Losowo pojawia na drodze obiekty bonusow (pistolet, ochrona zycia,
// spowolnienie) i przesuwa je w strone gracza tak samo jak kamienie,
// z uwzglednieniem spowolnienia toru.
public class SpawnerBonusow : MonoBehaviour
{
    public string tagBonusu = "Bonus";
    public float predkoscBonusow = 8f;
    public float minimalnyOdstepCzasowy = 4f;
    public float maksymalnyOdstepCzasowy = 8f;
    public float limitDrogi = 2.5f;
    public float zRozpoczecia = 60f;
    public float zZnikniecia = -4f;

    private float odstepDoKolejnegoBonusu;
    private RuchGracza gracz;

    void Start()
    {
        gracz = FindAnyObjectByType<RuchGracza>();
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

    private void SpawnBonus()
    {
        TypBonusu wylosowany = (TypBonusu)Random.Range(0, 3);

        GameObject bonusGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Zniszczenia.Obiekt(bonusGO.GetComponent<Collider>());
        bonusGO.name = "Bonus";
        bonusGO.tag = tagBonusu;

        BonusNaDrodze bonus = bonusGO.AddComponent<BonusNaDrodze>();
        bonus.Typ = wylosowany;

        float losowyX = Random.Range(-limitDrogi, limitDrogi);
        bonusGO.transform.position = new Vector3(losowyX, 0.4f, zRozpoczecia);
        bonusGO.transform.localScale = Vector3.one * 0.5f;

        Material material = UtworzMaterial(KolorBonusu(wylosowany));
        bonusGO.GetComponent<MeshRenderer>().sharedMaterial = material;
    }

    private void PrzesuwajBonusy()
    {
        bool spowolnienie = gracz != null && gracz.Bonusy != null && gracz.Bonusy.SpowolnienieAktywne;
        float predkosc = LogikaBonusow.PredkoscToru(predkoscBonusow, spowolnienie);

        GameObject[] bonusy = GameObject.FindGameObjectsWithTag(tagBonusu);
        foreach (GameObject bonusGO in bonusy)
        {
            Transform t = bonusGO.transform;
            t.position += Vector3.back * predkosc * Time.deltaTime;

            if (t.position.z <= zZnikniecia)
            {
                Zniszczenia.Obiekt(bonusGO);
                continue;
            }

            if (ZderzenieZGraczem(t))
            {
                BonusNaDrodze bonus = bonusGO.GetComponent<BonusNaDrodze>();
                if (bonus != null && gracz != null && gracz.Bonusy != null)
                {
                    gracz.Bonusy.PodniesBonus(bonus.Typ);
                }
                Zniszczenia.Obiekt(bonusGO);
            }
        }
    }

    private bool ZderzenieZGraczem(Transform t)
    {
        if (gracz == null)
        {
            return false;
        }

        return LogikaGry.CzyZderzenieKamieniaZGraczem(
            t.position,
            t.lossyScale,
            gracz.transform.position.x,
            gracz.transform.position.z,
            0.5f,
            0.5f);
    }

    private static Color KolorBonusu(TypBonusu typ)
    {
        switch (typ)
        {
            case TypBonusu.OchronaZycia: return new Color(0.20f, 0.85f, 0.30f);
            case TypBonusu.Spowolnienie: return new Color(0.25f, 0.65f, 0.95f);
            default: return new Color(0.55f, 0.55f, 0.62f); // pistolet - stal
        }
    }

    private static Material UtworzMaterial(Color kolor)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader);
        material.SetColor("_BaseColor", kolor);
        material.SetColor("_Color", kolor);
        return material;
    }
}
