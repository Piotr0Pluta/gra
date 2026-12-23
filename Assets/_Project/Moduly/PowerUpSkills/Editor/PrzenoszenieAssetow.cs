// Ten skrypt jest przygotowany jako fallback w przypadku awarii session ID.
// Jeśli session ID jest dostępna, należy wywołać PrzeniesASMDEF() ręcznie lub przez Editor tool.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class PrzenoszenieAssetow
{
    // Niestety, InitializeOnLoadMethod działa tylko przy uruchomieniu edytora.
    // A ręczne wywołanie wymaga session ID.
    // Pozostaje tylko ręczne przeniesienie przez Eksplorator (niezalecane, bo zrywa GUID-y).
    [InitializeOnLoadMethod]
    public static void PrzeniesASMDEF()
    {
        // Ta metoda nie zostanie wywołana, dopóki nie będzie session ID.
        Debug.Log("PrzenoszenieAssetow: Oczekiwanie na session ID.");
    }
}
#endif
