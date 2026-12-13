using UnityEngine;
using UnityEngine.UI;

// Pasek na gorze ekranu z wlasnym tlem: lista zyc, punkty i czas gry.
public class HUD : MonoBehaviour
{
    private RuchGracza gracz;
    private Text tekstZyc;
    private Text tekstPunktow;
    private Text tekstuCzasu;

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
