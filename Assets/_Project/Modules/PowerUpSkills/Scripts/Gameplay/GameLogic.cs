using System.Globalization;
using System.Text;
using UnityEngine;
using Game.Obstacles;

// Pure game logic, separated from MonoBehaviour - this allows it to be
// unit tested in the Assets/Tests directory.
public static class GameLogic
{
    public const int StartingLives = 3;

    // Collision detection based on stone center and scale.
    // Intentionally NOT using Collider.bounds here - bounds of a fresh collider
    // can be empty until the first physics step, causing "false" collisions.
    // Position and transform scale are always current.
    public static bool IsStoneCollidingWithPlayer(
        Vector3 stoneCenter,
        Vector3 stoneScale,
        float playerX,
        float playerZ,
        float playerHalfWidth,
        float playerHalfLength)
    {
        float stoneHalfWidth = Mathf.Abs(stoneScale.x) * 0.5f;
        float stoneHalfLength = Mathf.Abs(stoneScale.z) * 0.5f;

        bool overlapsWidth =
            Mathf.Abs(stoneCenter.x - playerX) <= playerHalfWidth + stoneHalfWidth;

        bool overlapsLength =
            Mathf.Abs(stoneCenter.z - playerZ) <= playerHalfLength + stoneHalfLength;

        return overlapsWidth && overlapsLength;
    }

    // Variant with bounds (Bounds) kept for unit tests
    // and potential future sources of bounds.
    public static bool IsStoneCollidingWithPlayer(
        Bounds stoneBounds,
        float playerX,
        float playerZ,
        float playerHalfWidth,
        float playerHalfLength)
    {
        return IsStoneCollidingWithPlayer(
            stoneBounds.center,
            stoneBounds.size,
            playerX,
            playerZ,
            playerHalfWidth,
            playerHalfLength);
    }

    public static int LoseLife(int currentLives)
    {
        return Mathf.Max(0, currentLives - 1);
    }

    public static bool IsGameOver(int currentLives)
    {
        return currentLives <= 0;
    }

    public static int PointsForDodgedStone(int currentPoints, int variantIndex, StoneConfig config)
    {
        if (config == null || config.variants == null || variantIndex < 0 || variantIndex >= config.variants.Length)
        {
            return currentPoints + 1;
        }
        return currentPoints + config.variants[variantIndex].points;
    }

    public static int PointsForCoin(int currentPoints, Game.Data.CoinConfig config)
    {
        if (config == null)
        {
            return currentPoints + 200;
        }
        return currentPoints + config.PointsPerCoin;
    }

    public static string PointsText(int currentPoints)
    {
        return "Punkty: " + currentPoints;
    }

    // "01:07.3" - minutes:seconds.tenths (always decimal point,
    // regardless of system culture, e.g. Polish comma)
    public static string FormatTime(float seconds)
    {
        float clamped = Mathf.Max(0f, seconds);
        int minutes = (int)(clamped / 60f);
        float remainingSeconds = clamped - minutes * 60f;
        return string.Format(
            System.Globalization.CultureInfo.InvariantCulture,
            "{0:00}:{1:00.0}",
            minutes,
            remainingSeconds);
    }

    // List of lives in heart form, e.g. "Lives: ♥ ♥ ·" (dot = lost)
    public static string LivesText(int currentLives, int maxLives)
    {
        var sb = new StringBuilder("Zycia: ");
        for (int i = 0; i < maxLives; i++)
        {
            sb.Append(i < currentLives ? "\u2665 " : "\u00B7 ");
        }
        return sb.ToString().TrimEnd();
    }
}
