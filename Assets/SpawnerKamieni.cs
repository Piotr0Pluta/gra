using UnityEngine;

// Gracz stoi w miejscu, a kamienie pojawiaja sie losowo na drodze
// i przesuwaja sie w kierunku gracza (w strone ujemnej osi Z).
public class SpawnerKamieni : MonoBehaviour
{
    public string tagKamienia = "Kamien";
    public float predkoscKamieni = 10f;
    public float minimalnyOdstepCzasowy = 0.8f;
    public float maksymalnyOdstepCzasowy = 2f;
    public float limitDrogi = 2.5f;

    // Kamien ma szerokosc 1.2, czyli 20% szerokosci drogi (6)
    public float szerokoscKamienia = 1.2f;
    public float wysokoscKamienia = 0.8f;
    public float dlugoscKamienia = 1f;

    public float zRozpoczecia = 60f;
    public float zZnikniecia = -4f;

    private float odstepDoKolejnegoKamienia;
    private RuchGracza gracz;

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
        odstepDoKolejnegoKamienia = Random.Range(minimalnyOdstepCzasowy, maksymalnyOdstepCzasowy);
    }

    private void SpawnKamien()
    {
        GameObject kamien = GameObject.CreatePrimitive(PrimitiveType.Cube);
        kamien.name = "Kamien";
        kamien.tag = tagKamienia;

        float losowyX = Random.Range(-limitDrogi, limitDrogi);
        kamien.transform.position = new Vector3(
            losowyX,
            wysokoscKamienia * 0.5f + 0.1f,
            zRozpoczecia);
        kamien.transform.localScale = new Vector3(szerokoscKamienia, wysokoscKamienia, dlugoscKamienia);
    }

    private void PrzesuwajKamienie()
    {
        bool spowolnienie = gracz != null && gracz.Bonusy != null && gracz.Bonusy.SpowolnienieAktywne;
        float predkosc = LogikaBonusow.PredkoscToru(predkoscKamieni, spowolnienie);

        foreach (GameObject kamien in GameObject.FindGameObjectsWithTag(tagKamienia))
        {
            Transform t = kamien.transform;
            t.position += Vector3.back * predkosc * Time.deltaTime;

            if (t.position.z <= zZnikniecia)
            {
                // Kamien przelecial za gracza bez zderzenia - punkt do gry
                if (gracz != null)
                {
                    gracz.DodajPunkt();
                }
                Zniszczenia.Obiekt(kamien);
            }
        }
    }
}
