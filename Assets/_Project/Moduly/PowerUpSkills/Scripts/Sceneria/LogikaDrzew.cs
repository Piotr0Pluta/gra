using UnityEngine;
using Game.Sceneria;

// Czysta logika drzew – bez MonoBehaviour, zero alokacji
public static class LogikaDrzew
{
    public static float MinimalnyX(float polowaDrogi, float margines)
    {
        return polowaDrogi + margines;
    }

    public static float MaxX(float polowaDrogi, float margines, float szerokoscPasa)
    {
        return polowaDrogi + margines + szerokoscPasa;
    }

    public static float ClampXPozaDroga(float x, float strona, float minX)
    {
        // strona = -1 (lewa) lub +1 (prawa)
        float absX = Mathf.Abs(x);
        if (absX < minX)
        {
            return strona * minX;
        }
        return x;
    }

    public static int LiczbaDrzewWSkupisku(ref System.Random los, int min, int max)
    {
        if (min <= 0) min = 1;
        if (max < min) max = min;
        return los.Next(min, max + 1);
    }

    public static int WybierzWariant(float losowa, float[] sumyWag)
    {
        if (sumyWag == null || sumyWag.Length == 0)
        {
            return 0;
        }

        for (int i = 0; i < sumyWag.Length; i++)
        {
            if (losowa <= sumyWag[i])
            {
                return i;
            }
        }

        return sumyWag.Length - 1;
    }

    public static Vector2 LosujWektorWewntrz(ref System.Random los, float promien)
    {
        // Generuje punkt w kole bez alokacji
        float a = 2f * Mathf.PI * (float)los.NextDouble();
        float r = promien * Mathf.Sqrt((float)los.NextDouble());
        return new Vector2(r * Mathf.Cos(a), r * Mathf.Sin(a));
    }

    public static Vector3 LosujPunktWSkupisku(ref System.Random los, Vector3 punktCentralny, float promien)
    {
        Vector2 losowyWektor = LosujWektorWewntrz(ref los, promien);
        return new Vector3(punktCentralny.x + losowyWektor.x, punktCentralny.y, punktCentralny.z + losowyWektor.y);
    }
}
