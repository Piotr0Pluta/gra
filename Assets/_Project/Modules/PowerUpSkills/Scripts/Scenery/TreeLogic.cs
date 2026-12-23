using UnityEngine;
using Game.Scenery;

// Pure tree logic – no MonoBehaviour, zero allocation
public static class TreeLogic
{
    public static float MinX(float halfRoad, float margin)
    {
        return halfRoad + margin;
    }

    public static float MaxX(float halfRoad, float margin, float stripWidth)
    {
        return halfRoad + margin + stripWidth;
    }

    public static float ClampXOutsideRoad(float x, float side, float minX)
    {
        // side = -1 (left) or +1 (right)
        float absX = Mathf.Abs(x);
        if (absX < minX)
        {
            return side * minX;
        }
        return x;
    }

    public static int TreeCountInCluster(ref System.Random random, int min, int max)
    {
        if (min <= 0) min = 1;
        if (max < min) max = min;
        return random.Next(min, max + 1);
    }

    public static int PickVariant(float randomValue, float[] cumulativeWeights)
    {
        if (cumulativeWeights == null || cumulativeWeights.Length == 0)
        {
            return 0;
        }

        for (int i = 0; i < cumulativeWeights.Length; i++)
        {
            if (randomValue <= cumulativeWeights[i])
            {
                return i;
            }
        }

        return cumulativeWeights.Length - 1;
    }

    public static Vector2 DrawVectorInside(ref System.Random random, float radius)
    {
        // Generates point in circle without allocation
        float a = 2f * Mathf.PI * (float)random.NextDouble();
        float r = radius * Mathf.Sqrt((float)random.NextDouble());
        return new Vector2(r * Mathf.Cos(a), r * Mathf.Sin(a));
    }

    public static Vector3 DrawPointInCluster(ref System.Random random, Vector3 centerPoint, float radius)
    {
        Vector2 randomVector = DrawVectorInside(ref random, radius);
        return new Vector3(centerPoint.x + randomVector.x, centerPoint.y, centerPoint.z + randomVector.y);
    }
}
