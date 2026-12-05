using UnityEditor;
using UnityEngine;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Déclare les Sorting Layers, les layers physiques et le tri sur l'axe Y du Renderer 2D.
    /// N'écrase jamais un layer déjà utilisé sous un autre nom.
    /// </summary>
    public static class ProjectLayersSetup
    {
        private const string TagManagerPath = "ProjectSettings/TagManager.asset";
        private const string Renderer2DPath = "Assets/Settings/Renderer2D.asset";
        private const int CustomAxisSortMode = 3; // TransparencySortMode.CustomAxis

        public static bool Apply()
        {
            Object tagManagerAsset = AssetDatabase.LoadAllAssetsAtPath(TagManagerPath)[0];
            var tagManager = new SerializedObject(tagManagerAsset);
            bool ok = EnsurePhysicsLayer(tagManager, PhysicsLayers.Player, PhysicsLayers.PlayerName)
                      & EnsurePhysicsLayer(tagManager, PhysicsLayers.Walls, PhysicsLayers.WallsName)
                      & EnsurePhysicsLayer(tagManager, PhysicsLayers.Interactable, PhysicsLayers.InteractableName)
                      & EnsurePhysicsLayer(tagManager, PhysicsLayers.Hazard, PhysicsLayers.HazardName)
                      & EnsurePhysicsLayer(tagManager, PhysicsLayers.Pushable, PhysicsLayers.PushableName);
            EnsureSortingLayers(tagManager);
            tagManager.ApplyModifiedPropertiesWithoutUndo();

            ConfigureYSorting();
            return ok;
        }

        private static bool EnsurePhysicsLayer(SerializedObject tagManager, int index, string name)
        {
            SerializedProperty layer = tagManager.FindProperty("layers").GetArrayElementAtIndex(index);
            if (string.IsNullOrEmpty(layer.stringValue))
            {
                layer.stringValue = name;
                return true;
            }

            if (layer.stringValue == name)
            {
                return true;
            }

            Debug.LogError($"[ProjectLayersSetup] Le layer {index} est déjà utilisé par « {layer.stringValue} » ; « {name} » non créé.");
            return false;
        }

        // Ajoute les Sorting Layers manquants à la suite de « Default », dans l'ordre défini par SortingLayers.Ordered.
        private static void EnsureSortingLayers(SerializedObject tagManager)
        {
            SerializedProperty layers = tagManager.FindProperty("m_SortingLayers");
            foreach (string name in SortingLayers.Ordered)
            {
                if (FindSortingLayer(layers, name) >= 0)
                {
                    continue;
                }

                int index = layers.arraySize;
                layers.InsertArrayElementAtIndex(index);
                SerializedProperty entry = layers.GetArrayElementAtIndex(index);
                entry.FindPropertyRelative("name").stringValue = name;
                entry.FindPropertyRelative("uniqueID").uintValue = (uint)Random.Range(1, int.MaxValue);
                entry.FindPropertyRelative("locked").boolValue = false;
            }
        }

        private static int FindSortingLayer(SerializedProperty layers, string name)
        {
            for (int i = 0; i < layers.arraySize; i++)
            {
                if (layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name)
                {
                    return i;
                }
            }

            return -1;
        }

        // Vue 3/4 : ce qui est plus bas à l'écran passe devant.
        private static void ConfigureYSorting()
        {
            Object renderer = AssetDatabase.LoadMainAssetAtPath(Renderer2DPath);
            if (renderer == null)
            {
                Debug.LogWarning("[ProjectLayersSetup] Renderer2D introuvable : tri sur l'axe Y non configuré.");
                return;
            }

            var serialized = new SerializedObject(renderer);
            serialized.FindProperty("m_TransparencySortMode").intValue = CustomAxisSortMode;
            serialized.FindProperty("m_TransparencySortAxis").vector3Value = Vector3.up;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(renderer);
        }
    }
}
