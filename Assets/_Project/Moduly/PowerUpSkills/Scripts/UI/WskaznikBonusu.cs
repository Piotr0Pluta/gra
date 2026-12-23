using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public class WskaznikBonusu : MonoBehaviour
    {
        private Image tlo;
        private Image wypelnienie;
        private Text licznik;
        private Image znak;

        private bool zainicjowany;
        private bool poprzedniAktywny;
        private float poprzedniUlamek;
        private int poprzedniaLiczba;

        private RectTransform znakRect;

        public static WskaznikBonusu Utworz(RectTransform rodzic, string nazwa, Sprite znakSprite, Font czcionka)
        {
            GameObject kontener = new GameObject($"Wskaznik_{nazwa}");
            kontener.transform.SetParent(rodzic, false);
            kontener.AddComponent<CanvasRenderer>();
            kontener.AddComponent<GraphicRaycaster>();

            RectTransform rect = kontener.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(80f, 80f);

            WskaznikBonusu komponent = kontener.AddComponent<WskaznikBonusu>();

            // Tło koła (72x72, na dole hierarchii renderowania)
            GameObject tloObj = new GameObject("Tlo");
            tloObj.transform.SetParent(rect, false);
            komponent.tlo = tloObj.AddComponent<Image>();
            komponent.tlo.sprite = GeneratorGrafikBonusow.Kolo;
            komponent.tlo.type = Image.Type.Sliced;
            komponent.tlo.color = new Color(0.10f, 0.10f, 0.12f, 0.75f);
            komponent.tlo.raycastTarget = false;

            RectTransform tloRect = komponent.tlo.GetComponent<RectTransform>();
            tloRect.anchorMin = new Vector2(0.5f, 0.5f);
            tloRect.anchorMax = new Vector2(0.5f, 0.5f);
            tloRect.pivot = new Vector2(0.5f, 0.5f);
            tloRect.sizeDelta = new Vector2(72f, 72f);
            tloRect.anchoredPosition = Vector2.zero;

            // Wypełnienie koła (zegar)
            GameObject wypelnienieObj = new GameObject("Wypelnienie");
            wypelnienieObj.transform.SetParent(tloRect, false);
            komponent.wypelnienie = wypelnienieObj.AddComponent<Image>();
            komponent.wypelnienie.sprite = GeneratorGrafikBonusow.Kolo;
            komponent.wypelnienie.type = Image.Type.Filled;
            komponent.wypelnienie.fillMethod = Image.FillMethod.Radial360;
            komponent.wypelnienie.fillOrigin = (int)Image.Origin360.Top;
            komponent.wypelnienie.fillClockwise = false;
            komponent.wypelnienie.raycastTarget = false;

            RectTransform wypelnienieRect = komponent.wypelnienie.GetComponent<RectTransform>();
            wypelnienieRect.anchorMin = Vector2.zero;
            wypelnienieRect.anchorMax = Vector2.one;
            wypelnienieRect.pivot = new Vector2(0.5f, 0.5f);
            wypelnienieRect.sizeDelta = Vector2.zero;
            wypelnienieRect.anchoredPosition = Vector2.zero;

            // Znak bonusu (na środku, po tle, przed zegarem i licznikiem)
            GameObject znakObj = new GameObject("Znak");
            znakObj.transform.SetParent(tloRect, false);
            komponent.znak = znakObj.AddComponent<Image>();
            komponent.znak.sprite = znakSprite;
            komponent.znak.preserveAspect = true;
            komponent.znak.raycastTarget = false;

            RectTransform znakRect = komponent.znak.GetComponent<RectTransform>();
            znakRect.anchorMin = new Vector2(0.5f, 0.5f);
            znakRect.anchorMax = new Vector2(0.5f, 0.5f);
            znakRect.pivot = new Vector2(0.5f, 0.5f);
            znakRect.sizeDelta = new Vector2(62f, 62f);
            znakRect.anchoredPosition = Vector2.zero;

            komponent.znakRect = znakRect;

            // Dodanie komponentu Outline dla znaku bonusu
            Outline znakOutline = znakObj.AddComponent<Outline>();
            znakOutline.effectColor = new Color(0f, 0f, 0f, 0.75f);
            znakOutline.effectDistance = new Vector2(1.2f, -1.2f);
            znakOutline.useGraphicAlpha = true;

            // Licznik (na wierzchu, z Outline)
            GameObject licznikObj = new GameObject("Licznik");
            licznikObj.transform.SetParent(tloRect, false);
            komponent.licznik = licznikObj.AddComponent<Text>();
            komponent.licznik.font = czcionka;
            komponent.licznik.fontSize = 30;
            komponent.licznik.fontStyle = FontStyle.Bold;
            komponent.licznik.alignment = TextAnchor.MiddleCenter;
            komponent.licznik.color = Color.white;
            komponent.licznik.raycastTarget = false;
            komponent.licznik.text = "";

            // Dodanie komponentu Outline dla licznika
            Outline outline = licznikObj.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            outline.useGraphicAlpha = true;

            RectTransform licznikRect = komponent.licznik.GetComponent<RectTransform>();
            licznikRect.anchorMin = Vector2.zero;
            licznikRect.anchorMax = Vector2.one;
            licznikRect.pivot = new Vector2(0.5f, 0.5f);
            licznikRect.sizeDelta = Vector2.zero;
            licznikRect.anchoredPosition = Vector2.zero;

            komponent.poprzedniAktywny = false;
            komponent.poprzedniUlamek = -1f;
            komponent.poprzedniaLiczba = -1;

            return komponent;
        }

        public void Ustaw(bool aktywny, float ulamek, int liczba, Color kolorAktywny, Color kolorNieaktywny, Color kolorZnaku, Color kolorZnakuNieaktywnego)
        {
            bool zmienionoAktywny = !zainicjowany || aktywny != poprzedniAktywny;
            zainicjowany = true;
            bool zmienionoLiczbe = liczba != poprzedniaLiczba;

            if (zmienionoAktywny)
            {
                tlo.color = aktywny ? new Color(kolorAktywny.r, kolorAktywny.g, kolorAktywny.b, 0.30f) : kolorNieaktywny;
                wypelnienie.color = new Color(0.08f, 0.08f, 0.10f, 0.45f);
                licznik.enabled = aktywny && liczba > 0;
                if (!aktywny)
                {
                    wypelnienie.fillAmount = 0f;
                }
            }

            if (aktywny)
            {
                wypelnienie.fillAmount = ulamek;
                znak.color = Color.white;
            }

            if (zmienionoLiczbe)
            {
                licznik.text = LogikaBonusow.TekstLiczby(liczba);
            }

            poprzedniAktywny = aktywny;
            poprzedniUlamek = ulamek;
            poprzedniaLiczba = liczba;
        }

        public void UstawPrzesuniecieZnaku(Vector2 przesuniecie)
        {
            znakRect.anchoredPosition = przesuniecie;
        }
    }
}
