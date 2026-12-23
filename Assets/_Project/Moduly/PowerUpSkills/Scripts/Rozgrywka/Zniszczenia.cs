using UnityEngine;

// Pomocnicze, trybo-swiadome niszczenie obiektow: w Play mode zwykle
// Destroy, w trybie edycji DestroyImmediate (np. dla testow edytorskich
// i narzedzi MCP wywolywujacych metody gry bez uruchamiania Play).
public static class Zniszczenia
{
    public static void Obiekt(Object cel)
    {
        if (cel == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Object.Destroy(cel);
        }
        else
        {
            Object.DestroyImmediate(cel);
        }
    }
}
