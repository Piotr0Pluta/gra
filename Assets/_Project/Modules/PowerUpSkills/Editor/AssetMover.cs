// This script is prepared as fallback in case session ID fails.
// If session ID is available, call MoveAsmdef() manually or via Editor tool.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class AssetMover
{
    // Unfortunately, InitializeOnLoadMethod only runs when editor starts.
    // Manual invocation requires session ID.
    // Only manual move via Explorer remains (not recommended, breaks GUIDs).
    [InitializeOnLoadMethod]
    public static void MoveAsmdef()
    {
        // This method will not be called until session ID is available.
        Debug.Log("AssetMover: Waiting for session ID.");
    }
}
#endif
