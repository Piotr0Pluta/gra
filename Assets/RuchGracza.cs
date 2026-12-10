using UnityEngine;
using UnityEngine.InputSystem;

public class RuchGracza : MonoBehaviour
{
    public float predkoscBiegu = 8f;
    public float czuloscPrzesuwania = 0.015f;
    public float limitDrogi = 2.5f;

    void Update()
    {
        // 1. Automatyczny bieg do przodu
        transform.Translate(Vector3.forward * predkoscBiegu * Time.deltaTime);

        // 2. Sterowanie dotykiem (telefon) lub myszką (komputer)
        float przesuniecieX = 0f;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            przesuniecieX = Touchscreen.current.primaryTouch.delta.ReadValue().x * czuloscPrzesuwania;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            przesuniecieX = Mouse.current.delta.ReadValue().x * czuloscPrzesuwania;
        }

        // 3. Przesunięcie w lewo/prawo z blokadą wypadnięcia z drogi
        Vector3 nowaPozycja = transform.position;
        nowaPozycja.x = Mathf.Clamp(nowaPozycja.x + przesuniecieX, -limitDrogi, limitDrogi);
        transform.position = nowaPozycja;
    }
}
