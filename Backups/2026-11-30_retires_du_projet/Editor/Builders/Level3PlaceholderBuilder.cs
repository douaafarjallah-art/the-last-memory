using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Scène d'attente du Level 3 (« THE FINAL TRUTH ») pour que la transition du Level 2 fonctionne.
    /// N'écrase jamais une scène Level3_FinalTruth existante.
    /// </summary>
    internal static class Level3PlaceholderBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Level3_FinalTruth.unity";
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        public static void EnsureScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                Scene previous = SceneManager.GetActiveScene();
                string previousPath = previous.path;
                CreateScene();
                if (!string.IsNullOrEmpty(previousPath))
                {
                    EditorSceneManager.OpenScene(previousPath, OpenSceneMode.Single);
                }
            }

            // L'ancienne scène Assets/Scenes/Level3.unity est laissée telle quelle (décision du propriétaire).
            BuildSettingsUtility.ReplaceOrAdd(ScenePath, ScenePath);
        }

        private static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.01f, 0.06f);

            var canvasObject = new GameObject("Canvas", typeof(RectTransform));
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);

            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            AddText(canvasObject.transform, "Title", "LEVEL 3 : THE FINAL TRUTH", 48, new Vector2(0f, 40f), font, new Color(0.4f, 0.95f, 1f));
            AddText(canvasObject.transform, "Subtitle", "Le dernier fragment attend NOVA... (scène à venir)", 24, new Vector2(0f, -30f), font, new Color(0.8f, 0.78f, 1f));

            AssetFolders.Ensure("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void AddText(Transform parent, string name, string value, float size, Vector2 position, TMP_FontAsset font, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(1100f, 80f);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
        }
    }
}
