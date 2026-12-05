using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.EditorTools
{
    /// <summary>Écriture de champs [SerializeField] privés depuis les outils de construction.</summary>
    internal static class Ser
    {
        public static void Ref(Object target, string field, Object value) => Edit(target, field, p => p.objectReferenceValue = value);
        public static void Float(Object target, string field, float value) => Edit(target, field, p => p.floatValue = value);
        public static void Int(Object target, string field, int value) => Edit(target, field, p => p.intValue = value);
        public static void Bool(Object target, string field, bool value) => Edit(target, field, p => p.boolValue = value);
        public static void Str(Object target, string field, string value) => Edit(target, field, p => p.stringValue = value);
        public static void Enum(Object target, string field, int value) => Edit(target, field, p => p.enumValueIndex = value);
        public static void Color(Object target, string field, Color value) => Edit(target, field, p => p.colorValue = value);
        public static void Vec2(Object target, string field, Vector2 value) => Edit(target, field, p => p.vector2Value = value);

        public static void Refs(Object target, string field, IReadOnlyList<Object> values)
        {
            Edit(target, field, p =>
            {
                p.arraySize = values.Count;
                for (int i = 0; i < values.Count; i++)
                {
                    p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
                }
            });
        }

        public static void Vectors(Object target, string field, IReadOnlyList<Vector2> values)
        {
            Edit(target, field, p =>
            {
                p.arraySize = values.Count;
                for (int i = 0; i < values.Count; i++)
                {
                    p.GetArrayElementAtIndex(i).vector2Value = values[i];
                }
            });
        }

        private static void Edit(Object target, string field, System.Action<SerializedProperty> apply)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Ser] Champ « {field} » introuvable sur {target.GetType().Name}.", target);
                return;
            }

            apply(property);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Accès aux sprites découpés et mise à l'échelle sur la grille.</summary>
    internal static class Art
    {
        public const string ObjectsFolder = "Assets/_Project/Art/Sprites/Objects/";
        public const string NovaFolder = "Assets/_Project/Art/Sprites/Nova/";
        public const string Background = "Assets/_Project/Art/Source/Fond_violet_futuriste_niveau_2.png";

        public static Sprite Object(string name) => Load(ObjectsFolder + name + ".png");

        public static Sprite Nova(string name) => Load(NovaFolder + "Nova_" + name + ".png");

        public static Sprite Load(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogError("[Art] Sprite manquant : " + path + ". Lancer « Prepare Assets ».");
            }

            return sprite;
        }

        /// <summary>Crée un SpriteRenderer enfant, mis à l'échelle pour une largeur donnée (en cases).</summary>
        public static SpriteRenderer Visual(Transform parent, string name, Sprite sprite, float width, string sortingLayer,
            int order = 0, Vector3 localPosition = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerName = sortingLayer;
            renderer.sortingOrder = order;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            if (sprite != null)
            {
                go.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
            }

            return renderer;
        }

        public static float HeightFor(Sprite sprite, float width) => sprite.bounds.size.y * (width / sprite.bounds.size.x);
    }

    internal static class LightingUtility
    {
        public static Light2D PointLight(Transform parent, string name, Color color, float intensity, float outerRadius,
            Vector3 localPosition = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.pointLightInnerRadius = outerRadius * 0.15f;
            light.pointLightOuterRadius = outerRadius;
            light.falloffIntensity = 0.7f;
            TargetAllSortingLayers(light);
            return light;
        }

        public static void TargetAllSortingLayers(Light2D light)
        {
            var serialized = new SerializedObject(light);
            SerializedProperty layers = serialized.FindProperty("m_ApplyToSortingLayers");
            SortingLayer[] all = SortingLayer.layers;
            layers.arraySize = all.Length;
            for (int i = 0; i < all.Length; i++)
            {
                layers.GetArrayElementAtIndex(i).intValue = all[i].id;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    internal static class AssetFolders
    {
        public static void Ensure(params string[] paths)
        {
            foreach (string path in paths)
            {
                EnsureFolder(path);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            int slash = path.LastIndexOf('/');
            EnsureFolder(path.Substring(0, slash));
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }

        /// <summary>Charge un asset ou le crée s'il n'existe pas.</summary>
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }

    internal static class BuildSettingsUtility
    {
        /// <summary>Remplace une scène des Build Settings en gardant son index, sinon l'ajoute à la fin.</summary>
        public static void ReplaceOrAdd(string oldPath, string newPath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == newPath);
            int index = scenes.FindIndex(s => s.path == oldPath);
            var entry = new EditorBuildSettingsScene(newPath, true);
            if (index >= 0)
            {
                scenes[index] = entry;
            }
            else
            {
                scenes.Add(entry);
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
