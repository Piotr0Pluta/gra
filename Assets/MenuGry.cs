using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Menu startowe: przycisk "Rozpocznij gre", a po przegranej
// "Rozpocznij ponownie" wraz z podsumowaniem wyniku.
// Klikniecie/dotyk wykrywane bezposrednio na prostokacie przycisku
// (Input System), bez EventSystemu - modul UI Input Systemu bez
// przypisanego assetu akcji nie generowal zdarzen klikniecia.
public class MenuGry : MonoBehaviour
{
    private RuchGracza gracz;
    private SpawnerKamieni spawner;
    private SpawnerBonusow spawnerBonusow;
    private GameObject nakladka;
    private RectTransform przyciskRect;
    private Text tekstTytulu;
    private Text tekstWyniku;
    private Text tekstPrzycisku;
    private bool menuWidoczne;

    void Start()
    {
        gracz = FindAnyObjectByType<RuchGracza>();
        spawner = FindAnyObjectByType<SpawnerKamieni>();
        spawnerBonusow = FindAnyObjectByType<SpawnerBonusow>();

        UtworzMenu();
        PokazMenuStartowe();
    }

    void Update()
    {
        if (gracz == null)
        {
            return;
        }

        if (menuWidoczne && KliknietoPrzycisk())
        {
            RozpocznijGre();
            return;
        }

        if (!menuWidoczne && gracz.KoniecGry)
        {
            PokazMenuPoKoncuGry();
        }
    }

    // Zwraca pozycje ekranu klikniecia mysza lub dotyku w tej klatce
    private Vector2? PozycjaKlikniecia()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            return Touchscreen.current.primaryTouch.position.ReadValue();
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return Mouse.current.position.ReadValue();
        }

        return null;
    }

    private bool KliknietoPrzycisk()
    {
        Vector2? pozycja = PozycjaKlikniecia();
        if (pozycja == null)
        {
            return false;
        }

        return PunktWPrzycisku(przyciskRect, pozycja.Value);
    }

    private static bool PunktWPrzycisku(RectTransform rect, Vector2 pozycjaEkranu)
    {
        if (rect == null)
        {
            return false;
        }

        return RectTransformUtility.RectangleContainsScreenPoint(rect, pozycjaEkranu, null);
    }

    private void UtworzMenu()
    {
        GameObject canvasGO = new GameObject("CanvasMenu", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);

        nakladka = new GameObject("MenuStartowe", typeof(Image));
        RectTransform tlo = (RectTransform)nakladka.transform;
        tlo.SetParent(canvasGO.transform, false);
        tlo.anchorMin = Vector2.zero;
        tlo.anchorMax = Vector2.one;
        tlo.offsetMin = Vector2.zero;
        tlo.offsetMax = Vector2.zero;
        nakladka.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

        tekstTytulu = UtworzTekst(tlo, "TekstTytulu",
            new Vector2(0.5f, 0.8f), new Vector2(0.5f, 0.5f), Vector2.zero, 72, TextAnchor.MiddleCenter);

        tekstWyniku = UtworzTekst(tlo, "TekstWyniku",
            new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f), Vector2.zero, 44, TextAnchor.MiddleCenter);

        GameObject przyciskGO = new GameObject("PrzyciskStartu", typeof(Image));
        przyciskRect = (RectTransform)przyciskGO.transform;
        przyciskRect.SetParent(tlo, false);
        przyciskRect.anchorMin = new Vector2(0.5f, 0.4f);
        przyciskRect.anchorMax = new Vector2(0.5f, 0.4f);
        przyciskRect.pivot = new Vector2(0.5f, 0.5f);
        przyciskRect.anchoredPosition = Vector2.zero;
        przyciskRect.sizeDelta = new Vector2(620f, 140f);
        przyciskGO.GetComponent<Image>().color = new Color(0.16f, 0.55f, 0.24f, 1f);

        tekstPrzycisku = UtworzTekst(przyciskRect, "TekstPrzycisku",
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, 46, TextAnchor.MiddleCenter);
    }

    private void PokazMenuStartowe()
    {
        tekstTytulu.text = "Ucieczka przed kamieniami";
        tekstWyniku.gameObject.SetActive(false);
        tekstPrzycisku.text = "Rozpocznij gre";
        PokazNakladke();
    }

    private void PokazMenuPoKoncuGry()
    {
        tekstTytulu.text = "Koniec gry";
        tekstWyniku.gameObject.SetActive(true);
        tekstWyniku.text = "Czas: " + LogikaGry.FormatCzasu(gracz.Czas)
            + "   |   " + LogikaGry.TekstPunktow(gracz.Punkty);
        tekstPrzycisku.text = "Rozpocznij ponownie";
        PokazNakladke();
    }

    private void PokazNakladke()
    {
        Time.timeScale = 0f;
        menuWidoczne = true;
        nakladka.SetActive(true);
    }

    private void RozpocznijGre()
    {
        if (gracz != null)
        {
            gracz.ResetStanu();
        }

        if (spawner != null)
        {
            spawner.Reset();
        }

        foreach (GameObject kamien in GameObject.FindGameObjectsWithTag("Kamien"))
        {
            Zniszczenia.Obiekt(kamien);
        }

        foreach (GameObject bonus in GameObject.FindGameObjectsWithTag("Bonus"))
        {
            Zniszczenia.Obiekt(bonus);
        }

        foreach (GameObject pocisk in GameObject.FindGameObjectsWithTag("Pocisk"))
        {
            Zniszczenia.Obiekt(pocisk);
        }

        if (spawnerBonusow != null)
        {
            spawnerBonusow.Reset();
        }

        nakladka.SetActive(false);
        menuWidoczne = false;
        Time.timeScale = 1f;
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
        rect.sizeDelta = new Vector2(900f, rozmiarFontu + 50f);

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
