using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Retire l'ancien prototype du Level 2 (scène, scripts, prefabs, sprites), remplacé par Assets/_Project.
    /// Les fichiers partent dans la corbeille du système : ils restent récupérables.
    /// </summary>
    public static class LegacyLevel2Cleanup
    {
        private static readonly string[] LegacyPaths =
        {
            "Assets/Scenes/Level2.unity",
            "Assets/scripts",
            "Assets/prefabs",
            "Assets/sprites",
        };

        public static void Run()
        {
            var existing = new List<string>();
            foreach (string path in LegacyPaths)
            {
                if (AssetDatabase.LoadMainAssetAtPath(path) != null || AssetDatabase.IsValidFolder(path))
                {
                    existing.Add(path);
                }
            }

            if (existing.Count == 0)
            {
                return;
            }

            var failed = new List<string>();
            if (!AssetDatabase.MoveAssetsToTrash(existing.ToArray(), failed))
            {
                Debug.LogWarning("[LegacyLevel2Cleanup] Non supprimés : " + string.Join(", ", failed));
            }

            Debug.Log("[LegacyLevel2Cleanup] Ancien prototype déplacé vers la corbeille : " + string.Join(", ", existing));
        }
    }
}
