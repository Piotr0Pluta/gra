using UnityEngine;

// Czysta matematyka rytmu biegu: z fazy cyklu (0..1) wynikaja katy stawow,
// wychylenia tuluwia i uniesienie miednicy. Brak MonoBehaviour i brak
// odnosnikow do obiektow sceny, wiec kazda funkcje da sie testowac
// jednostkowo w Assets/Tests. Nowe, bardziej zlozone wzorce ruchu
// (skok, zwrot, pochyl) dopisujemy jako kolejne funkcje w tym pliku.
public static class RytmBiegu
{
    public const float DomyslnaCzestotliwosc = 1.6f;   // pełnych cykli na sekunde
    public const float DomyslnaAmplitudaUda = 50f;     // stopnie
    public const float DomyslnaAmplitudaRamion = 35f;  // stopnie
    public const float PrzesunieciePolCyklu = 0.5f;    // lewa/prawa strona ciala

    public static float NormalizujFaze(float faza)
    {
        return faza - Mathf.Floor(faza);
    }

    // Dodatni kat = wykrok nogi do przodu. Lewa i prawa strona pracuja
    // z przesunieciem o pol cyklu (patrz PrzesunieciePolCyklu).
    public static float KatUda(float faza, float amplitudaStopni)
    {
        float amplituda = Mathf.Clamp(amplitudaStopni, 5f, 70f);
        float f = NormalizujFaze(faza);
        return amplituda * Mathf.Sin(2f * Mathf.PI * f);
    }

    // Kolano zgina sie tylko w jedna strone (w tył), nigdy w przklad.
    public static float KatKolana(float faza)
    {
        float f = NormalizujFaze(faza);
        float wyprostDoZgiecia = Mathf.Max(0f, -Mathf.Sin(2f * Mathf.PI * f));
        return 15f + 65f * wyprostDoZgiecia;
    }

    // Ramie tej samej strony pracuje w przeciwfazie do jej uda.
    public static float KatRamienia(float faza, float amplitudaStopni)
    {
        float amplituda = Mathf.Clamp(amplitudaStopni, 5f, 60f);
        return -KatUda(faza, amplituda);
    }

    // Przedramie biegnacego jest zawsyze przynajmniej lekko zgiête.
    public static float KatPrzedramienia(float faza)
    {
        float f = NormalizujFaze(faza);
        return 60f + 30f * Mathf.Max(0f, Mathf.Sin(2f * Mathf.PI * f));
    }

    // Delikatny boczny przechyl tuluwia, dwa wychylenia na jeden cykl.
    public static float PrzechylTuluvia(float faza)
    {
        float f = NormalizujFaze(faza);
        return 5f * Mathf.Sin(4f * Mathf.PI * f);
    }

    // Pionowy "bob" miednicy (metry), rowniez dwa razy na cykl.
    public static float WzniosMiednicy(float faza)
    {
        float f = NormalizujFaze(faza);
        return 0.05f * Mathf.Cos(4f * Mathf.PI * f);
    }
}
