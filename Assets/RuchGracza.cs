using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RuchGracza : MonoBehaviour
{
    public float predkoscBiegu = 8f;
    public float czuloscPrzesuwania = 0.015f;
    public float limitDrogi = 2.5f;

    [Header("Kamienie blokujace droge")]
    public string tagKamienia = "Kamien";
    public float polowaSzerokosciGracza = 0.5f;
    public float polowaDlugosciGracza = 0.5f;

    private Collider[] kamienie;

    void Start()
    {
        // Zbieramy wszystkie kamienie znajdujace sie na drodze
        GameObject[] obiekty = GameObject.FindGameObjectsWithTag(tagKamienia);
        var lista = new List<Collider>();
        foreach (GameObject obiekt in obiekty)
        {
            Collider collider = obiekt.GetComponent<Collider>();
            if (collider != null)
            {
                lista.Add(collider);
            }
        }
        kamienie = lista.ToArray();
    }

    void Update()
    {
        // 1. Sterowanie dotykiem (telefon) lub myszką (komputer)
        float przesuniecieX = 0f;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            przesuniecieX = Touchscreen.current.primaryTouch.delta.ReadValue().x * czuloscPrzesuwania;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            przesuniecieX = Mouse.current.delta.ReadValue().x * czuloscPrzesuwania;
        }

        // 2. Przesunięcie w lewo/prawo z blokadą wypadnięcia z drogi
        // (przesuniecie w bok dziala nawet przy zderzeniu z kamieniem)
        Vector3 nowaPozycja = transform.position;
        nowaPozycja.x = Mathf.Clamp(nowaPozycja.x + przesuniecieX, -limitDrogi, limitDrogi);

        // 3. Automatyczny bieg do przodu — zatrzymany, jesli gracz
        // natrafil na kamien i nadal zachodzi na niego szerokoscia
        float doceloweZ = nowaPozycja.z + predkoscBiegu * Time.deltaTime;
        if (!BlokadaPrzezKamien(nowaPozycja.x, doceloweZ))
        {
            nowaPozycja.z = doceloweZ;
        }

        transform.position = nowaPozycja;
    }

    // Sprawdza, czy gracz o pozycji X i docelowej pozycji Z przoduje w kamien
    bool BlokadaPrzezKamien(float pozycjaX, float doceloweZ)
    {
        if (kamienie == null)
        {
            return false;
        }

        float przodGracza = doceloweZ + polowaDlugosciGracza;
        float tylGracza = transform.position.z - polowaDlugosciGracza;

        foreach (Collider kamien in kamienie)
        {
            if (kamien == null)
            {
                continue;
            }

            Bounds obrys = kamien.bounds;

            // Czy gracz zachodzi na kamien od strony X (lewo/prawo)
            bool zachodziSzerokoscia =
                pozycjaX + polowaSzerokosciGracza > obrys.min.x &&
                pozycjaX - polowaSzerokosciGracza < obrys.max.x;

            // Czy kamien jest na wysokosci gracza lub przed nim (os Z)
            bool kamienPrzedLubObokGracza =
                przodGracza >= obrys.min.z &&
                tylGracza <= obrys.max.z;

            if (zachodziSzerokoscia && kamienPrzedLubObokGracza)
            {
                return true;
            }
        }

        return false;
    }
}
