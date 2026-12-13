using System.Globalization;
using System.Text;
using UnityEngine;
using Game.Przeszkody;

// Czysta logika gry, oddzielona od MonoBehaviour - dzieki temu mozna ja
// testowac jednostkowo w katalogu Assets/Tests.
public static class LogikaGry
{
    public const int StartoweZycia = 3;

    // Wykrywanie zderzenia na podstawie srodka i skali kamienia.
    // Celowo NIE uzywamy tu Collider.bounds - bounds swiezego kolidera
    // bywaja puste do pierwszego kroku fizyki, co dawalo zderzenia
    // "z daleka". Pozycja i skala transformu sa zawsze aktualne.
    public static bool CzyZderzenieKamieniaZGraczem(
        Vector3 srodekKamienia,
        Vector3 skalaKamienia,
        float xGracza,
        float zGracza,
        float polowaSzerokosciGracza,
        float polowaDlugosciGracza)
    {
        float polowaSzerokosciKamienia = Mathf.Abs(skalaKamienia.x) * 0.5f;
        float polowaDlugosciKamienia = Mathf.Abs(skalaKamienia.z) * 0.5f;

        bool zachodziSzerokoscia =
            Mathf.Abs(srodekKamienia.x - xGracza) <= polowaSzerokosciGracza + polowaSzerokosciKamienia;

        bool zachodziDlugoscia =
            Mathf.Abs(srodekKamienia.z - zGracza) <= polowaDlugosciGracza + polowaDlugosciKamienia;

        return zachodziSzerokoscia && zachodziDlugoscia;
    }

    // Wariant z obrysem (Bounds) pozostawiony dla testow jednostkowych
    // oraz ewentualnych przyszlych zrodel obrysu.
    public static bool CzyZderzenieKamieniaZGraczem(
        Bounds obrysKamienia,
        float xGracza,
        float zGracza,
        float polowaSzerokosciGracza,
        float polowaDlugosciGracza)
    {
        return CzyZderzenieKamieniaZGraczem(
            obrysKamienia.center,
            obrysKamienia.size,
            xGracza,
            zGracza,
            polowaSzerokosciGracza,
            polowaDlugosciGracza);
    }

    public static int UtrataZycia(int aktualneZycia)
    {
        return Mathf.Max(0, aktualneZycia - 1);
    }

    public static bool CzyKoniecGry(int aktualneZycia)
    {
        return aktualneZycia <= 0;
    }

    public static int PunktyZaOminietyKamien(int aktualnePunkty, int indeksWariantu, KonfiguracjaKamieni konfiguracja)
    {
        if (konfiguracja == null || konfiguracja.warianty == null || indeksWariantu < 0 || indeksWariantu >= konfiguracja.warianty.Length)
        {
            return aktualnePunkty + 1;
        }
        return aktualnePunkty + konfiguracja.warianty[indeksWariantu].punkty;
    }

    public static string TekstPunktow(int aktualnePunkty)
    {
        return "Punkty: " + aktualnePunkty;
    }

    // "01:07.3" - minuty:sekundy.dziesiate (zawsze kropka dziesietna,
    // niezaleznie od kultury systemu, np. polskiego przecinka)
    public static string FormatCzasu(float sekundy)
    {
        float clamped = Mathf.Max(0f, sekundy);
        int minuty = (int)(clamped / 60f);
        float resztaSekund = clamped - minuty * 60f;
        return string.Format(
            System.Globalization.CultureInfo.InvariantCulture,
            "{0:00}:{1:00.0}",
            minuty,
            resztaSekund);
    }

    // Lista zyc w formie serduszek, np. "Zycia: ♥ ♥ ·" (kropka = stracone)
    public static string TekstZyc(int aktualneZycia, int maksZycia)
    {
        var sb = new StringBuilder("Zycia: ");
        for (int i = 0; i < maksZycia; i++)
        {
            sb.Append(i < aktualneZycia ? "\u2665 " : "\u00B7 ");
        }
        return sb.ToString().TrimEnd();
    }
}
