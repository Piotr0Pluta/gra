using UnityEngine;
using UnityEngine.InputSystem;

public class RuchGracza : MonoBehaviour
{
    public float czuloscPrzesuwania = 0.015f;
    public float limitDrogi = 2.5f;
    public float polowaSzerokosciGracza = 0.5f;
    public float polowaDlugosciGracza = 0.5f;
    public int startoweZycia = LogikaGry.StartoweZycia;
    public string tagKamienia = "Kamien";

    // Stan gry odczytywany przez HUD (licznik czasu i lista zyc)
    public int Zycia { get; private set; }
    public float Czas { get; private set; }
    public bool KoniecGry { get; private set; }

    void Start()
    {
        Zycia = startoweZycia;
        Czas = 0f;
        KoniecGry = false;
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

        // Uderzenie w kamien kosztuje jedno zycie; trafiony kamien znika,
        // zeby nie zabieral zycia w kazdej klatce. Pozycje i skale czytamy
        // z transformu (a nie z Collider.bounds), bo bounds nowego
        // kolidera bywaja puste do pierwszego kroku fizyki.
        GameObject[] kamienie = GameObject.FindGameObjectsWithTag(tagKamienia);
        foreach (GameObject kamien in kamienie)
        {
            Transform t = kamien.transform;

            if (LogikaGry.CzyZderzenieKamieniaZGraczem(
                    t.position,
                    t.lossyScale,
                    transform.position.x,
                    transform.position.z,
                    polowaSzerokosciGracza,
                    polowaDlugosciGracza))
            {
                Zycia = LogikaGry.UtrataZycia(Zycia);
                Destroy(kamien);

                if (LogikaGry.CzyKoniecGry(Zycia))
                {
                    KoniecGry = true;
                }
                break;
            }
        }
    }
}
