using UnityEngine;
using Game.Przeszkody;

// Typy bonusow pojawiajacych sie na drodze.
public enum TypBonusu
{
    Pistolet,      // amunicja do strzelania w kamienie
    OchronaZycia,  // przez 15 s zderzenie z kamieniem nie kosztuje zycia
    Spowolnienie   // przez 10 s kamienie leca 2x wolniej
}

// Czysta logika bonusow - bez MonoBehaviour, w pelni testowalna
// jednostkowo w Assets/Tests.
public static class LogikaBonusow
{
    public const int AmunicjaZaBonus = 3;   // naboi za jedno podniesienie pistoletu
    public const int MaksAmunicji = 12;     // limit kumulacji amunicji
    public const float CzasOchronyZycia = 15f;
    public const float CzasSpowolnieniaToru = 10f;
    public const float MnoznikSpowolnienia = 0.5f; // tory leca 2x wolniej

    public static int PunktyZaZniszczonyKamien(Kamien kamien)
    {
        return kamien != null ? kamien.Punkty : 25;
    }

    public static int DodajAmunicje(int aktualna, int ile = AmunicjaZaBonus)
    {
        return Mathf.Min(MaksAmunicji, aktualna + ile);
    }

    public static int ZuzyjNaboj(int aktualna)
    {
        return Mathf.Max(0, aktualna - 1);
    }

    public static float ZmniejszCzas(float pozostalo, float deltaCzasu)
    {
        return Mathf.Max(0f, pozostalo - deltaCzasu);
    }

    public static bool CzyAktywny(float pozostalo)
    {
        return pozostalo > 0f;
    }

    public static float PredkoscToru(float bazowa, bool spowolnienieAktywne)
    {
        return spowolnienieAktywne ? bazowa * MnoznikSpowolnienia : bazowa;
    }

    // Czy pocisk o danym srodku i promieniu trafil w kamien
    // o danym srodku i skali (osie X i Z wystarcza w tej grze).
    public static bool CzyPociskTrafia(
        Vector3 srodekPocisku,
        Vector3 srodekKamienia,
        Vector3 skalaKamienia,
        float promienPocisku)
    {
        float polowaSzerokosciKamienia = Mathf.Abs(skalaKamienia.x) * 0.5f;
        float polowaDlugosciKamienia = Mathf.Abs(skalaKamienia.z) * 0.5f;

        bool wSzerokosci =
            Mathf.Abs(srodekPocisku.x - srodekKamienia.x) <= polowaSzerokosciKamienia + promienPocisku;
        bool wDlugosci =
            Mathf.Abs(srodekPocisku.z - srodekKamienia.z) <= polowaDlugosciKamienia + promienPocisku;

        return wSzerokosci && wDlugosci;
    }

    // Tekst na zegarze ikony bonusu: pelne zostajace sekundy.
    public static string TekstPozostalychSekund(float pozostalo)
    {
        return TekstLiczby(Mathf.CeilToInt(pozostalo));
    }

    // Nowe metody dla HUD
    public static float UlamekPozostalegoCzasu(float pozostalo, float calkowity)
    {
        if (calkowity <= 0f)
        {
            return 0f;
        }
        return Mathf.Clamp01(pozostalo / calkowity);
    }

    public static float UlamekPozostalegoCzasu(float pozostalo, float calkowity, float czasMaksymalny)
    {
        if (czasMaksymalny <= 0f)
        {
            return 0f;
        }
        return Mathf.Clamp01(pozostalo / czasMaksymalny);
    }

    public static float UlamekAmunicji(int amunicja)
    {
        return Mathf.Clamp01((float)amunicja / MaksAmunicji);
    }

    private static readonly string[] TekstyLiczb = GenerateTekstyLiczb();

    private static string[] GenerateTekstyLiczb()
    {
        string[] wynik = new string[100];
        for (int i = 0; i < 100; i++)
        {
            wynik[i] = i.ToString();
        }
        return wynik;
    }

    public static string TekstLiczby(int wartosc)
    {
        if (wartosc >= 0 && wartosc < TekstyLiczb.Length)
        {
            return TekstyLiczb[wartosc];
        }
        return wartosc.ToString();
    }

    // Liczba pod-krokow ruchu pocisku, zaden nie moze byc dluzszy niz
    // maksKrok - dzieki temu pocisk nie "przeskoczy" kamienia w dlugiej
    // klatce (przeciwko-przeskokowe probkowanie toru).
    public static int LiczbaPodkrokowRuchu(float dystans, float maksKrok)
    {
        if (maksKrok <= 0f || dystans <= maksKrok)
        {
            return 1;
        }

        return Mathf.CeilToInt(dystans / maksKrok);
    }
}
