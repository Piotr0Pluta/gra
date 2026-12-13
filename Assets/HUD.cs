using UnityEngine;
using UnityEngine.UI;

// Wyswietla na gorze ekranu licznik czasu przetrwania oraz liste zyc,
// a po stracie wszystkich zyc - ekran konca gry.
public class HUD : MonoBehaviour
{
    private RuchGracza gracz;
    private Text tekstCzasu;
    private Text tekstZyc;
    private Text tekstKoncaGry;

    void Start()
    {
        gracz = FindAnyObjectByType<RuchGracza>();

        GameObject canvasGO = new GameObject("CanvasGry", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);

        tekstCzasu = UtworzTekst(canvasGO.transform, "TekstCzasu",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), 48, TextAnchor.MiddleCenter);
        tekstZyc = UtworzTekst(canvasGO.transform, "TekstZyc",
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -60f), 40, TextAnchor.MiddleLeft);
        tekstKoncaGry = UtworzTekst(canvasGO.transform, "TekstKoncaGry",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 64, TextAnchor.MiddleCenter);
        tekstKoncaGry.gameObject.SetActive(false);
    }

    void Update()
    {
        if (gracz == null)
        {
            return;
        }

        tekstCzasu.text = "Czas: " + LogikaGry.FormatCzasu(gracz.Czas);
        tekstZyc.text = LogikaGry.TekstZyc(gracz.Zycia, LogikaGry.StartoweZycia);

        if (gracz.KoniecGry && !tekstKoncaGry.gameObject.activeSelf)
        {
            tekstKoncaGry.gameObject.SetActive(true);
            tekstKoncaGry.text = "Koniec gry!\nPrzetrwales: " + LogikaGry.FormatCzasu(gracz.Czas);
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
        rect.sizeDelta = new Vector2(800f, rozmiarFontu + 40f);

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
