using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// OUTIL TEMPORAIRE (supprimé après usage) : remplace les anciens scripts par les nouveaux
// dans les prefabs et la scène, en recopiant les textes et réglages existants.
public static class SimplifyLevel2
{
    const string PrefabRoot = "Assets/_Project/Prefabs/";
    const string ScenePath = "Assets/_Project/Scenes/Level2_LostWorld.unity";

    // Ordre important : les scripts qui dépendent d'autres scripts sont retirés d'abord.
    static readonly string[] OldTypes =
    {
        "PlayerInteractor", "PlayerPusher", "PlayerFallDetector", "PlayerVisualFx", "CharacterSpriteAnimator", "PlayerController",
        "UnstableTile", "PushBlock", "PressurePad", "RecycleBin", "ResetTerminal", "SequenceSwitch", "MemoryDocument", "Scanner",
        "VirusPatrol", "Checkpoint", "MemoryFragmentPickup", "GateDoor", "FloatEffect", "PulseEffect", "GlitchEffect",
        "CameraShaker", "CameraFollow2D", "LevelEndSequence", "DialogueTrigger", "LevelController", "ClueJournal",
        "HudController", "DialogueController", "ScreenFader", "ZoneTrigger", "TilemapGizmo", "HiddenBridge", "PitMap",
        "SignalGate", "ClueRequirement", "SwitchSequence",
    };

    static Scene scene;

    [MenuItem("Tools/Simplify Level 2 (one shot)")]
    public static void Run()
    {
        AddTags("Block", "Ground", "Void");
        scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // ---------- 1. Lecture des données existantes ----------
        string[] intro = Lines(Find("IntroDialogue").GetComponent<DialogueTrigger>().dialogue);
        string[] revelation = Lines(Find("LevelEndSequence").GetComponent<LevelEndSequence>().revelation);
        var docs = new Dictionary<string, string[]>();
        foreach (string n in new[] { "MemoryLog_01", "MemoryLog_02", "MemoryLog_03" })
            docs[n] = Lines(Find(n).GetComponent<MemoryDocument>().log);
        var letters = new Dictionary<string, string>();
        foreach (string n in new[] { "Terminal_A", "Terminal_B", "Terminal_C", "Terminal_D" })
            letters[n] = Find(n).GetComponent<SequenceSwitch>().label;
        string code = string.Join("", Find("SwitchSequence").GetComponent<SwitchSequence>().correctOrder.Select(s => s.label));
        var virusData = new Dictionary<string, (Vector2, Vector2, float, float)>();
        foreach (string n in new[] { "Virus_B", "VirusCorrupted_C", "Virus_C" })
        {
            VirusPatrol v = Find(n).GetComponent<VirusPatrol>();
            virusData[n] = (v.waypoints[0], v.waypoints[1], v.speed, v.waitTime);
        }
        var zones = new List<(GameObject, ZoneData)>();
        foreach (ZoneTrigger z in AllInScene<ZoneTrigger>())
            zones.Add((z.gameObject, z.zone));
        HudController oldHud = Find("HUD").GetComponent<HudController>();
        DialogueController oldDialogue = Find("DialogueBox").GetComponent<DialogueController>();
        ScreenFader oldFader = Find("ScreenFader").GetComponent<ScreenFader>();
        var spriteSet = AssetDatabase.LoadAssetAtPath<CharacterSpriteSet>("Assets/_Project/Data/Characters/Nova_SpriteSet.asset");
        var cracked = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Sprites/Objects/FloorTileCracked.png");

        // ---------- 2. Prefabs ----------
        EditPrefab("Characters/Nova", root =>
        {
            root.tag = "Player";
            root.GetComponent<Rigidbody2D>().sleepMode = RigidbodySleepMode2D.NeverSleep;
            var move = root.AddComponent<PlayerMovement>();
            var anim = root.AddComponent<PlayerAnimation>();
            anim.player = move;
            anim.spriteRenderer = root.GetComponent<SpriteRenderer>();
            GameObject panel = root.transform.Find("InteractionPanel").gameObject;
            panel.GetComponent<SpriteRenderer>().enabled = true;
            panel.SetActive(false);
            anim.interactionPanel = panel;
            anim.idleDown = spriteSet.idleDown;
            anim.idleUp = spriteSet.idleUp;
            anim.idleSide = spriteSet.idleSide;
            anim.interactSprite = spriteSet.interact;
            anim.walkDown = spriteSet.walkDown;
            anim.walkUp = spriteSet.walkUp;
            anim.walkSide = spriteSet.walkSide;

            var feet = new GameObject("Feet");
            feet.transform.SetParent(root.transform, false);
            feet.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            var circle = feet.AddComponent<CircleCollider2D>();
            circle.isTrigger = false;
            circle.radius = 0.08f;
            feet.AddComponent<PlayerFeet>().player = move;
        });

        EditPrefab("Puzzles/UnstableTile", root =>
        {
            root.tag = "Ground";
            var tile = root.AddComponent<FallingTile>();
            tile.visual = root.transform.Find("Visual").GetComponent<SpriteRenderer>();
            tile.normalSprite = tile.visual.sprite;
            tile.crackedSprite = cracked;
        });

        EditPrefab("Puzzles/PushBlock", root =>
        {
            root.tag = "Block";
            var body = root.GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.mass = 3f;
            body.linearDamping = 8f;
            root.AddComponent<PushableBlock>();
        });

        EditPrefab("Puzzles/HoloPad", root =>
        {
            var box = root.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.5f, 0.5f);
            var pad = root.AddComponent<Pad>();
            pad.visual = root.transform.Find("Visual").GetComponent<SpriteRenderer>();
            pad.glow = root.transform.Find("Glow").GetComponent<Light2D>();
            pad.visual.color = new Color(0.55f, 0.6f, 1f, 0.85f);
            pad.glow.intensity = 0f;
        });

        EditPrefab("Puzzles/RecycleBin", root =>
        {
            var box = root.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.6f, 0.6f);
            root.AddComponent<TrashBin>();
        });

        EditPrefab("Interactables/ResetButton", root =>
        {
            AddRange(root);
            root.AddComponent<ResetButton>();
        });

        EditPrefab("Interactables/SequenceSwitch", root =>
        {
            AddRange(root);
            var terminal = root.AddComponent<Terminal>();
            terminal.visual = root.transform.Find("Visual").GetComponent<SpriteRenderer>();
            terminal.glow = root.transform.Find("Glow").GetComponent<Light2D>();
            terminal.SetColor(new Color(0.8f, 0.8f, 1f, 1f));
        });

        EditPrefab("Interactables/MemoryDocument", root =>
        {
            root.GetComponent<CircleCollider2D>().radius = 1.1f;
            root.AddComponent<MemoryFile>().visual = root.transform.Find("Float/Sprite").GetComponent<SpriteRenderer>();
        });

        EditPrefab("Interactables/Scanner", root =>
        {
            AddRange(root);
            root.AddComponent<ScanScreen>();
        });

        EditPrefab("Enemies/Virus", root => SetupVirus(root, false));
        EditPrefab("Enemies/VirusCorrupted", root => SetupVirus(root, true));

        EditPrefab("Level/Checkpoint", root =>
        {
            var checkpoint = root.AddComponent<CheckpointZone>();
            checkpoint.spawnPoint = root.transform.Find("SpawnPoint");
            checkpoint.hologram = root.transform.Find("Hologram").GetComponent<SpriteRenderer>();
        });

        EditPrefab("Level/MemoryFragment", root =>
        {
            root.AddComponent<Fragment>().crystal = root.transform.Find("Fragment").gameObject;
        });

        EditPrefab("Gates/SlidingDoor", root => { });
        EditPrefab("Gates/LaserGate", root => { });
        EditPrefab("Props/Drone", root => { });

        // ---------- 3. Scène (les instances de prefabs sont déjà mises à jour) ----------
        GameObject nova = Find("Nova");
        var player = nova.GetComponent<PlayerMovement>();

        var cam = Find("Main Camera").AddComponent<CameraFollow>();
        cam.player = nova.transform;

        // Interface
        GameObject hudObject = Find("HUD");
        oldHud = hudObject.GetComponent<HudController>();
        oldDialogue = Find("DialogueBox").GetComponent<DialogueController>();
        oldFader = Find("ScreenFader").GetComponent<ScreenFader>();
        var hud = hudObject.AddComponent<GameHUD>();
        hud.fragmentsText = oldHud.fragmentsLabel;
        hud.cluesText = oldHud.cluesLabel;
        hud.objectiveText = oldHud.objectiveLabel;
        hud.zoneObject = Visible(oldHud.zoneGroup);
        hud.zoneTitleText = oldHud.zoneTitle;
        hud.zoneSubtitleText = oldHud.zoneSubtitle;
        hud.messageObject = Visible(oldHud.toastGroup);
        hud.messageText = oldHud.toastLabel;
        hud.promptObject = Visible(oldHud.promptGroup);
        hud.promptText = oldHud.promptLabel;

        var dialogue = hudObject.AddComponent<DialogueBox>();
        dialogue.panel = Visible(oldDialogue.panel);
        dialogue.panel.SetActive(false);
        dialogue.nameText = oldDialogue.speakerLabel;
        dialogue.messageText = oldDialogue.bodyText;
        dialogue.continueHint = oldDialogue.continueHint;
        dialogue.player = player;

        GameObject black = Visible(oldFader.blackGroup);
        black.SetActive(false);
        GameObject caption = Visible(oldFader.captionGroup);
        caption.SetActive(false);
        TMP_Text captionText = oldFader.caption;

        player.hud = hud;
        player.cameraFollow = cam;
        player.respawnPoint = Find("Checkpoint_A_Boot").transform.Find("SpawnPoint");

        GameObject levelObject = Find("LevelController");
        levelObject.name = "LevelStart";
        var start = levelObject.AddComponent<LevelStart>();
        start.introLines = intro;
        start.dialogueBox = dialogue;

        // Fichiers mémoire
        foreach (var pair in docs)
        {
            var file = Find(pair.Key).GetComponent<MemoryFile>();
            file.lines = pair.Value;
            file.dialogueBox = dialogue;
            file.hud = hud;
            file.player = player;
            if (pair.Key == "MemoryLog_01")
            {
                file.doorToOpen = Find("Door_A_to_B");
                file.doorMessage = "Accès autorisé : Archives fragmentées";
            }
        }

        // Terminaux et code
        var codeObject = new GameObject("TerminalCode");
        codeObject.transform.SetParent(Find("PuzzleControllers").transform, false);
        var terminalCode = codeObject.AddComponent<TerminalCode>();
        terminalCode.correctCode = code;
        terminalCode.laserGate = Find("LaserGate_C_to_D");
        terminalCode.hud = hud;
        terminalCode.cameraFollow = cam;
        var terminals = new List<Terminal>();
        foreach (var pair in letters)
        {
            var terminal = Find(pair.Key).GetComponent<Terminal>();
            terminal.letter = pair.Value;
            terminal.code = terminalCode;
            terminal.hud = hud;
            terminal.player = player;
            terminal.GetComponentInChildren<TextMeshPro>().text = pair.Value;
            terminals.Add(terminal);
        }
        terminalCode.terminals = terminals.ToArray();

        var scanner = Find("Scanner").GetComponent<ScanScreen>();
        scanner.bridge = Find("HiddenBridge");
        scanner.hud = hud;
        scanner.player = player;

        var reset = Find("ResetButton").GetComponent<ResetButton>();
        reset.blocks = new[] { Find("PushBlock_Left").GetComponent<PushableBlock>(), Find("PushBlock_Right").GetComponent<PushableBlock>() };
        reset.hud = hud;
        reset.player = player;

        Find("RecycleBin").GetComponent<TrashBin>().hud = hud;

        var padDoor = Find("Door_B_to_C").AddComponent<PadDoor>();
        padDoor.pad1 = Find("HoloPad_Left").GetComponent<Pad>();
        padDoor.pad2 = Find("HoloPad_Right").GetComponent<Pad>();
        padDoor.hud = hud;
        padDoor.cameraFollow = cam;

        foreach (var pair in virusData)
        {
            var virus = Find(pair.Key).GetComponent<Virus>();
            virus.pointA = pair.Value.Item1;
            virus.pointB = pair.Value.Item2;
            virus.speed = pair.Value.Item3;
            virus.waitTime = pair.Value.Item4;
        }

        foreach (string n in new[] { "Checkpoint_A_Boot", "Checkpoint_B_Archive", "Checkpoint_C_Corrupted" })
        {
            var checkpoint = Find(n).GetComponent<CheckpointZone>();
            checkpoint.player = player;
            checkpoint.hud = hud;
            checkpoint.activated = n == "Checkpoint_A_Boot";
            checkpoint.hologram.color = checkpoint.activated ? new Color(0.75f, 1f, 1f, 0.95f) : new Color(0.6f, 0.75f, 1f, 0.35f);
        }

        var fragment = Find("MemoryFragment").GetComponent<Fragment>();
        fragment.revelationLines = revelation;
        fragment.dialogueBox = dialogue;
        fragment.hud = hud;
        fragment.player = player;
        fragment.cameraFollow = cam;
        GameObject memory = Find("MemoryHologram");
        var memoryRenderer = memory.GetComponent<SpriteRenderer>();
        memoryRenderer.color = new Color(0.7f, 1f, 1f, 1f);
        memory.SetActive(false);
        fragment.memoryHologram = memory;
        fragment.blackScreen = black;
        fragment.captionObject = caption;
        fragment.captionText = captionText;

        foreach (var (go, zone) in zones)
        {
            var title = go.AddComponent<ZoneTitle>();
            title.title = zone.title;
            title.subtitle = zone.subtitle;
            title.objective = zone.objective;
            title.hud = hud;
        }

        // Pont invisible : chaque morceau devient un sol (tag Ground) activé par le scanner
        GameObject bridge = Find("HiddenBridge");
        foreach (Transform segment in bridge.transform)
        {
            segment.tag = "Ground";
            var box = segment.gameObject.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = Vector2.one * (0.8f / segment.localScale.x);
            segment.GetComponent<SpriteRenderer>().color = new Color(0.45f, 1f, 1f, 0.9f);
        }

        // Vide : un trigger (tag Void) sur toutes les cases sombres
        var voidTile = AssetDatabase.LoadAssetAtPath<Tile>("Assets/_Project/Art/Tiles/VoidTile.asset");
        voidTile.colliderType = Tile.ColliderType.Grid;
        EditorUtility.SetDirty(voidTile);
        GameObject voidObject = Find("Void");
        voidObject.tag = "Void";
        voidObject.GetComponent<Tilemap>().RefreshAllTiles();
        voidObject.AddComponent<TilemapCollider2D>().isTrigger = true;

        foreach (string n in new[] { "IntroDialogue", "LevelEndSequence", "Gate_A", "Gate_B", "Gate_C", "Clue01_Requirement", "SwitchSequence" })
            Object.DestroyImmediate(Find(n));

        bridge.SetActive(false);
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            ConvertEffects(root);
            RemoveOld(root);
        }

        // Enregistre les réglages faits sur les instances de prefabs (sinon Unity les perd)
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (!PrefabUtility.IsPartOfPrefabInstance(t.gameObject)) continue;
                PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);
                foreach (Component c in t.GetComponents<Component>())
                {
                    if (c != null) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
                }
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("[SimplifyLevel2] Terminé.");
    }

    // ---------- Aides ----------

    static void SetupVirus(GameObject root, bool glitch)
    {
        root.AddComponent<Virus>().glitchMove = glitch;
        var floating = root.transform.Find("Visual").gameObject.AddComponent<Floating>();
        floating.height = 0.07f;
        floating.speed = 3f;
    }

    static void AddRange(GameObject root)
    {
        var circle = root.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = 1.1f;
    }

    static GameObject Visible(CanvasGroup group)
    {
        group.alpha = 1f;
        return group.gameObject;
    }

    static string[] Lines(DialogueData data)
    {
        var result = new List<string>();
        foreach (DialogueLine line in data.lines)
        {
            string name = "SYSTÈME";
            if (line.speaker == Speaker.Nova) name = "NOVA";
            if (line.speaker == Speaker.Memory) name = "SOUVENIR";
            if (line.speaker == Speaker.Log) name = "FICHIER";
            result.Add(name + " : " + line.text);
        }

        return result.ToArray();
    }

    static void EditPrefab(string path, System.Action<GameObject> edit)
    {
        string fullPath = PrefabRoot + path + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(fullPath);
        edit(root);
        ConvertEffects(root);
        RemoveOld(root);
        PrefabUtility.SaveAsPrefabAsset(root, fullPath);
        PrefabUtility.UnloadPrefabContents(root);
    }

    static void ConvertEffects(GameObject root)
    {
        foreach (FloatEffect old in root.GetComponentsInChildren<FloatEffect>(true))
        {
            var floating = old.gameObject.AddComponent<Floating>();
            floating.height = old.amplitude;
            floating.speed = old.speed;
        }

        foreach (PulseEffect old in root.GetComponentsInChildren<PulseEffect>(true))
        {
            if (old.lightTarget == null) continue;
            var pulsing = old.gameObject.AddComponent<Pulsing>();
            pulsing.glow = old.lightTarget;
            pulsing.minIntensity = old.lightIntensityRange.x;
            pulsing.maxIntensity = old.lightIntensityRange.y;
            pulsing.speed = old.speed;
        }

        foreach (GlitchEffect old in root.GetComponentsInChildren<GlitchEffect>(true))
            old.gameObject.AddComponent<Glitch>().target = old.target;
    }

    static void RemoveOld(GameObject root)
    {
        foreach (string typeName in OldTypes)
        {
            foreach (MonoBehaviour mb in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb != null && mb.GetType().Name == typeName)
                    Object.DestroyImmediate(mb, true);
            }
        }
    }

    static GameObject Find(string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == name) return t.gameObject;
            }
        }

        Debug.LogError("[SimplifyLevel2] Introuvable : " + name);
        return null;
    }

    static List<T> AllInScene<T>() where T : Component
    {
        var list = new List<T>();
        foreach (GameObject root in scene.GetRootGameObjects())
            list.AddRange(root.GetComponentsInChildren<T>(true));
        return list;
    }

    static void AddTags(params string[] tags)
    {
        var manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty list = manager.FindProperty("tags");
        foreach (string tag in tags)
        {
            bool exists = false;
            for (int i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).stringValue == tag) exists = true;
            if (exists) continue;
            list.InsertArrayElementAtIndex(list.arraySize);
            list.GetArrayElementAtIndex(list.arraySize - 1).stringValue = tag;
        }

        manager.ApplyModifiedPropertiesWithoutUndo();
    }
}
