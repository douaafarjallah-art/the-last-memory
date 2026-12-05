using System.Collections.Generic;
using System.Reflection;
using TheLastMemory.Cameras;
using TheLastMemory.Effects;
using TheLastMemory.Enemies;
using TheLastMemory.Interaction;
using TheLastMemory.Level;
using TheLastMemory.Player;
using TheLastMemory.Puzzles;
using TheLastMemory.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Construit la scène complète Level2_LostWorld : 4 salles empilées verticalement
    /// (A amorçage → B archives → C secteur corrompu → D chambre du Core), reliées par des portes.
    /// Une salle = 19 x 13 cases ; intérieur jouable x 1..17, y 1..11 ; portes au centre (x 8..10).
    /// </summary>
    public static class Level2SceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Level2_LostWorld.unity";

        private const string WallTilePath = "Assets/_Project/Art/Tiles/WallCollision.asset";
        private const string VoidTilePath = "Assets/_Project/Art/Tiles/VoidTile.asset";
        private const int RoomWidth = 19;
        private const int RoomHeight = 13;
        private const int RoomCount = 4;
        private const int DoorMinX = 8;
        private const int DoorMaxX = 10;
        private const int RoomA = 0, RoomB = 1, RoomC = 2, RoomD = 3;

        private static readonly Color Cyan = new Color(0.35f, 0.95f, 1f);

        // Contexte de construction partagé par les étapes.
        private static Level2Content content;
        private static Level2PrefabFactory prefabs;
        private static Level2UiBuilder ui;
        private static Tilemap walls;
        private static PitMap pitMap;
        private static Transform tilesGroup, blocksGroup, switchesGroup, enemiesGroup, collectiblesGroup,
            interactablesGroup, checkpointsGroup, decorGroup, puzzleGroup, roomsGroup;
        private static LevelController level;
        private static ClueJournal journal;
        private static CameraShaker shaker;
        private static GameObject nova;

        [MenuItem("The Last Memory/Level 2/Build Level 2 (full)")]
        public static void BuildFromMenu()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null && !Application.isBatchMode &&
                !EditorUtility.DisplayDialog("Level 2", "Reconstruire entièrement la scène Level2_LostWorld ?", "Reconstruire", "Annuler"))
            {
                return;
            }

            Build();
        }

        /// <summary>Construction sans confirmation (outils automatisés).</summary>
        [MenuItem("The Last Memory/Level 2/Build Level 2 (no prompt)")]
        public static void Build()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogError("[Level2SceneBuilder] Quitter le mode Play avant de construire.");
                return;
            }

            ProjectLayersSetup.Apply();
            content = Level2Content.CreateOrUpdate();
            prefabs = new Level2PrefabFactory(content);
            prefabs.CreateAll();

            BuildScene();
            BuildSettingsUtility.ReplaceOrAdd("Assets/Scenes/Level2.unity", ScenePath);
            Level3PlaceholderBuilder.EnsureScene();
            LegacyLevel2Cleanup.Run();
            AssetDatabase.SaveAssets();
            Debug.Log("[Level2SceneBuilder] Level 2 construit : " + ScenePath);
        }

        [MenuItem("The Last Memory/Level 2/Reset Save")]
        public static void ResetSave()
        {
            SaveSystem.Clear();
            Debug.Log("[Level2SceneBuilder] Sauvegarde locale effacée.");
        }

        // ---------- Squelette ----------

        private static void BuildScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Transform environment = Group("--- ENVIRONMENT ---", null);
            roomsGroup = Group("Rooms", environment);
            Transform grid = CreateGrid(environment);
            decorGroup = Group("Decor", environment);

            Transform gameplay = Group("--- GAMEPLAY ---", null);
            tilesGroup = Group("Tiles", gameplay);
            blocksGroup = Group("Blocks", gameplay);
            switchesGroup = Group("Switches", gameplay);
            enemiesGroup = Group("Enemies", gameplay);
            collectiblesGroup = Group("Collectibles", gameplay);
            interactablesGroup = Group("Interactables", gameplay);
            checkpointsGroup = Group("Checkpoints", gameplay);

            Transform logic = Group("--- LOGIC ---", null);
            Transform managers = Group("Managers", logic);
            puzzleGroup = Group("PuzzleControllers", logic);

            Transform lighting = Group("--- LIGHTING ---", null);
            CreateGlobalLight(lighting);

            Transform uiRoot = Group("--- UI ---", null);
            Group("--- AUDIO ---", null);

            ui = new Level2UiBuilder();
            ui.Build(uiRoot);

            level = new GameObject("LevelController").AddComponent<LevelController>();
            level.transform.SetParent(managers, false);
            journal = level.gameObject.AddComponent<ClueJournal>();

            nova = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.Nova, scene);
            nova.transform.SetParent(gameplay, false);
            nova.transform.SetSiblingIndex(0);
            Ser.Ref(nova.GetComponent<PlayerFallDetector>(), "pitMap", pitMap);
            Ser.Ref(nova.GetComponent<PlayerFallDetector>(), "level", level);

            Camera camera = CreateCamera(nova.transform);
            shaker = camera.gameObject.AddComponent<CameraShaker>();
            Ser.Ref(shaker, "follow", camera.GetComponent<CameraFollow2D>());

            WireUi();
            for (int room = 0; room < RoomCount; room++)
            {
                PaintRoomWalls(room);
            }

            Checkpoint checkpointA = BuildRoomA(managers);
            Checkpoint checkpointB = BuildRoomB();
            Checkpoint checkpointC = BuildRoomC();
            BuildRoomD(managers);
            WireLevel(camera, checkpointA, new[] { checkpointA, checkpointB, checkpointC });

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void WireUi()
        {
            var interactor = nova.GetComponent<PlayerInteractor>();
            Ser.Ref(ui.Hud, "interactor", interactor);
            Ser.Ref(ui.Hud, "journal", journal);
            Ser.Ref(ui.Dialogue, "advanceAction", new SerializedObject(interactor).FindProperty("interactAction").objectReferenceValue);
            Ser.Ref(ui.Dialogue, "player", nova.GetComponent<PlayerController>());
            Ser.Ref(ui.Dialogue, "interactor", interactor);
        }

        private static void WireLevel(Camera camera, Checkpoint start, Checkpoint[] checkpoints)
        {
            Ser.Ref(level, "player", nova.GetComponent<PlayerController>());
            Ser.Ref(level, "playerFx", nova.GetComponent<PlayerVisualFx>());
            Ser.Ref(level, "cameraFollow", camera.GetComponent<CameraFollow2D>());
            Ser.Ref(level, "shaker", shaker);
            Ser.Ref(level, "fader", ui.Fader);
            Ser.Ref(level, "hud", ui.Hud);
            Ser.Ref(level, "journal", journal);
            Ser.Ref(level, "startCheckpoint", start);
            Ser.Refs(level, "checkpoints", checkpoints);
            nova.transform.position = start.SpawnPosition;
        }

        // ---------- Salle A : apprentissage (dalles instables + premier fichier) ----------

        private static Checkpoint BuildRoomA(Transform managers)
        {
            BuildRoomShell(RoomA, "Room_A_Boot", Color.white, content.ZoneBoot);
            Checkpoint checkpoint = PlaceCheckpoint(RoomA, 3, 2, "A_Boot");

            // Faille de 4 rangées ; un pont de dalles instables de 2 cases de large.
            FillPit(RoomA, 1, 17, 4, 7);
            for (int y = 4; y <= 7; y++)
            {
                PlaceUnstableTile(RoomA, 8, y);
                PlaceUnstableTile(RoomA, 9, y);
            }

            PlaceDocument(RoomA, 15, 10, Level2Content.ClueBoot, content.LogBoot);

            // La porte vers les archives s'ouvre une fois le premier fichier lu.
            var requirement = new GameObject("Clue01_Requirement").AddComponent<ClueRequirement>();
            requirement.transform.SetParent(puzzleGroup, false);
            Ser.Ref(requirement, "journal", journal);
            Ser.Int(requirement, "clueId", Level2Content.ClueBoot);
            GateDoor door = PlaceGate(prefabs.SlidingDoor, RoomA, "Door_A_to_B");
            CreateSignalGate("Gate_A", new ActivationSignal[] { requirement }, door, "Accès autorisé : Archives fragmentées");

            var intro = new GameObject("IntroDialogue").AddComponent<DialogueTrigger>();
            intro.transform.SetParent(managers, false);
            Ser.Ref(intro, "dialogue", content.Intro);
            Ser.Ref(intro, "controller", ui.Dialogue);
            Ser.Bool(intro, "playOnStart", true);

            Prop(prefabs.Console, RoomA, 14, 2);
            Prop(prefabs.Plant, RoomA, 1, 10);
            Prop(prefabs.Plant, RoomA, 17, 10);
            Prop(prefabs.ServerBox, RoomA, 17, 2);
            Prop(prefabs.Drone, RoomA, 4, 9);
            WallProp(prefabs.SecurityCamera, RoomA, 3);
            WallProp(prefabs.SecurityCamera, RoomA, 15);
            return checkpoint;
        }

        // ---------- Salle B : réflexion (blocs, HoloPads, corbeille, 1 virus) ----------

        private static Checkpoint BuildRoomB()
        {
            BuildRoomShell(RoomB, "Room_B_Archive", new Color(0.82f, 0.95f, 1f), content.ZoneArchive);
            Checkpoint checkpoint = PlaceCheckpoint(RoomB, 14, 2, "B_Archive");

            // Cloisons qui protègent les deux pads : il faut contourner, donc planifier ses poussées.
            for (int x = 1; x <= 4; x++) SetWall(RoomB, x, 7);
            for (int x = 14; x <= 17; x++) SetWall(RoomB, x, 7);

            PressurePad padLeft = Place<PressurePad>(prefabs.HoloPad, tilesGroup, RoomB, 3, 9, "HoloPad_Left");
            PressurePad padRight = Place<PressurePad>(prefabs.HoloPad, tilesGroup, RoomB, 15, 9, "HoloPad_Right");
            PushBlock blockLeft = PlaceBlock(RoomB, 5, 4, "PushBlock_Left");
            PushBlock blockRight = PlaceBlock(RoomB, 13, 4, "PushBlock_Right");

            var bin = Place<RecycleBin>(prefabs.RecycleBin, interactablesGroup, RoomB, 9, 5, "RecycleBin");
            AddToast(bin, "onRecycled", "Bloc supprimé puis restauré");

            var reset = Place<ResetTerminal>(prefabs.ResetButton, interactablesGroup, RoomB, 17, 4, "ResetButton");
            Ser.Refs(reset, "blocks", new Object[] { blockLeft, blockRight });
            AddToast(reset, "onReset", "Blocs réinitialisés");

            PlaceDocument(RoomB, 2, 11, Level2Content.ClueArchive, content.LogArchive);
            PlaceVirus(prefabs.Virus, RoomB, "Virus_B", new Vector2Int(6, 10), new Vector2Int(12, 10));

            GateDoor door = PlaceGate(prefabs.SlidingDoor, RoomB, "Door_B_to_C");
            CreateSignalGate("Gate_B", new ActivationSignal[] { padLeft, padRight }, door, "Les deux HoloPads sont actifs : passage libéré");

            Prop(prefabs.ServerBox, RoomB, 1, 1);
            Prop(prefabs.ServerBox, RoomB, 1, 2);
            Prop(prefabs.Generator, RoomB, 17, 11);
            Prop(prefabs.Plant, RoomB, 6, 1);
            WallProp(prefabs.SecurityCamera, RoomB, 5);
            WallProp(prefabs.SecurityCamera, RoomB, 13);
            return checkpoint;
        }

        // ---------- Salle C : synthèse (scan, passage invisible, séquence, 2 virus) ----------

        private static Checkpoint BuildRoomC()
        {
            BuildRoomShell(RoomC, "Room_C_Corrupted", new Color(1f, 0.8f, 0.92f), content.ZoneCorrupted);
            Checkpoint checkpoint = PlaceCheckpoint(RoomC, 6, 2, "C_Corrupted");

            FillPit(RoomC, 1, 17, 5, 7);
            HiddenBridge bridge = PlaceHiddenBridge(RoomC, new[]
            {
                new Vector2Int(4, 5), new Vector2Int(4, 6), new Vector2Int(5, 6),
                new Vector2Int(6, 6), new Vector2Int(7, 6), new Vector2Int(7, 7),
            });

            var scanner = Place<Scanner>(prefabs.Scanner, interactablesGroup, RoomC, 2, 3, "Scanner");
            Ser.Refs(scanner, "bridges", new Object[] { bridge });
            AddToast(scanner, "onScanned", "Scan : un passage se matérialise... mémorise-le !");

            PlaceDocument(RoomC, 16, 2, Level2Content.ClueCorrupted, content.LogCorrupted);

            // Terminaux A B C D ; ordre correct déduit des 3 fichiers : C, A, D, B.
            var sequence = new GameObject("SwitchSequence").AddComponent<SwitchSequence>();
            sequence.transform.SetParent(puzzleGroup, false);
            SequenceSwitch a = PlaceSwitch(RoomC, 3, 10, "A", sequence);
            SequenceSwitch b = PlaceSwitch(RoomC, 7, 10, "B", sequence);
            SequenceSwitch c = PlaceSwitch(RoomC, 11, 10, "C", sequence);
            SequenceSwitch d = PlaceSwitch(RoomC, 15, 10, "D", sequence);
            Ser.Refs(sequence, "correctOrder", new Object[] { c, a, d, b });
            AddToast(sequence, "onError", "SÉQUENCE INVALIDE : réinitialisation");
            UnityEventTools.AddVoidPersistentListener(GetEvent(sequence, "onError"), shaker.ShakeLight);
            EditorUtility.SetDirty(sequence);

            PlaceVirus(prefabs.VirusCorrupted, RoomC, "VirusCorrupted_C", new Vector2Int(11, 4), new Vector2Int(16, 4));
            // Virus de la rangée des terminaux : lent, avec une pause à chaque bout pour laisser une fenêtre.
            VirusPatrol guard = PlaceVirus(prefabs.Virus, RoomC, "Virus_C", new Vector2Int(2, 9), new Vector2Int(16, 9));
            Ser.Float(guard, "speed", 1.1f);
            Ser.Float(guard, "waitTime", 1.2f);

            GateDoor laser = PlaceGate(prefabs.LaserGate, RoomC, "LaserGate_C_to_D");
            SignalGate gate = CreateSignalGate("Gate_C", new ActivationSignal[] { sequence }, laser, "Séquence validée : pare-feu désactivé");
            UnityEventTools.AddVoidPersistentListener(GetEvent(gate, "onOpened"), shaker.ShakeStrong);
            EditorUtility.SetDirty(gate);

            Prop(prefabs.ServerBox, RoomC, 1, 11);
            Prop(prefabs.ServerBox, RoomC, 17, 11);
            Prop(prefabs.RedPillar, RoomC, 13, 1);
            Prop(prefabs.Drone, RoomC, 14, 2);
            WallProp(prefabs.SecurityCamera, RoomC, 2);
            WallProp(prefabs.SecurityCamera, RoomC, 16);
            return checkpoint;
        }

        // ---------- Salle D : le fragment ----------

        private static void BuildRoomD(Transform managers)
        {
            BuildRoomShell(RoomD, "Room_D_CoreChamber", new Color(0.9f, 0.88f, 1f), content.ZoneCore);

            var fragment = Place<MemoryFragmentPickup>(prefabs.MemoryFragment, collectiblesGroup, RoomD, 9, 6, "MemoryFragment");

            // Hologramme du souvenir, révélé pendant la séquence de fin.
            SpriteRenderer memory = Art.Visual(decorGroup, "MemoryHologram", Art.Object("HologramNova"), 2f, SortingLayers.Effects, 0,
                CellCenter(RoomD, 9, 7.6f));
            memory.color = new Color(0.7f, 1f, 1f, 0f);
            memory.gameObject.SetActive(false);

            var ending = new GameObject("LevelEndSequence").AddComponent<LevelEndSequence>();
            ending.transform.SetParent(managers, false);
            Ser.Ref(ending, "player", nova.GetComponent<PlayerController>());
            Ser.Ref(ending, "interactor", nova.GetComponent<PlayerInteractor>());
            Ser.Ref(ending, "dialogue", ui.Dialogue);
            Ser.Ref(ending, "revelation", content.Revelation);
            Ser.Ref(ending, "fader", ui.Fader);
            Ser.Ref(ending, "shaker", shaker);
            Ser.Ref(ending, "hud", ui.Hud);
            Ser.Ref(ending, "memoryHologram", memory);
            Ser.Ref(fragment, "ending", ending);

            // Socle cérémoniel : pads lumineux et générateurs encadrant le fragment.
            DecorSprite("HoloPad", RoomD, 6, 5, 1f, SortingLayers.Ground, Cyan);
            DecorSprite("HoloPad", RoomD, 12, 5, 1f, SortingLayers.Ground, Cyan);
            Prop(prefabs.Generator, RoomD, 4, 7);
            Prop(prefabs.Generator, RoomD, 14, 7);
            Prop(prefabs.Console, RoomD, 3, 10);
            Prop(prefabs.Console, RoomD, 15, 10);
            Prop(prefabs.GlassTube, RoomD, 1, 3);
            Prop(prefabs.GlassTube, RoomD, 17, 3);
        }

        // ---------- Briques de construction ----------

        private static void BuildRoomShell(int room, string name, Color tint, ZoneData zone)
        {
            Transform roomRoot = Group(name, roomsGroup);
            roomRoot.position = new Vector3(0f, room * RoomHeight, 0f);

            SpriteRenderer background = Art.Visual(roomRoot, "Background", Art.Load(Art.Background), RoomWidth,
                SortingLayers.Background, 0, new Vector3(RoomWidth * 0.5f, RoomHeight * 0.5f, 0f));
            background.color = tint;
            background.spriteSortPoint = SpriteSortPoint.Center;
            // Le fond fourni (≈ 19,2 x 12,8 unités) est ajusté exactement à la grille de la salle.
            Vector2 size = background.sprite.bounds.size;
            background.transform.localScale = new Vector3(RoomWidth / size.x, RoomHeight / size.y, 1f);

            var zoneObject = new GameObject("ZoneTrigger");
            zoneObject.transform.SetParent(roomRoot, false);
            zoneObject.transform.localPosition = new Vector3(RoomWidth * 0.5f, RoomHeight * 0.5f, 0f);
            var zoneCollider = zoneObject.AddComponent<BoxCollider2D>();
            zoneCollider.isTrigger = true;
            zoneCollider.size = new Vector2(RoomWidth - 2f, RoomHeight - 2f);
            var trigger = zoneObject.AddComponent<ZoneTrigger>();
            Ser.Ref(trigger, "zone", zone);
            Ser.Ref(trigger, "hud", ui.Hud);

            var particles = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.AmbientParticles, roomRoot);
            particles.transform.localPosition = new Vector3(RoomWidth * 0.5f, RoomHeight * 0.5f, 0f);
        }

        private static Transform CreateGrid(Transform parent)
        {
            var gridObject = new GameObject("Grid");
            gridObject.transform.SetParent(parent, false);
            gridObject.AddComponent<Grid>().cellSize = Vector3.one;

            // Murs : tuiles invisibles à collision pleine (visibles dans la Scène grâce à TilemapGizmo).
            var wallsObject = new GameObject("Walls") { layer = PhysicsLayers.Walls };
            wallsObject.transform.SetParent(gridObject.transform, false);
            walls = wallsObject.AddComponent<Tilemap>();
            wallsObject.AddComponent<TilemapGizmo>();
            wallsObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            wallsObject.AddComponent<TilemapCollider2D>().compositeOperation = Collider2D.CompositeOperation.Merge;
            wallsObject.AddComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons;

            // Vide numérique : cases sombres où Nova tombe sans dalle pour la porter.
            var voidObject = new GameObject("Void");
            voidObject.transform.SetParent(gridObject.transform, false);
            voidObject.AddComponent<Tilemap>().color = Color.white;
            var voidRenderer = voidObject.AddComponent<TilemapRenderer>();
            voidRenderer.sortingLayerName = SortingLayers.Ground;
            voidRenderer.sortingOrder = 0;
            pitMap = voidObject.AddComponent<PitMap>();
            return gridObject.transform;
        }

        private static TileBase WallTile()
        {
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(WallTilePath);
            if (tile == null)
            {
                AssetFolders.Ensure("Assets/_Project/Art/Tiles");
                tile = ScriptableObject.CreateInstance<Tile>();
                tile.colliderType = Tile.ColliderType.Grid;
                AssetDatabase.CreateAsset(tile, WallTilePath);
            }

            return tile;
        }

        private static TileBase VoidTile()
        {
            var tile = AssetDatabase.LoadAssetAtPath<Tile>(VoidTilePath);
            if (tile == null)
            {
                tile = ScriptableObject.CreateInstance<Tile>();
                AssetDatabase.CreateAsset(tile, VoidTilePath);
            }

            // La dalle bleue, presque éteinte, légèrement agrandie pour former une nappe continue.
            Sprite sprite = Art.Object("FloorTileBlue");
            tile.sprite = sprite;
            tile.color = new Color(0.1f, 0.05f, 0.22f, 1f);
            tile.colliderType = Tile.ColliderType.None;
            tile.transform = Matrix4x4.Scale(Vector3.one * (1.06f / sprite.bounds.size.x));
            tile.flags = TileFlags.LockColor | TileFlags.LockTransform;
            EditorUtility.SetDirty(tile);
            return tile;
        }

        private static void PaintRoomWalls(int room)
        {
            int baseY = room * RoomHeight;
            bool doorBelow = room > 0;
            bool doorAbove = room < RoomCount - 1;
            for (int x = 0; x < RoomWidth; x++)
            {
                bool inDoor = x >= DoorMinX && x <= DoorMaxX;
                if (!(inDoor && doorBelow)) SetWall(room, x, 0);
                if (!(inDoor && doorAbove)) SetWall(room, x, RoomHeight - 1);
            }

            for (int y = 1; y < RoomHeight - 1; y++)
            {
                walls.SetTile(new Vector3Int(0, baseY + y, 0), WallTile());
                walls.SetTile(new Vector3Int(RoomWidth - 1, baseY + y, 0), WallTile());
            }
        }

        private static void SetWall(int room, int x, int y)
        {
            walls.SetTile(new Vector3Int(x, room * RoomHeight + y, 0), WallTile());
        }

        private static void FillPit(int room, int xMin, int xMax, int yMin, int yMax)
        {
            Tilemap voidMap = pitMap.GetComponent<Tilemap>();
            TileBase tile = VoidTile();
            for (int x = xMin; x <= xMax; x++)
            {
                for (int y = yMin; y <= yMax; y++)
                {
                    voidMap.SetTile(new Vector3Int(x, room * RoomHeight + y, 0), tile);
                }
            }
        }

        private static Vector3 CellCenter(int room, float x, float y) => new Vector3(x + 0.5f, room * RoomHeight + y + 0.5f, 0f);

        private static Checkpoint PlaceCheckpoint(int room, int x, int y, string id)
        {
            var checkpoint = Place<Checkpoint>(prefabs.Checkpoint, checkpointsGroup, room, x, y, "Checkpoint_" + id);
            Ser.Str(checkpoint, "id", id);
            Ser.Ref(checkpoint, "level", level);
            return checkpoint;
        }

        private static void PlaceUnstableTile(int room, int x, int y)
        {
            var tile = Place<UnstableTile>(prefabs.UnstableTile, tilesGroup, room, x, y, $"UnstableTile_{x}_{y}");
            Ser.Ref(tile, "pitMap", pitMap);
        }

        private static PushBlock PlaceBlock(int room, int x, int y, string name)
        {
            var block = Place<PushBlock>(prefabs.PushBlock, blocksGroup, room, x, y, name);
            Ser.Ref(block, "pitMap", pitMap);
            return block;
        }

        private static void PlaceDocument(int room, int x, int y, int clueId, Dialogue.DialogueData log)
        {
            var document = Place<MemoryDocument>(prefabs.Document, collectiblesGroup, room, x, y, $"MemoryLog_{clueId:00}");
            Ser.Int(document, "clueId", clueId);
            Ser.Ref(document, "log", log);
            Ser.Ref(document, "dialogue", ui.Dialogue);
            Ser.Ref(document, "journal", journal);
        }

        private static SequenceSwitch PlaceSwitch(int room, int x, int y, string label, SwitchSequence sequence)
        {
            var sequenceSwitch = Place<SequenceSwitch>(prefabs.SequenceSwitch, switchesGroup, room, x, y, "Terminal_" + label);
            Ser.Str(sequenceSwitch, "label", label);
            Ser.Ref(sequenceSwitch, "sequence", sequence);
            return sequenceSwitch;
        }

        private static VirusPatrol PlaceVirus(GameObject prefab, int room, string name, params Vector2Int[] cells)
        {
            var virus = Place<VirusPatrol>(prefab, enemiesGroup, room, cells[0].x, cells[0].y, name);
            var points = new List<Vector2>();
            foreach (Vector2Int cell in cells)
            {
                points.Add(CellCenter(room, cell.x, cell.y));
            }

            Ser.Vectors(virus, "waypoints", points);
            Ser.Ref(virus, "level", level);
            return virus;
        }

        private static HiddenBridge PlaceHiddenBridge(int room, Vector2Int[] cells)
        {
            var bridgeObject = new GameObject("HiddenBridge");
            bridgeObject.transform.SetParent(tilesGroup, false);
            var segments = new List<Object>();
            Sprite sprite = Art.Object("FloorTileBlue");
            foreach (Vector2Int cell in cells)
            {
                SpriteRenderer segment = Art.Visual(bridgeObject.transform, $"Segment_{cell.x}_{cell.y}", sprite, 0.98f,
                    SortingLayers.Ground, 3, CellCenter(room, cell.x, cell.y));
                segments.Add(segment);
            }

            var bridge = bridgeObject.AddComponent<HiddenBridge>();
            Ser.Ref(bridge, "pitMap", pitMap);
            Ser.Refs(bridge, "segments", segments);
            return bridge;
        }

        // Porte posée sur le mur du haut de la salle (et le mur du bas de la suivante).
        private static GateDoor PlaceGate(GameObject prefab, int room, string name)
        {
            var gate = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            gate.name = name;
            gate.transform.SetParent(interactablesGroup, false);
            gate.transform.position = new Vector3((DoorMinX + DoorMaxX + 1) * 0.5f, room * RoomHeight + RoomHeight - 1, 0f);
            return gate.GetComponent<GateDoor>();
        }

        private static SignalGate CreateSignalGate(string name, ActivationSignal[] inputs, GateDoor door, string message)
        {
            var gate = new GameObject(name).AddComponent<SignalGate>();
            gate.transform.SetParent(puzzleGroup, false);
            Ser.Refs(gate, "inputs", inputs);
            Ser.Refs(gate, "doors", new Object[] { door });
            AddToast(gate, "onOpened", message);
            UnityEventTools.AddVoidPersistentListener(GetEvent(gate, "onOpened"), shaker.ShakeLight);
            EditorUtility.SetDirty(gate);
            return gate;
        }

        private static T Place<T>(GameObject prefab, Transform parent, int room, int x, int y, string name) where T : Component
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = name;
            instance.transform.SetParent(parent, false);
            instance.transform.position = CellCenter(room, x, y);
            return instance.GetComponent<T>();
        }

        private static void Prop(GameObject prefab, int room, int x, int y)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.SetParent(decorGroup, false);
            instance.transform.position = CellCenter(room, x, y);
        }

        // Objet accroché au mur du haut (caméras de surveillance).
        private static void WallProp(GameObject prefab, int room, int x)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.SetParent(decorGroup, false);
            instance.transform.position = new Vector3(x + 0.5f, room * RoomHeight + RoomHeight - 0.6f, 0f);
        }

        private static void DecorSprite(string spriteName, int room, int x, int y, float width, string layer, Color lightColor)
        {
            Vector3 position = CellCenter(room, x, y);
            Art.Visual(decorGroup, spriteName + "_Decor", Art.Object(spriteName), width, layer, 1, position);
            Light2D glow = LightingUtility.PointLight(decorGroup, spriteName + "_Glow", lightColor, 0.7f, 1.6f);
            glow.transform.position = position;
        }

        private static void AddToast(Component target, string eventField, string message)
        {
            UnityEventTools.AddStringPersistentListener(GetEvent(target, eventField), ui.Hud.ShowToast, message);
            EditorUtility.SetDirty(target);
        }

        private static UnityEvent GetEvent(Component target, string field)
        {
            FieldInfo info = target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance);
            return (UnityEvent)info.GetValue(target);
        }

        private static Transform Group(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static void CreateGlobalLight(Transform parent)
        {
            var lightObject = new GameObject("GlobalLight2D");
            lightObject.transform.SetParent(parent, false);
            var light = lightObject.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.color = new Color(0.75f, 0.7f, 1f);
            light.intensity = 0.6f;
            LightingUtility.TargetAllSortingLayers(light);
        }

        private static Camera CreateCamera(Transform target)
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(9.5f, 6.5f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 4.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.04f, 0.02f, 0.1f);
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>();

            // 1280x720 à 80 PPU : 16 x 9 cases visibles, mise à l'échelle entière des pixels.
            var pixelPerfect = cameraObject.AddComponent<PixelPerfectCamera>();
            pixelPerfect.assetsPPU = PixelArt.PixelsPerUnit;
            pixelPerfect.refResolutionX = 1280;
            pixelPerfect.refResolutionY = 720;

            var follow = cameraObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);
            follow.SetBounds(new Rect(0f, 0f, RoomWidth, RoomHeight * RoomCount));
            return camera;
        }
    }
}
