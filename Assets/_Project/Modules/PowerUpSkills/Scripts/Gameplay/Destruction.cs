using UnityEngine;

// Helper, mode-aware object destruction: in Play mode normal
// Destroy, in Editor mode DestroyImmediate (e.g., for editor tests
// and MCP tools calling game methods without starting Play).
public static class Destruction
{
    public static void DestroyObject(Object target)
    {
        if (target == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Object.Destroy(target);
        }
        else
        {
            Object.DestroyImmediate(target);
        }
    }
}
