using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Game.Przeszkody;

// Strzelanie z pistoletu bonusowego: tap/click wystrzeliwuje pocisk
// przed gracza (w strone nadlatujacych kamieni). Pocisk niszczy kamien
// przy trafieniu, a gracz dostaje punkty bonusowe.
public class Strzelanie : MonoBehaviour
{
    public float predkoscPocisku = 30f;
    public float promienPocisku = 0.08f;
    public float zZniknieciaPocisku = 70f;

    private RuchGracza gracz;
    private readonly List<Transform> pociski = new List<Transform>();

    void Start()
    {
        gracz = GetComponent<RuchGracza>();
    }

    void Update()
    {
        if (gracz == null || gracz.KoniecGry || Time.timeScale <= 0f)
        {
            return;
        }

        if (WcisnietoStrzal())
        {
            Wystrzel();
        }

        PrzesuwajPociski();
    }

    private static bool WcisnietoStrzal()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            return true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void Wystrzel()
    {
        if (gracz.Bonusy == null || !gracz.Bonusy.ProbojWydacNaboj())
        {
            return;
        }

        GameObject pociskGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Zniszczenia.Obiekt(pociskGO.GetComponent<Collider>());
        pociskGO.name = "Pocisk";
        pociskGO.tag = "Pocisk";

        Vector3 pozycja = transform.position + new Vector3(0f, 0.1f, 0.8f);
        pociskGO.transform.position = pozycja;
        pociskGO.transform.localScale = Vector3.one * (promienPocisku * 2f);

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
        {
            shader = Shader.Find("Standard");
        }

        Material material = new Material(shader);
        Color kolorPocisku = new Color(0.95f, 0.8f, 0.2f);
        material.SetColor("_BaseColor", kolorPocisku);
        material.SetColor("_Color", kolorPocisku);
        pociskGO.GetComponent<MeshRenderer>().sharedMaterial = material;

        pociski.Add(pociskGO.transform);
    }

    private void PrzesuwajPociski()
    {
        for (int i = pociski.Count - 1; i >= 0; i--)
        {
            Transform pocisk = pociski[i];
            if (pocisk == null)
            {
                pociski.RemoveAt(i);
                continue;
            }

            // Ruch dzielimy na pod-kroki krotsze niz promien trafienia,
            // zeby pocisk nie przeskoczyl kamienia w dlugiej klatce.
            float dystans = predkoscPocisku * Time.deltaTime;
            int podkroki = LogikaBonusow.LiczbaPodkrokowRuchu(dystans, promienPocisku);
            Vector3 kierunek = Vector3.forward * (dystans / podkroki);

            bool zniszczony = false;
            for (int krok = 0; krok < podkroki && !zniszczony; krok++)
            {
                pocisk.position += kierunek;

                if (TrafionoKamien(pocisk.position))
                {
                    Zniszczenia.Obiekt(pocisk.gameObject);
                    pociski.RemoveAt(i);
                    zniszczony = true;
                }
            }

            if (zniszczony)
            {
                continue;
            }

            if (pocisk.position.z >= zZniknieciaPocisku)
            {
                Zniszczenia.Obiekt(pocisk.gameObject);
                pociski.RemoveAt(i);
            }
        }
    }

    private bool TrafionoKamien(Vector3 pozycjaPocisku)
    {
        for (int i = RejestrKamieni.Aktywne.Count - 1; i >= 0; i--)
        {
            Kamien kamien = RejestrKamieni.Aktywne[i];
            if (kamien == null)
            {
                continue;
            }

            if (LogikaBonusow.CzyPociskTrafia(
                    pozycjaPocisku,
                    kamien.SrodekKolizji,
                    kamien.RozmiarKolizji,
                    promienPocisku))
            {
                kamien.Zwolnij();
                gracz.DodajPunktyZaZniszczonyKamien(kamien);
                return true;
            }
        }

        return false;
    }
}
