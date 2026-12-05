using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Entry = TheLastMemory.EditorTools.SpriteSheetExtractionProfile.Entry;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Étape 2 : range les images sources et génère les sprites du Level 2 à partir des planches fournies.
    /// Relançable sans risque (les sprites sont regénérés, les GUID conservés).
    /// </summary>
    public static class Level2AssetSetup
    {
        private const string MenuRoot = "The Last Memory/Level 2/";
        private const string SourceFolder = "Assets/_Project/Art/Source";
        private const string ProfileFolder = "Assets/_Project/Editor/Art/Profiles";
        private const string ObjectsFolder = "Assets/_Project/Art/Sprites/Objects";
        private const string NovaFolder = "Assets/_Project/Art/Sprites/Nova";

        private const string ObjectsSheet = SourceFolder + "/objects.png";
        private const string NovaSheet = SourceFolder + "/spritesheet.png";
        private const string Background = SourceFolder + "/Fond_violet_futuriste_niveau_2.png";

        // Emplacements d'origine dans le projet.
        private static readonly (string from, string to)[] SourceMoves =
        {
            ("Assets/sprites/objects.png", ObjectsSheet),
            ("Assets/sprites/spritesheet.png", NovaSheet),
            ("Assets/Fond violet futuriste niveau 2.png", Background),
        };

        [MenuItem(MenuRoot + "Prepare Assets")]
        public static void PrepareAssets()
        {
            CreateFolders();
            MoveSources();

            List<string> objects = SpriteSheetExtractor.Extract(GetOrCreateObjectsProfile());
            List<string> nova = SpriteSheetExtractor.Extract(GetOrCreateNovaProfile());
            AssetDatabase.SaveAssets();

            Debug.Log($"[Level2AssetSetup] Objets : {(objects == null ? "ÉCHEC" : objects.Count.ToString())}, " +
                      $"Nova : {(nova == null ? "ÉCHEC" : nova.Count.ToString())}.");
        }

        private static void CreateFolders()
        {
            EnsureFolder(SourceFolder);
            EnsureFolder(ProfileFolder);
            EnsureFolder(ObjectsFolder);
            EnsureFolder(NovaFolder);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
        }

        // Déplacement via l'AssetDatabase : les GUID (et donc les références existantes) sont conservés.
        private static void MoveSources()
        {
            foreach ((string from, string to) in SourceMoves)
            {
                if (AssetDatabase.LoadAssetAtPath<Object>(to) != null || AssetDatabase.LoadAssetAtPath<Object>(from) == null)
                {
                    continue;
                }

                string error = AssetDatabase.MoveAsset(from, to);
                if (!string.IsNullOrEmpty(error))
                {
                    Debug.LogError($"[Level2AssetSetup] Déplacement {from} → {to} impossible : {error}");
                    continue;
                }

                AssetDatabase.ImportAsset(to, ImportAssetOptions.ForceUpdate);
            }
        }

        private static SpriteSheetExtractionProfile GetOrCreateObjectsProfile()
        {
            const string path = ProfileFolder + "/ObjectsSheetProfile.asset";
            var profile = AssetDatabase.LoadAssetAtPath<SpriteSheetExtractionProfile>(path);
            if (profile != null)
            {
                return profile;
            }

            const SpritePivotMode ground = SpritePivotMode.BottomCenter;
            const SpritePivotMode center = SpritePivotMode.Center;
            profile = ScriptableObject.CreateInstance<SpriteSheetExtractionProfile>();
            profile.Configure(AssetDatabase.LoadAssetAtPath<Texture2D>(ObjectsSheet), ObjectsFolder, string.Empty,
                10, 20, false, new[]
                {
                    new Entry("MemoryFragment", center), new Entry("AccessCard", center), new Entry("Virus", center),
                    new Entry("Drone", center), new Entry("Switch", ground), new Entry("Generator", ground),
                    new Entry("Console", ground), new Entry("Plant", ground), new Entry("Door", ground),
                    new Entry("LaserGate", ground), new Entry("PushBlock", ground), new Entry("HoloPad", center),
                    new Entry("RedPillar", ground), new Entry("RedButton", ground), new Entry("ServerBox", ground),
                    new Entry("RecycleBin", ground), new Entry("GlassTube", ground), new Entry("Camera", center),
                    new Entry("ScreenCircuit", ground), new Entry("FloorTileBlue", center), new Entry("FloorTileCracked", center),
                    new Entry("DocumentFile", center), new Entry("VirusCorrupted", center), new Entry("HologramNova", ground),
                    new Entry("DialogueBox", center),
                });
            AssetDatabase.CreateAsset(profile, path);
            return profile;
        }

        private static SpriteSheetExtractionProfile GetOrCreateNovaProfile()
        {
            const string path = ProfileFolder + "/NovaSheetProfile.asset";
            var profile = AssetDatabase.LoadAssetAtPath<SpriteSheetExtractionProfile>(path);
            if (profile != null)
            {
                return profile;
            }

            const SpritePivotMode feet = SpritePivotMode.BottomCenter;
            profile = ScriptableObject.CreateInstance<SpriteSheetExtractionProfile>();
            profile.Configure(AssetDatabase.LoadAssetAtPath<Texture2D>(NovaSheet), NovaFolder, "Nova_",
                10, 20, true, new[]
                {
                    new Entry("IdleBack", feet), new Entry("IdleFront", feet), new Entry("IdleSide", feet),
                    new Entry("IdleThreeQuarter", feet), new Entry("Interact", feet), new Entry("InteractionPanel", SpritePivotMode.Center),
                    new Entry("WalkBack1", feet), new Entry("WalkBack2", feet), new Entry("WalkBack3", feet),
                    new Entry("WalkFront1", feet), new Entry("WalkFront2", feet), new Entry("WalkFront3", feet),
                    new Entry("WalkSide1", feet), new Entry("WalkSide2", feet), new Entry("WalkSide3", feet),
                    new Entry("WalkSide4", feet), new Entry("WalkSide5", feet), new Entry("WalkSide6", feet),
                });
            AssetDatabase.CreateAsset(profile, path);
            return profile;
        }
    }
}
