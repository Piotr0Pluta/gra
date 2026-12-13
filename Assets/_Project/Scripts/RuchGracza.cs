using UnityEngine;
using UnityEngine.InputSystem;
using Game.Przeszkody;

public class RuchGracza : MonoBehaviour
{
    public float czuloscPrzesuwania = 0.015f;
    public float limitDrogi = 2.5f;
    public float polowaSzerokosciGracza = 0.5f;
    public float polowaDlugosciGracza = 0.5f;
    public int startoweZycia = LogikaGry.StartoweZycia;

    // Stan gry odczytywany przez HUD, MenuGry i system bonusow
    public int Zycia { get; private set; }
    public float Czas { get; private set; }
    public int Punkty { get; private set; }
    public bool KoniecGry { get; private set; }

    // Bonusy gracza (amunicja, ochrona zycia, spowolnienie toru)
    public StanBonusow Bonusy { get; private set; }

    void Start()
    {
        Bonusy = GetComponent<StanBonusow>();
        if (Bonusy == null)
        {
            Bonusy = gameObject.AddComponent<StanBonusow>();
        }

        ResetStanu();
    }

    // Wywolywane na poczatku gry oraz przez przycisk "Rozpocznij ponownie"
    public void ResetStanu()
    {
        Zycia = startoweZycia;
        Czas = 0f;
        Punkty = 0;
        KoniecGry = false;

        if (Bonusy != null)
        {
            Bonusy.ResetStanu();
        }
    }

    // Punkt za kazdy kamien, ktory przelecial kolo gracza bez zderzenia
    public void DodajPunkt(Kamien kamien, KonfiguracjaKamieni konfiguracja)
    {
        Punkty = LogikaGry.PunktyZaOminietyKamien(Punkty, kamien.IndeksWariantu, konfiguracja);
    }

    // Punkty bonusowe za kamien zniszczony pociskiem pistoletu
    public void DodajPunktyZaZniszczonyKamien(Kamien kamien)
    {
        Punkty += LogikaBonusow.PunktyZaZniszczonyKamien(kamien);
    }

    void Update()
    {
        // Gracz biegnie w miejscu - tylko sterowanie w lewo/prawo
        float przesuniecieX = 0f;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            przesuniecieX = Touchscreen.current.primaryTouch.delta.ReadValue().x * czuloscPrzesuwania;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            przesuniecieX = Mouse.current.delta.ReadValue().x * czuloscPrzesuwania;
        }

        Vector3 nowaPozycja = transform.position;
        nowaPozycja.x = Mathf.Clamp(nowaPozycja.x + przesuniecieX, -limitDrogi, limitDrogi);
        transform.position = nowaPozycja;

        // Po utracie wszystkich zyc czas przetrwania przestaje plynac
        if (KoniecGry)
        {
            return;
        }

        Czas += Time.deltaTime;

        // Zderzenie z kamieniem: przy aktywnej ochronie zycia kamien
        // znika bez utraty zycia; w przeciwnym razie kosztuje jedno zycie.
        for (int i = RejestrKamieni.Aktywne.Count - 1; i >= 0; i--)
        {
            Kamien kamien = RejestrKamieni.Aktywne[i];
            if (kamien == null)
            {
                continue;
            }

            if (LogikaGry.CzyZderzenieKamieniaZGraczem(
                    kamien.SrodekKolizji,
                    kamien.RozmiarKolizji,
                    transform.position.x,
                    transform.position.z,
                    polowaSzerokosciGracza,
                    polowaDlugosciGracza))
            {
                bool ochrona = Bonusy != null && Bonusy.OchronaAktywna;

                if (!ochrona)
                {
                    Zycia = LogikaGry.UtrataZycia(Zycia);

                    if (LogikaGry.CzyKoniecGry(Zycia))
                    {
                        KoniecGry = true;
                    }
                }

                kamien.Zwolnij();
                break;
            }
        }
    }
}
