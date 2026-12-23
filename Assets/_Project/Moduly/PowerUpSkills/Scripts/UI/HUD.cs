using UnityEngine;
using UnityEngine.UI;
using Game.UI;

namespace Game
{

    // Pasek na gorze ekranu z wlasnym tlem: lista zyc, punkty i czas gry.
    // Pod paskiem, przy prawej krawedzi, kolumna kół z odliczaniem bonusow.
    public class HUD : MonoBehaviour
    {
        private RuchGracza gracz;
        private Text tekstZyc;
        private Text tekstPunktow;
        private Text tekstuCzasu;

        [SerializeField] private Game.Data.KonfiguracjaBonusow konfiguracja;

        private RectTransform kolumnaBonusow;
        private WskaznikBonusu wskaznikPistoletu;
        private WskaznikBonusu wskaznikOchrony;
        private WskaznikBonusu wskaznikSpowolnienia;

        private string poprzedniTekstZyc;
        private string poprzedniTekstPunktow;
        private int poprzednieDziesietneSekundy;

        void Start()
        {
            gracz = FindAnyObjectByType<RuchGracza>();

            if (konfiguracja == null)
            {
                Debug.LogError("HUD: Brak konfiguracji bonusow.", this);
                return;
            }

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

            UtworzKolumneBonusow(canvasGO.transform);
        }

        private void UtworzKolumneBonusow(Transform canvasRoot)
        {
            GameObject obszarGO = new GameObject("ObszarBezpieczny");
            obszarGO.transform.SetParent(canvasRoot, false);
            ObszarBezpieczny obszar = obszarGO.AddComponent<ObszarBezpieczny>();

            GameObject kolumnaGO = new GameObject("KolumnaBonusow");
            kolumnaGO.transform.SetParent(obszarGO.transform, false);
            kolumnaGO.AddComponent<Canvas>();
            kolumnaGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            kolumnaGO.AddComponent<GraphicRaycaster>();

            kolumnaBonusow = kolumnaGO.GetComponent<RectTransform>();

            RectTransform kolumnaRect = kolumnaGO.GetComponent<RectTransform>();
            kolumnaRect.anchorMin = new Vector2(1f, 0.5f);
            kolumnaRect.anchorMax = new Vector2(1f, 0.5f);
            kolumnaRect.pivot = new Vector2(1f, 0.5f);
            kolumnaRect.sizeDelta = new Vector2(80f, 380f);
            kolumnaRect.anchoredPosition = new Vector2(-20f, -35f);

            Font czcionka = PobierzCzcionke();

            wskaznikPistoletu = WskaznikBonusu.Utworz(kolumnaRect, "Pistolet", konfiguracja.Opis(TypBonusu.Pistolet).ikonaUI, czcionka);
            wskaznikOchrony = WskaznikBonusu.Utworz(kolumnaRect, "Ochrona", konfiguracja.Opis(TypBonusu.OchronaZycia).ikonaUI, czcionka);
            wskaznikSpowolnienia = WskaznikBonusu.Utworz(kolumnaRect, "Spowolnienie", konfiguracja.Opis(TypBonusu.Spowolnienie).ikonaUI, czcionka);

            wskaznikOchrony.UstawPrzesuniecieZnaku(new Vector2(0f, -5f));

            ((RectTransform)wskaznikPistoletu.transform).anchoredPosition = new Vector2(0f, 95f);
            ((RectTransform)wskaznikOchrony.transform).anchoredPosition = new Vector2(0f, 0f);
            ((RectTransform)wskaznikSpowolnienia.transform).anchoredPosition = new Vector2(0f, -95f);
        }

        void Update()
        {
            if (gracz == null)
            {
                return;
            }

            AktualizujPasekGorny(gracz.Zycia, gracz.Punkty, gracz.Czas);

            StanBonusow bonusy = gracz.Bonusy;
            if (bonusy == null || kolumnaBonusow == null)
            {
                return;
            }

            wskaznikPistoletu.Ustaw(
                bonusy.PistoletAktywny,
                LogikaBonusow.UlamekAmunicji(bonusy.Amunicja),
                bonusy.Amunicja,
                konfiguracja.KolorAktywny,
                konfiguracja.KolorNieaktywny,
                konfiguracja.Opis(TypBonusu.Pistolet).kolorZnaku,
                konfiguracja.KolorZnakuNieaktywnego
            );

            wskaznikOchrony.Ustaw(
                bonusy.OchronaAktywna,
                LogikaBonusow.UlamekPozostalegoCzasu(bonusy.PozostalyCzasOchrony, LogikaBonusow.CzasOchronyZycia, bonusy.CzasMaksymalnyOchrony),
                Mathf.CeilToInt(bonusy.PozostalyCzasOchrony),
                konfiguracja.KolorAktywny,
                konfiguracja.KolorNieaktywny,
                konfiguracja.Opis(TypBonusu.OchronaZycia).kolorZnaku,
                konfiguracja.KolorZnakuNieaktywnego
            );

            wskaznikSpowolnienia.Ustaw(
                bonusy.SpowolnienieAktywne,
                LogikaBonusow.UlamekPozostalegoCzasu(bonusy.PozostalyCzasSpowolnienia, LogikaBonusow.CzasSpowolnieniaToru, bonusy.CzasMaksymalnySpowolnienia),
                Mathf.CeilToInt(bonusy.PozostalyCzasSpowolnienia),
                konfiguracja.KolorAktywny,
                konfiguracja.KolorNieaktywny,
                konfiguracja.Opis(TypBonusu.Spowolnienie).kolorZnaku,
                konfiguracja.KolorZnakuNieaktywnego
            );
        }

        private void AktualizujPasekGorny(int zycia, int punkty, float czas)
        {
            string nowyTekstZyc = LogikaGry.TekstZyc(zycia, LogikaGry.StartoweZycia);
            string nowyTekstPunktow = LogikaGry.TekstPunktow(punkty);
            int noweDziesietneSekundy = (int)(czas * 10f);

            if (nowyTekstZyc != poprzedniTekstZyc)
            {
                tekstZyc.text = nowyTekstZyc;
                poprzedniTekstZyc = nowyTekstZyc;
            }

            if (nowyTekstPunktow != poprzedniTekstPunktow)
            {
                tekstPunktow.text = nowyTekstPunktow;
                poprzedniTekstPunktow = nowyTekstPunktow;
            }

            if (noweDziesietneSekundy != poprzednieDziesietneSekundy)
            {
                tekstuCzasu.text = "Czas: " + LogikaGry.FormatCzasu(czas);
                poprzednieDziesietneSekundy = noweDziesietneSekundy;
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
}
