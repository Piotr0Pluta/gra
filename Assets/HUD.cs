using UnityEngine;
using UnityEngine.UI;

// Pasek na gorze ekranu z wlasnym tlem: lista zyc, punkty i czas gry.
// Pod paskiem, po srodku, pojawiaja sie ikony aktywnych bonusow;
// kazda ikona ma szare tlo-zegar z odliczaniem (dla pistoletu liczba naboi).
public class HUD : MonoBehaviour
{
    private RuchGracza gracz;
    private Text tekstZyc;
    private Text tekstPunktow;
    private Text tekstuCzasu;

    private GameObject ikonaPistoletu;
    private Text etykietaPistoletu;
    private GameObject ikonaOchrony;
    private Text etykietaOchrony;
    private GameObject ikonaSpowolnienia;
    private Text etykietaSpowolnienia;

    void Start()
    {
        gracz = FindAnyObjectByType<RuchGracza>();

        GameObject canvasGO = new GameObject("CanvasGry", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);

        GameObject pasekGO = new GameObject("PasekGorny", typeof(Image));
        RectTransform pasek = (RectTransform)pasekGO.transform;
        pasek.SetParent(canvasGO.transform, false);
        pasek.anchorMin = new Vector2(0f, 1f);
        pasek.anchorMax = new Vector2(1f, 1f);
        pasek.pivot = new Vector2(0.5f, 1f);
        pasek.anchoredPosition = Vector2.zero;
        pasek.sizeDelta = new Vector2(0f, 85f);

        Image tlo = pasekGO.GetComponent<Image>();
        tlo.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

        tekstZyc = UtworzTekst(pasek, "TekstZyc",
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(40f, 0f), 40, TextAnchor.MiddleLeft);
        tekstPunktow = UtworzTekst(pasek, "TekstPunktow",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 44, TextAnchor.MiddleCenter);
        tekstuCzasu = UtworzTekst(pasek, "TekstCzasu",
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-40f, 0f), 40, TextAnchor.MiddleRight);

        UtworzIkonyBonusow(pasek);
    }

    private void UtworzIkonyBonusow(RectTransform pasek)
    {
        ikonaPistoletu = UtworzIkone(pasek, "IkonaPistoletu", -130f, new Color(0.55f, 0.55f, 0.62f, 1f), out etykietaPistoletu);
        ikonaOchrony = UtworzIkone(pasek, "IkonaOchrony", 0f, new Color(0.20f, 0.85f, 0.30f, 1f), out etykietaOchrony);
        ikonaSpowolnienia = UtworzIkone(pasek, "IkonaSpowolnienia", 130f, new Color(0.25f, 0.65f, 0.95f, 1f), out etykietaSpowolnienia);
    }

    // Ikona bonusu: kwadratowe szare tlo-zegar, w srodku kolor bonusu
    // oraz tekst z odliczaniem (sekundy albo liczba naboi).
    private GameObject UtworzIkone(RectTransform pasek, string nazwa, float przesuniecieX, Color kolorBonusu, out Text etykieta)
    {
        GameObject tloGO = new GameObject(nazwa, typeof(Image));
        RectTransform tlo = (RectTransform)tloGO.transform;
        tlo.SetParent(pasek, false);
        tlo.anchorMin = new Vector2(0.5f, 0f);
        tlo.anchorMax = new Vector2(0.5f, 0f);
        tlo.pivot = new Vector2(0.5f, 1f);
        tlo.anchoredPosition = new Vector2(przesuniecieX, -10f);
        tlo.sizeDelta = new Vector2(90f, 90f);
        tloGO.GetComponent<Image>().color = new Color(0.35f, 0.35f, 0.35f, 0.85f); // szare tlo zegara

        GameObject wnetrzeGO = new GameObject(nazwa + "Wnetrze", typeof(Image));
        RectTransform wnetrze = (RectTransform)wnetrzeGO.transform;
        wnetrze.SetParent(tlo, false);
        wnetrze.anchorMin = new Vector2(0.5f, 0.5f);
        wnetrze.anchorMax = new Vector2(0.5f, 0.5f);
        wnetrze.pivot = new Vector2(0.5f, 0.5f);
        wnetrze.anchoredPosition = new Vector2(0f, 8f);
        wnetrze.sizeDelta = new Vector2(52f, 52f);
        wnetrzeGO.GetComponent<Image>().color = kolorBonusu;

        GameObject tekstGO = new GameObject(nazwa + "Zegar", typeof(Text));
        RectTransform tekstRect = (RectTransform)tekstGO.transform;
        tekstRect.SetParent(tlo, false);
        tekstRect.anchorMin = Vector2.zero;
        tekstRect.anchorMax = Vector2.one;
        tekstRect.offsetMin = Vector2.zero;
        tekstRect.offsetMax = Vector2.zero;

        etykieta = tekstGO.GetComponent<Text>();
        etykieta.font = PobierzCzcionke();
        etykieta.fontSize = 30;
        etykieta.alignment = TextAnchor.LowerCenter;
        etykieta.color = Color.white;
        etykieta.horizontalOverflow = HorizontalWrapMode.Overflow;
        etykieta.verticalOverflow = VerticalWrapMode.Overflow;

        tloGO.SetActive(false);
        return tloGO;
    }

    void Update()
    {
        if (gracz == null)
        {
            return;
        }

        tekstZyc.text = LogikaGry.TekstZyc(gracz.Zycia, LogikaGry.StartoweZycia);
        tekstPunktow.text = LogikaGry.TekstPunktow(gracz.Punkty);
        tekstuCzasu.text = "Czas: " + LogikaGry.FormatCzasu(gracz.Czas);

        StanBonusow bonusy = gracz.Bonusy;
        if (bonusy == null)
        {
            return;
        }

        OdswiezIkone(ikonaPistoletu, etykietaPistoletu, bonusy.PistoletAktywny, bonusy.Amunicja.ToString());
        OdswiezIkone(ikonaOchrony, etykietaOchrony, bonusy.OchronaAktywna,
            LogikaBonusow.TekstPozostalychSekund(bonusy.PozostalyCzasOchrony));
        OdswiezIkone(ikonaSpowolnienia, etykietaSpowolnienia, bonusy.SpowolnienieAktywne,
            LogikaBonusow.TekstPozostalychSekund(bonusy.PozostalyCzasSpowolnienia));
    }

    private static void OdswiezIkone(GameObject ikona, Text etykieta, bool aktywna, string tekst)
    {
        if (ikona == null)
        {
            return;
        }

        if (ikona.activeSelf != aktywna)
        {
            ikona.SetActive(aktywna);
        }

        if (aktywna && etykieta != null)
        {
            etykieta.text = tekst;
        }
    }

    private Text UtworzTekst(
        Transform rodzic,
        string nazwa,
        Vector2 kotwica,
        Vector2 pivot,
        Vector2 pozycja,
        int rozmiarFontu,
        TextAnchor zrownanie)
    {
        GameObject go = new GameObject(nazwa, typeof(Text));
        RectTransform rect = (RectTransform)go.transform;
        rect.SetParent(rodzic, false);
        rect.anchorMin = kotwica;
        rect.anchorMax = kotwica;
        rect.pivot = pivot;
        rect.anchoredPosition = pozycja;
        rect.sizeDelta = new Vector2(500f, rozmiarFontu + 40f);

        Text tekst = go.GetComponent<Text>();
        tekst.font = PobierzCzcionke();
        tekst.fontSize = rozmiarFontu;
        tekst.alignment = zrownanie;
        tekst.color = Color.white;
        tekst.horizontalOverflow = HorizontalWrapMode.Overflow;
        tekst.verticalOverflow = VerticalWrapMode.Overflow;
        return tekst;
    }

    private static Font PobierzCzcionke()
    {
        Font czcionka = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (czcionka == null)
        {
            czcionka = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        return czcionka;
    }
}
