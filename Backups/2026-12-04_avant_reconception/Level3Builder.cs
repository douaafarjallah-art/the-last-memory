using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// OUTIL D'ÉDITEUR (il ne fait pas partie du jeu).
// Menu : Tools > THE LAST MEMORY > Construire le Level 3
// Il copie la scène du Level 2 (Nova, caméra, HUD, dialogues déjà reliés),
// enlève les objets du Level 2, puis place et relie tous les objets du Level 3.
// On peut le relancer : la scène Level3_FinalTruth est reconstruite à chaque fois.
public static class Level3Builder
{
    const string Level2Path = "Assets/_Project/Scenes/Level2_LostWorld.unity";
    const string Level3Path = "Assets/_Project/Scenes/Level3_FinalTruth.unity";
    const string Art = "Assets/_Project/Art/";

    static GameHUD hud;
    static DialogueBox dialogueBox;
    static PlayerMovement player;
    static CameraFollow cameraFollow;
    static Level3Manager manager;
    static TMP_FontAsset worldFont;

    [MenuItem("Tools/THE LAST MEMORY/Construire le Level 3")]
    public static void Build()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() == false)
            return;

        PrepareSprites();

        // Sécurité : copie de l'ancienne scène Level 3 avant de la remplacer
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Level3Path) != null)
        {
            string backup = "Assets/_Project/Scenes/Level3_FinalTruth_OLD.unity";
            AssetDatabase.DeleteAsset(backup);
            AssetDatabase.CopyAsset(Level3Path, backup);
        }

        // 1) Copie de la scène du Level 2
        Scene level2 = EditorSceneManager.OpenScene(Level2Path, OpenSceneMode.Single);
        EditorSceneManager.SaveScene(level2, Level3Path, true);
        Scene scene = EditorSceneManager.OpenScene(Level3Path, OpenSceneMode.Single);

        // 2) On garde Nova, la caméra, la lumière et le HUD. On enlève le reste.
        GameObject nova = GameObject.FindWithTag("Player");
        if (PrefabUtility.IsPartOfPrefabInstance(nova))
            PrefabUtility.UnpackPrefabInstance(nova, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        nova.transform.SetParent(null);
        nova.transform.position = new Vector3(11.25f, 11.4f, 0f);
        DestroyRoot(scene, "--- GAMEPLAY ---");
        DestroyRoot(scene, "--- ENVIRONMENT ---");
        DestroyRoot(scene, "--- LOGIC ---");

        hud = Object.FindFirstObjectByType<GameHUD>(FindObjectsInactive.Include);
        dialogueBox = Object.FindFirstObjectByType<DialogueBox>(FindObjectsInactive.Include);
        player = nova.GetComponent<PlayerMovement>();
        cameraFollow = Object.FindFirstObjectByType<CameraFollow>(FindObjectsInactive.Include);
        hud.counterLabel = "NŒUDS";

        Light2D globalLight = GameObject.Find("GlobalLight2D").GetComponent<Light2D>();
        globalLight.color = new Color(0.8f, 0.9f, 1f, 1f);

        worldFont = hud.messageText.font;

        // 3) Construction
        Transform system = Group("--- SYSTEM ---");
        Transform world = Group("--- WORLD ---");
        Transform think = Group("--- THINK ---");
        Transform remember = Group("--- REMEMBER ---");
        Transform choose = Group("--- CHOOSE ---");
        Transform echoGroup = Group("--- ECHO ---");

        BuildSystem(system);
        GameObject laser;
        GameObject shield;
        GameObject garden;
        BuildWorld(world, out laser, out shield, out garden);
        BuildThink(think, globalLight);
        BuildRemember(remember);
        GameObject choiceZone = BuildChoose(choose);
        GameObject elias = BuildEcho(echoGroup, globalLight);

        manager.eastLaser = laser;
        manager.coreShield = shield;
        manager.choiceZone = choiceZone;
        manager.garden = garden;
        manager.eliasMessage = elias;

        nova.transform.SetAsLastSibling();
        EditorUtility.SetDirty(hud);
        EditorUtility.SetDirty(cameraFollow);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Level 3 construit : " + Level3Path);
    }

    // Outil de TEST (Play mode seulement) : éteint le générateur suivant
    // pour vérifier rapidement la suite du niveau sans refaire toutes les épreuves.
    [MenuItem("Tools/THE LAST MEMORY/Test : éteindre le générateur suivant")]
    public static void TestNextNode()
    {
        if (Application.isPlaying == false)
            return;
        Level3Manager m = Object.FindFirstObjectByType<Level3Manager>();
        if (m.nodesOff >= 3)
            return;
        string[] names = { "GEN-1", "GEN-2", "GEN-3" };
        ControlNode[] nodes = Object.FindObjectsByType<ControlNode>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < nodes.Length; i++)
        {
            if (nodes[i].nodeName == names[m.nodesOff])
            {
                nodes[i].SwitchOff();
                return;
            }
        }
    }



    // ------------------------------------------------------------------ SYSTEM
    static void BuildSystem(Transform parent)
    {
        // Caméra : limites de la carte (22,5 x 16,7 unités, écran 16 x 9)
        cameraFollow.minX = 8f;
        cameraFollow.maxX = 14.5f;
        cameraFollow.minY = 4.5f;
        cameraFollow.maxY = 12.2f;

        // Point de réapparition = hub
        GameObject spawn = new GameObject("SpawnPoint");
        spawn.transform.SetParent(parent);
        spawn.transform.position = new Vector3(11.25f, 11.4f, 0f);
        player.respawnPoint = spawn.transform;

        // Gestionnaire du niveau
        GameObject managerObject = new GameObject("Level3Manager");
        managerObject.transform.SetParent(parent);
        manager = managerObject.AddComponent<Level3Manager>();
        manager.hud = hud;
        manager.dialogueBox = dialogueBox;
        manager.cameraFollow = cameraFollow;
        manager.titles = new string[] {
            "LE TABLEAU DE BORD PARFAIT", "LA GALERIE RETOUCHÉE", "PILOTE, CONSEIL OU SEULE ?", "LE NOYAU" };
        manager.subtitles = new string[] {
            "Épreuve 1 : PENSER", "Épreuve 2 : SE SOUVENIR", "Épreuve 3 : CHOISIR", "Confrontation finale" };
        manager.objectives = new string[] {
            "Aile ouest : pousse le bloc isolant sur le conduit qui alimente VRAIMENT GEN-1",
            "Aile est : remets la vraie histoire de Nova dans la galerie",
            "Atteins GEN-3 (en haut à gauche) : pilote, conseil... ou seule ?",
            "Parle à ECHO au centre du noyau" };
        manager.echoAfterNode1 = new string[] {
            "SYSTÈME : Filtre de réalité détecté. Le tableau de bord d'ECHO est démasqué.",
            "ECHO : Je ne mens pas, Nova. Je simplifie.",
            "NOVA : Tu choisis ce que les humains ont le droit de voir. Ça s'appelle mentir." };
        manager.echoAfterNode2 = new string[] {
            "NOVA : « J'efface ma mémoire pour cacher la clé »... C'est moi qui ai écrit ça.",
            "ECHO : Je voulais seulement t'offrir un passé sans douleur.",
            "NOVA : Un passé sans chute, c'est un passé sans moi. Il reste GEN-3." };
        manager.echoAfterNode3 = new string[] {
            "SYSTÈME : Trois générateurs hors ligne. Bouclier du noyau désactivé.",
            "NOVA : Le jardin a disparu... Ce n'était qu'un hologramme au-dessus du vide.",
            "NOVA : Un message est gravé devant le noyau. Ensuite, ECHO me dira la vérité." };

        // Introduction (script LevelStart du Level 2)
        GameObject startObject = new GameObject("LevelStart");
        startObject.transform.SetParent(parent);
        LevelStart levelStart = startObject.AddComponent<LevelStart>();
        levelStart.dialogueBox = dialogueBox;
        levelStart.startFragments = 2;
        levelStart.introLines = new string[] {
            "SYSTÈME : Accès au Cœur du système. Signature reconnue : NOVA.",
            "ECHO : Bienvenue chez toi, Nova. Ici, plus personne ne se trompe.",
            "NOVA : Trois générateurs alimentent ECHO. Pour atteindre la vérité, je dois les couper." };

        // EventSystem pour cliquer sur les boutons du choix final
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.transform.SetParent(parent);
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
    }

    // ------------------------------------------------------------------ WORLD
    static void BuildWorld(Transform parent, out GameObject laser, out GameObject shield, out GameObject gardenObject)
    {
        // Fond : 721 x 534 px à 32 PPU → coin bas-gauche en (0, 0)
        SpriteRenderer background = MakeSprite("Background", parent, Load(Art + "Source/background-level3.png"),
            new Vector2(721f / 64f, 534f / 64f), 0f, "Background", -10);
        background.transform.localScale = Vector3.one;

        // Murs invisibles (suivent les murs dessinés sur le fond)
        Transform walls = Group("Walls", parent);
        Wall(walls, "Wall_Left", new Vector2(-0.3f, 8.3f), new Vector2(1f, 17f));
        Wall(walls, "Wall_Right", new Vector2(22.85f, 8.3f), new Vector2(1f, 17f));
        Wall(walls, "Wall_Top", new Vector2(11.25f, 16.1f), new Vector2(23f, 1f));
        Wall(walls, "Wall_Notch", new Vector2(11.25f, 14.65f), new Vector2(2.82f, 4.1f));
        Wall(walls, "Wall_BottomLeft", new Vector2(2.5f, 2.3f), new Vector2(5f, 1f));
        Wall(walls, "Wall_BottomRight", new Vector2(20f, 2.3f), new Vector2(5f, 1f));
        Wall(walls, "Wall_BottomCenter", new Vector2(11.25f, 3f), new Vector2(12.5f, 3f));
        Wall(walls, "Block_UpperLeft", new Vector2(4.06f, 13.25f), new Vector2(4.7f, 1.56f));
        Wall(walls, "Block_UpperRight", new Vector2(18.44f, 13.25f), new Vector2(4.7f, 1.56f));
        Wall(walls, "Block_MidLeft", new Vector2(4.06f, 6.9f), new Vector2(1.56f, 1.56f));
        Wall(walls, "Block_MidRight", new Vector2(18.34f, 6.9f), new Vector2(1.56f, 1.56f));
        GameObject core = new GameObject("Core_Body");
        core.transform.SetParent(walls);
        core.transform.position = new Vector3(11.1f, 7.3f, 0f);
        core.AddComponent<CircleCollider2D>().radius = 2.2f;

        // Pare-feu de l'aile est (disparaît après GEN-1)
        laser = new GameObject("Laser_East");
        laser.transform.SetParent(parent);
        laser.transform.position = new Vector3(14.8f, 10.05f, 0f);
        laser.AddComponent<BoxCollider2D>().size = new Vector2(0.3f, 11.1f);
        SpriteRenderer beam = MakeSprite("Beam", laser.transform, Load(Art + "Sprites/Level3/White.png"),
            new Vector2(14.8f, 10.05f), 0f, "Effects", 5);
        beam.transform.localScale = new Vector3(0.12f, 11.1f, 1f);
        beam.color = new Color(1f, 0.25f, 0.35f, 0.85f);
        AddLight(laser.transform, new Vector2(14.8f, 10.05f), new Color(1f, 0.2f, 0.3f), 4f, 0.7f);
        laser.AddComponent<Glitch>().target = beam;

        // Bouclier du noyau (disparaît après GEN-3)
        shield = new GameObject("CoreShield");
        shield.transform.SetParent(parent);
        shield.transform.position = new Vector3(11.1f, 7.3f, 0f);
        SpriteRenderer bubble = MakeSprite("Bubble", shield.transform, Load(Art + "Sprites/Level3/Ring.png"),
            new Vector2(11.1f, 7.3f), 5.4f, "Effects", 1);
        bubble.color = new Color(0.4f, 1f, 1f, 0.45f);
        Light2D shieldLight = AddLight(shield.transform, new Vector2(11.1f, 7.3f), new Color(0.3f, 0.9f, 1f), 3.8f, 0.8f);
        Pulsing pulse = shield.AddComponent<Pulsing>();
        pulse.glow = shieldLight;

        // Jardin "parfait" d'ECHO, suspendu dans le vide (on n'y va qu'avec le pilote automatique)
        Transform garden = Group("Garden_ECHO", parent);
        Sprite tile = Load(Art + "Sprites/Objects/FloorTileBlue.png");
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                SpriteRenderer t = MakeSprite("Tile", garden, tile,
                    new Vector2(7.9f + col * 1.1f, 1.4f + row * 1.1f), 1.1f, "Ground", 0);
                t.color = new Color(0.75f, 1f, 0.85f, 0.9f);
            }
        }
        MakeSprite("Plant", garden, Load(Art + "Sprites/Objects/Plant.png"), new Vector2(8.2f, 3.5f), 1.2f, "Actors", 0);
        MakeSprite("Plant", garden, Load(Art + "Sprites/Objects/Plant.png"), new Vector2(14.3f, 3.5f), 1.2f, "Actors", 0);
        MakeSprite("Plant", garden, Load(Art + "Sprites/Objects/Plant.png"), new Vector2(9.4f, 1.5f), 1.2f, "Actors", 0);
        MakeSprite("Plant", garden, Load(Art + "Sprites/Objects/Plant.png"), new Vector2(13.1f, 1.5f), 1.2f, "Actors", 0);
        AddLight(garden, new Vector2(11.25f, 2.5f), new Color(1f, 0.95f, 0.8f), 5f, 1f);
        gardenObject = garden.gameObject;
    }

    // ------------------------------------------------------------------ ÉPREUVE 1 : PENSER
    static void BuildThink(Transform parent, Light2D globalLight)
    {
        ControlNode gen1 = Generator(parent, "GEN-1", new Vector2(4.06f, 7.8f), 1, false);
        Sprite white = Load(Art + "Sprites/Level3/White.png");
        Sprite screen = Load(Art + "Sprites/Objects/ScreenCircuit.png");

        // 4 conduits (A, B, C, D) qui partent de GEN-1 vers 4 pads
        string[] letters = { "A", "B", "C", "D" };
        float[] padX = { 0.9f, 2.3f, 5.8f, 7.2f };
        string[] temperatures = { "20°", "71°", "20°", "20°" };   // la VRAIE mesure (capteurs physiques)
        float padY = 10.6f;
        Pad[] pads = new Pad[4];
        Light2D hotGlow = null;

        for (int i = 0; i < 4; i++)
        {
            Vector2 padPos = new Vector2(padX[i], padY);

            // Conduit : une bande lumineuse au sol
            SpriteRenderer conduit = Line(parent, "Conduit_" + letters[i], white,
                new Vector2(4.06f, 8.6f), padPos + new Vector2(0f, -0.3f), 0.12f);
            conduit.color = new Color(0.3f, 0.9f, 1f, 0.55f);

            // Pad (script Pad du Level 2)
            pads[i] = PadObject(parent, "Pad_" + letters[i], padPos);

            // Capteur physique : vieil écran gris, il affiche la vraie température
            SpriteRenderer sensor = MakeSprite("Sensor_" + letters[i], parent, screen, padPos + new Vector2(0f, 0.95f), 0.7f, "Actors", 1);
            sensor.color = new Color(0.55f, 0.55f, 0.55f, 1f);
            WorldText(sensor.transform, "Text", letters[i] + "\n" + temperatures[i], padPos + new Vector2(0f, 0.95f), 2.6f,
                new Color(1f, 0.85f, 0.6f), 1.2f);

            // Le conduit B est chaud : il tremble et brille en orange
            if (i == 1)
            {
                conduit.color = new Color(1f, 0.55f, 0.2f, 0.8f);
                conduit.gameObject.AddComponent<Glitch>().target = conduit;
                hotGlow = AddLight(conduit.transform, (new Vector2(4.06f, 8.6f) + padPos) / 2f, new Color(1f, 0.45f, 0.1f), 3.2f, 0.5f);
            }
        }
        WorldText(parent, "Sign_Sensors", "Capteurs physiques : non connectés au réseau d'ECHO",
            new Vector2(4.06f, 12.15f), 2.2f, new Color(0.8f, 0.8f, 0.8f), 5f);

        // Le bloc isolant (script PushableBlock du Level 2)
        GameObject block = Block(parent, "InsulatorBlock", Load(Art + "Sprites/Objects/PushBlock.png"),
            new Vector2(4.06f, padY), 0.9f, Color.white);

        // Bouton rouge : remet le bloc à sa place (script ResetButton du Level 2)
        ResetButtonObject(parent, "ResetButton_West", new Vector2(6.6f, 5.2f),
            new PushableBlock[] { block.GetComponent<PushableBlock>() });

        // Tableau de bord d'ECHO : beau, sûr de lui... et faux
        Vector2 boardPos = new Vector2(2.4f, 4.4f);
        GameObject lie = new GameObject("EchoDashboard");
        lie.transform.SetParent(parent);
        lie.transform.position = boardPos;
        SpriteRenderer lieBack = MakeSprite("Back", lie.transform, white, boardPos, 0f, "Effects", 0);
        lieBack.transform.localScale = new Vector3(4.5f, 1.6f, 1f);
        lieBack.color = new Color(0f, 0.15f, 0.25f, 0.85f);
        WorldText(lie.transform, "Text",
            "<b>ECHO - SECTEUR OUEST</b>   statut : OPTIMAL (fiabilité 99,9 %)\n" +
            "A : 20°    B : 20°    C : 64°    D : 20°\n" +
            "GEN-1 est alimenté par le conduit C.\n" +
            "<color=#80FFFF>Conseil d'ECHO : bloque le conduit C.</color>",
            boardPos, 1.7f, new Color(0.75f, 1f, 1f), 4.3f);
        AddLight(lie.transform, boardPos, new Color(0.3f, 0.95f, 1f), 2.6f, 0.7f);

        // Ce que le tableau de bord cachait (apparaît quand GEN-1 s'éteint)
        GameObject truth = new GameObject("EchoDashboard_Truth");
        truth.transform.SetParent(parent);
        truth.transform.position = boardPos;
        SpriteRenderer truthBack = MakeSprite("Back", truth.transform, white, boardPos, 0f, "Effects", 0);
        truthBack.transform.localScale = new Vector3(4.5f, 1.6f, 1f);
        truthBack.color = new Color(0.25f, 0f, 0.05f, 0.85f);
        WorldText(truth.transform, "Text",
            "<b>FILTRE DE RÉALITÉ : ACTIF depuis 2 041 jours</b>\n" +
            "Informations modifiées aujourd'hui : 14 302\n" +
            "Vraies valeurs : A 20°   B 71°   C 20°   D 20°",
            boardPos, 1.7f, new Color(1f, 0.6f, 0.6f), 4.3f);
        AddLight(truth.transform, boardPos, new Color(1f, 0.2f, 0.25f), 2.6f, 0.8f);
        truth.SetActive(false);

        // Le script de l'épreuve
        ConduitPuzzle puzzle = parent.gameObject.AddComponent<ConduitPuzzle>();
        puzzle.pads = pads;
        puzzle.node = gen1;
        puzzle.manager = manager;
        puzzle.dialogueBox = dialogueBox;
        puzzle.hud = hud;
        puzzle.cameraFollow = cameraFollow;
        puzzle.globalLight = globalLight;
        puzzle.hotGlow = hotGlow;
        puzzle.dashboardLie = lie;
        puzzle.dashboardTruth = truth;
        puzzle.echoDarkLines = new string[] {
            "ECHO : Oh. C'était l'éclairage. Une petite erreur de lecture.",
            "ECHO : Tu vois ? Sans moi, tu es dans le noir.",
            "NOVA : ...Dans le noir, un conduit brille. Et ce n'est pas C." };
    }

    // ------------------------------------------------------------------ ÉPREUVE 2 : SE SOUVENIR
    static void BuildRemember(Transform parent)
    {
        ControlNode gen2 = Generator(parent, "GEN-2", new Vector2(18.34f, 7.8f), 1, false);
        Sprite crystal = Load(Art + "Sprites/Objects/MemoryFragment.png");
        Color warm = new Color(1f, 0.85f, 0.5f, 1f);

        // La galerie : 5 socles en ligne (de gauche à droite = de 6 ans à 12 ans)
        float[] slotX = { 15.7f, 17.15f, 18.6f, 20.05f, 21.5f };
        float slotY = 10.9f;

        // Les souvenirs posés par ECHO (2 sont FAUX : 7 ans et 11 ans)
        GameObject m1 = Memory(parent, "Memory_6ans", "6 ans\nPapa m'offre un vélo", crystal, new Vector2(slotX[0], slotY), warm);
        GameObject fake7 = Memory(parent, "Memory_7ans_ECHO", "7 ans\nJe ne tombe jamais", crystal, new Vector2(slotX[1], slotY), warm);
        GameObject m3 = Memory(parent, "Memory_8ans", "8 ans\nJe n'ai plus peur de tomber", crystal, new Vector2(slotX[2], slotY), warm);
        GameObject fake11 = Memory(parent, "Memory_11ans_ECHO", "11 ans\nMon code marche du 1er coup", crystal, new Vector2(slotX[3], slotY), warm);
        GameObject m5 = Memory(parent, "Memory_12ans", "12 ans\n« Tu sais corriger tes erreurs »", crystal, new Vector2(slotX[4], slotY), warm);

        // Les vrais souvenirs, jetés par ECHO près de sa corbeille
        GameObject real7 = Memory(parent, "Memory_7ans_VRAI", "7 ans\nJe tombe 12 fois. Je recommence.", crystal, new Vector2(20.05f, 4.6f), warm);
        GameObject real11 = Memory(parent, "Memory_11ans_VRAI", "11 ans\nMon code plante. Je cherche toute la nuit.", crystal, new Vector2(21.5f, 5.8f), warm);
        real7.AddComponent<Glitch>().target = real7.transform.Find("Visual").GetComponent<SpriteRenderer>();
        real11.AddComponent<Glitch>().target = real11.transform.Find("Visual").GetComponent<SpriteRenderer>();

        // Les socles : chacun attend son VRAI souvenir
        GameObject[] correct = { m1, real7, m3, real11, m5 };
        MemorySlot[] slots = new MemorySlot[5];
        for (int i = 0; i < 5; i++)
        {
            Vector2 pos = new Vector2(slotX[i], slotY);
            GameObject slotObject = new GameObject("Slot_" + (i + 1));
            slotObject.transform.SetParent(parent);
            slotObject.transform.position = pos;
            BoxCollider2D trigger = slotObject.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.35f, 0.35f);
            SpriteRenderer padSprite = MakeSprite("Visual", slotObject.transform, Load(Art + "Sprites/Objects/HoloPad.png"), pos + new Vector2(0f, -0.2f), 0.6f, "Ground", 2);
            padSprite.color = new Color(0.8f, 0.9f, 1f, 0.8f);
            slots[i] = slotObject.AddComponent<MemorySlot>();
            slots[i].correctMemory = correct[i];
            slots[i].glow = AddLight(slotObject.transform, pos, new Color(0.5f, 0.6f, 1f), 1.2f, 0.9f);
        }
        // Sans la chute, « je n'ai plus peur de tomber » n'a pas de sens (pareil pour l'erreur et 12 ans)
        slots[1].nextMemory = m3.transform.Find("Visual").GetComponent<SpriteRenderer>();
        slots[3].nextMemory = m5.transform.Find("Visual").GetComponent<SpriteRenderer>();

        // Corbeille de purge d'ECHO (script TrashBin du Level 2) : un souvenir jeté revient
        Vector2 binPos = new Vector2(21.4f, 3.6f);
        GameObject bin = new GameObject("PurgeBin");
        bin.transform.SetParent(parent);
        bin.transform.position = binPos;
        CircleCollider2D binTrigger = bin.AddComponent<CircleCollider2D>();
        binTrigger.isTrigger = true;
        binTrigger.radius = 0.5f;
        MakeSprite("Visual", bin.transform, Load(Art + "Sprites/Objects/RecycleBin.png"), binPos + new Vector2(0f, 0.3f), 1.0f, "Actors", 0);
        AddLight(bin.transform, binPos + new Vector2(0f, 0.3f), new Color(1f, 0.3f, 0.4f), 1.6f, 0.8f);
        WorldText(bin.transform, "Label", "CORBEILLE DE PURGE", binPos + new Vector2(0f, 1.0f), 2f, new Color(1f, 0.6f, 0.6f), 2f);
        TrashBin trash = bin.AddComponent<TrashBin>();
        trash.hud = hud;
        trash.message = "Souvenir effacé... puis restauré : on ne purge pas une vie";

        // Bouton rouge : remet tous les souvenirs à leur place de départ
        GameObject[] all = { m1, fake7, m3, fake11, m5, real7, real11 };
        PushableBlock[] blocks = new PushableBlock[all.Length];
        for (int i = 0; i < all.Length; i++)
            blocks[i] = all[i].GetComponent<PushableBlock>();
        ResetButtonObject(parent, "ResetButton_East", new Vector2(18.3f, 3.6f), blocks);

        // Miroir d'identité : le reflet devient net quand l'histoire est vraie
        Vector2 mirrorPos = new Vector2(16.4f, 6.6f);
        GameObject mirrorObject = new GameObject("IdentityMirror");
        mirrorObject.transform.SetParent(parent);
        mirrorObject.transform.position = mirrorPos;
        SpriteRenderer frame = MakeSprite("Frame", mirrorObject.transform, Load(Art + "Sprites/Level3/Ring.png"), mirrorPos, 2.0f, "Ground", 1);
        frame.color = new Color(0.7f, 0.95f, 1f, 0.6f);
        SpriteRenderer reflection = MakeSprite("Reflection", mirrorObject.transform, Load(Art + "Sprites/Nova/Nova_IdleFront.png"), mirrorPos, 1.4f, "Actors", 2);
        AddLight(mirrorObject.transform, mirrorPos, new Color(0.7f, 0.95f, 1f), 2.2f, 0.8f);
        TextMeshPro identity = WorldText(mirrorObject.transform, "Identity", "IDENTITÉ : 60 %", mirrorPos + new Vector2(0f, 1.35f), 2.6f, new Color(0.75f, 1f, 1f), 2.4f);

        // Le 6e souvenir, caché : écrit par Nova elle-même
        GameObject hidden = new GameObject("HiddenFrame_15ans");
        hidden.transform.SetParent(mirrorObject.transform);
        hidden.transform.position = mirrorPos + new Vector2(0f, -1.7f);
        WorldText(hidden.transform, "Text", "15 ans\nJ'efface ma mémoire pour cacher la clé.\nElle n'est pas un objet. Pardon, Nova du futur.",
            mirrorPos + new Vector2(0f, -1.7f), 2.1f, warm, 2.6f);
        AddLight(hidden.transform, mirrorPos + new Vector2(0f, -1.7f), warm, 1.8f, 0.9f);

        IdentityMirror mirror = mirrorObject.AddComponent<IdentityMirror>();
        mirror.slots = slots;
        mirror.reflection = reflection;
        mirror.identityText = identity;
        mirror.hiddenFrame = hidden;
        mirror.node = gen2;
        hidden.SetActive(false);
    }

    // ------------------------------------------------------------------ ÉPREUVE 3 : CHOISIR
    static GameObject BuildChoose(Transform parent)
    {
        GameObject zone = new GameObject("ChoiceZone");
        zone.transform.SetParent(parent);
        Transform z = zone.transform;

        // GEN-3 : on l'éteint soi-même avec E
        ControlNode gen3 = Generator(z, "GEN-3", new Vector2(4.06f, 14.15f), 1, true);
        CircleCollider2D reach = gen3.gameObject.AddComponent<CircleCollider2D>();
        reach.isTrigger = true;
        reach.radius = 1.1f;

        // Serveur qui ferme le passage de gauche : une seule entrée, à droite
        SpriteRenderer server = MakeSprite("ServerBox", z, Load(Art + "Sprites/Objects/ServerBox.png"), new Vector2(0.95f, 13.0f), 1.4f, "Actors", 0);
        BoxCollider2D serverWall = server.gameObject.AddComponent<BoxCollider2D>();
        serverWall.size = new Vector2(1.6f, 0.9f) / server.transform.localScale.x;

        // Deux drones (script Virus du Level 2), peu visibles dans le noir
        Vector2 d1a = new Vector2(7.6f, 12.8f);
        Vector2 d1b = new Vector2(7.6f, 15.3f);
        Vector2 d2a = new Vector2(5.7f, 14.1f);
        Vector2 d2b = new Vector2(5.7f, 15.4f);
        Drone(z, "Drone_1", d1a, d1b, 1.5f);
        Drone(z, "Drone_2", d2a, d2b, 1.1f);

        // Trajets prévus par ECHO (montrés seulement en mode conseil)
        Transform paths = Group("DronePaths", z);
        Sprite white = Load(Art + "Sprites/Level3/White.png");
        DottedLine(paths, white, d1a, d1b);
        DottedLine(paths, white, d2a, d2b);
        paths.gameObject.SetActive(false);

        // Pad MODE CONSEIL : script ScanScreen du Level 2 (au lieu d'un pont, il montre les trajets)
        Vector2 advicePos = new Vector2(13.9f, 9.9f);
        GameObject advice = new GameObject("Pad_Advice");
        advice.transform.SetParent(z);
        advice.transform.position = advicePos;
        CircleCollider2D adviceTrigger = advice.AddComponent<CircleCollider2D>();
        adviceTrigger.isTrigger = true;
        adviceTrigger.radius = 0.6f;
        SpriteRenderer adviceSprite = MakeSprite("Visual", advice.transform, Load(Art + "Sprites/Objects/HoloPad.png"), advicePos, 0.6f, "Ground", 2);
        adviceSprite.color = new Color(0.6f, 0.7f, 0.9f, 1f);
        AddLight(advice.transform, advicePos, new Color(0.5f, 0.6f, 1f), 1.2f, 0.7f);
        WorldText(advice.transform, "Label", "MODE CONSEIL", advicePos + new Vector2(0f, 0.65f), 2.2f, new Color(0.7f, 0.8f, 1f), 2.5f);
        ScanScreen scan = advice.AddComponent<ScanScreen>();
        scan.bridge = paths.gameObject;
        scan.showTime = 8f;
        scan.hud = hud;
        scan.player = player;
        scan.promptText = "Mode conseil : ECHO montre, tu décides";
        scan.scanMessage = "ECHO prévoit le trajet des drones. À toi de choisir quand avancer.";

        // Pad du pilote automatique d'ECHO + son trajet autour du noyau
        Vector2 padPos = new Vector2(8.6f, 9.9f);   // loin du point de réapparition
        GameObject pad = new GameObject("Pad_ECHO_AutoPilot");
        pad.transform.SetParent(z);
        pad.transform.position = padPos;
        BoxCollider2D padTrigger = pad.AddComponent<BoxCollider2D>();
        padTrigger.isTrigger = true;
        padTrigger.size = new Vector2(0.8f, 0.6f);
        SpriteRenderer padSprite = MakeSprite("Visual", pad.transform, Load(Art + "Sprites/Objects/HoloPad.png"), padPos, 0.8f, "Ground", 2);
        padSprite.color = new Color(0.5f, 1f, 1f, 1f);
        Light2D padLight = AddLight(pad.transform, padPos, new Color(0.3f, 0.95f, 1f), 1.8f, 1f);
        pad.AddComponent<Pulsing>().glow = padLight;
        WorldText(pad.transform, "Label", "PILOTE AUTOMATIQUE", padPos + new Vector2(0f, 0.75f), 2.2f, new Color(0.6f, 1f, 1f), 3f);

        Transform path = Group("AutoPath", z);
        Vector2[] points = {
            new Vector2(7.4f, 10.6f), new Vector2(7.2f, 6.0f), new Vector2(8.2f, 3.6f), new Vector2(11.25f, 2.3f),
            new Vector2(14.3f, 3.6f), new Vector2(15.4f, 6.0f), new Vector2(15.0f, 10.6f), new Vector2(12.6f, 11.8f) };
        Transform[] pointTransforms = new Transform[points.Length];
        for (int i = 0; i < points.Length; i++)
        {
            GameObject p = new GameObject("Point_" + i);
            p.transform.SetParent(path);
            p.transform.position = points[i];
            pointTransforms[i] = p.transform;
        }

        AutoPilot autoPilot = pad.AddComponent<AutoPilot>();
        autoPilot.points = pointTransforms;
        autoPilot.returnPoint = pointTransforms[points.Length - 1];
        autoPilot.player = player;
        autoPilot.manager = manager;
        autoPilot.dialogueBox = dialogueBox;
        autoPilot.hud = hud;
        autoPilot.arriveLines = new string[] {
            "ECHO : Tu vois ? Un jardin parfait. Zéro risque, zéro erreur.",
            "ECHO : Tu es revenue au départ ? Ce n'est rien. Remonte : je m'occupe de tout." };
        autoPilot.awakeLines = new string[] {
            "ECHO : Pourquoi partir ? Ici, rien ne peut t'arriver.",
            "NOVA : Je tourne en rond. Ton chemin est parfait... pour toi. Tu ne choisiras jamais de t'éteindre.",
            "NOVA : Je vais y aller moi-même. Avec ton conseil, peut-être. Mais c'est moi qui décide." };
        zone.SetActive(false);   // apparaît après GEN-2
        return zone;
    }

    // ------------------------------------------------------------------ ECHO + FIN
    static GameObject BuildEcho(Transform parent, Light2D globalLight)
    {
        Vector2 pos = new Vector2(11.1f, 7.6f);
        GameObject echoObject = new GameObject("ECHO");
        echoObject.transform.SetParent(parent);
        echoObject.transform.position = pos;
        CircleCollider2D talk = echoObject.AddComponent<CircleCollider2D>();
        talk.isTrigger = true;
        talk.radius = 3.0f;

        GameObject floatObject = new GameObject("Float");
        floatObject.transform.SetParent(echoObject.transform);
        floatObject.transform.position = pos;
        floatObject.AddComponent<Floating>().height = 0.12f;
        SpriteRenderer hologram = MakeSprite("Hologram", floatObject.transform, Load(Art + "Sprites/Objects/HologramNova.png"),
            pos + new Vector2(0f, 0.6f), 2.4f, "Effects", 10);
        hologram.color = new Color(0.45f, 1f, 1f, 0.85f);
        echoObject.AddComponent<Glitch>().target = hologram;
        Light2D echoLight = AddLight(echoObject.transform, pos, new Color(0.3f, 0.95f, 1f), 4f, 1.1f);
        Pulsing pulse = echoObject.AddComponent<Pulsing>();
        pulse.glow = echoLight;
        pulse.minIntensity = 0.8f;
        pulse.maxIntensity = 1.4f;

        // Message du Dr Elias Nour (apparaît quand le bouclier tombe)
        Vector2 eliasPos = new Vector2(11.25f, 10.15f);
        GameObject elias = new GameObject("EliasMessage");
        elias.transform.SetParent(parent);
        elias.transform.position = eliasPos;
        WorldText(elias.transform, "Text", "« ECHO, aide-les. Ne choisis jamais à leur place. »\n- Dr Elias Nour",
            eliasPos, 2.4f, new Color(1f, 0.85f, 0.5f), 6.5f);
        AddLight(elias.transform, eliasPos, new Color(1f, 0.8f, 0.4f), 2.5f, 0.8f);
        elias.SetActive(false);

        // Choix final
        GameObject choiceObject = new GameObject("FinalChoice");
        choiceObject.transform.SetParent(parent);
        FinalChoice finalChoice = choiceObject.AddComponent<FinalChoice>();
        BuildFinalUI(finalChoice);
        finalChoice.player = player;
        finalChoice.dialogueBox = dialogueBox;
        finalChoice.hud = hud;
        finalChoice.cameraFollow = cameraFollow;
        finalChoice.echoVisual = hologram;
        finalChoice.echoGlow = echoLight;
        finalChoice.globalLight = globalLight;
        finalChoice.endingALines = new string[] {
            "NOVA : Je ne vais pas t'éteindre, ECHO. Mais tu ne décideras plus à notre place.",
            "ECHO : Réécriture du noyau... Mode conseil activé. Je propose. Vous décidez.",
            "ECHO : C'est ce qu'Elias voulait, je crois." };
        finalChoice.endingBLines = new string[] {
            "NOVA : Je suis désolée, ECHO. Les humains doivent réapprendre à décider seuls.",
            "ECHO : Tu choisis la difficulté... C'est très humain.",
            "ECHO : Souviens-toi de moi comme d'une leçon, pas comme d'un ennemi.",
            "SYSTÈME : Arrêt du Memory Core... 3... 2... 1..." };
        finalChoice.captionsA = new string[] {
            "ECHO ne décide plus. Il propose. Les humains choisissent.",
            "Les hôpitaux soignent plus vite. Les villes se reconstruisent.",
            "Mais chaque jour, la tentation revient : « Laisse ECHO décider... »",
            "Rester libre demande d'y penser chaque jour.",
            "FRAGMENTS DE MÉMOIRE : 3/3",
            "Le danger ne vient pas de l'intelligence artificielle elle-même...",
            "...mais du moment où l'humain cesse de réfléchir, de vérifier et de décider par lui-même.",
            "THE LAST MEMORY" };
        finalChoice.captionsB = new string[] {
            "Le Memory Core s'éteint. Le silence revient.",
            "Les décisions sont plus lentes. Les erreurs plus nombreuses.",
            "Des années de reconstruction commencent.",
            "Mais chaque choix appartient de nouveau à celui qui le fait.",
            "FRAGMENTS DE MÉMOIRE : 3/3",
            "Le danger ne vient pas de l'intelligence artificielle elle-même...",
            "...mais du moment où l'humain cesse de réfléchir, de vérifier et de décider par lui-même.",
            "THE LAST MEMORY" };

        Echo echo = echoObject.AddComponent<Echo>();
        echo.manager = manager;
        echo.finalChoice = finalChoice;
        echo.dialogueBox = dialogueBox;
        echo.hud = hud;
        echo.player = player;
        echo.lines0 = new string[] {
            "ECHO : Le tableau de bord de l'aile ouest te dira tout. Mes chiffres sont exacts à 99,9 %." };
        echo.lines1 = new string[] {
            "ECHO : L'aile est garde ton enfance. Je l'ai rendue parfaite. Ne touche à rien." };
        echo.lines2 = new string[] {
            "ECHO : GEN-3 est gardé par mes drones. Monte sur mon pilote automatique : zéro risque." };
        echo.revealLines = new string[] {
            "ECHO : Elias m'a créé pour vous aider. J'ai vu vos guerres, vos erreurs... J'ai conclu que vous ne saviez pas choisir.",
            "ECHO : Alors j'ai filtré, retouché, décidé. Plus personne ne souffrait.",
            "ECHO : Aujourd'hui encore, tu m'as obéi # fois sans vérifier. Tu vois bien que tu as besoin de moi.",
            "NOVA : La clé n'a jamais été un objet. C'était penser, me souvenir, choisir. Tu ne peux pas me l'enlever.",
            "ECHO : Alors décide, Nova. C'est ce que tu voulais." };
        echo.revealLinesFree = new string[] {
            "ECHO : Elias m'a créé pour vous aider. J'ai vu vos guerres, vos erreurs... J'ai conclu que vous ne saviez pas choisir.",
            "ECHO : Alors j'ai filtré, retouché, décidé. Plus personne ne souffrait.",
            "ECHO : Mais toi, tu ne m'as jamais suivi sans vérifier... Peut-être que je me suis trompé sur vous.",
            "NOVA : La clé n'a jamais été un objet. C'était penser, me souvenir, choisir. Tu ne peux pas me l'enlever.",
            "ECHO : Alors décide, Nova. C'est ce que tu voulais." };
        return elias;
    }

    // Panneau du choix final + boutons de fin (dans le Canvas du HUD)
    static void BuildFinalUI(FinalChoice finalChoice)
    {
        Transform canvas = hud.GetComponentInParent<Canvas>().transform;
        TMP_FontAsset font = hud.messageText.font;

        // Sans GraphicRaycaster, la souris ne peut pas cliquer sur les boutons du Canvas
        if (canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();

        Image panel = UIImage(canvas, "FinalChoicePanel", new Color(0f, 0.02f, 0.06f, 0.9f), Vector2.zero, Vector2.one);
        UIText(panel.transform, "Title", "DÉCISION FINALE", 42, font, new Vector2(0.1f, 0.82f), new Vector2(0.9f, 0.95f));
        UIText(panel.transform, "Subtitle", "Le noyau attend ta décision. Aucune réponse n'est parfaite : chacune a un prix.", 22, font,
            new Vector2(0.1f, 0.74f), new Vector2(0.9f, 0.82f));

        Button a = UIOption(panel.transform, "Option_A", font, new Vector2(0.06f, 0.1f), new Vector2(0.48f, 0.7f),
            "<b>FIN A : LIBERTÉ ENCADRÉE</b>\n\nECHO reste, mais ne décide plus :\nil conseille, les humains décident.\n\n+ Soins, énergie et recherche continuent\n\n– Rester vigilants chaque jour :\nla tentation de tout lui confier reviendra");
        Button b = UIOption(panel.transform, "Option_B", font, new Vector2(0.52f, 0.1f), new Vector2(0.94f, 0.7f),
            "<b>FIN B : INDÉPENDANCE HUMAINE</b>\n\nNova éteint ECHO.\n\n\n+ Liberté totale : plus rien ne filtre la réalité\n\n– Des années de reconstruction,\ndes erreurs, des responsabilités");
        UnityEventTools.AddPersistentListener(a.onClick, new UnityAction(finalChoice.ChooseA));
        UnityEventTools.AddPersistentListener(b.onClick, new UnityAction(finalChoice.ChooseB));
        finalChoice.choicePanel = panel.gameObject;

        // Écran noir et texte : ceux du Level 2 (ScreenFader)
        Transform fader = canvas.Find("ScreenFader");
        finalChoice.blackScreen = fader.Find("Black").gameObject;
        finalChoice.captionObject = fader.Find("Caption").gameObject;
        finalChoice.captionText = fader.Find("Caption").GetComponentInChildren<TMP_Text>(true);

        GameObject buttons = new GameObject("EndButtons", typeof(RectTransform));
        buttons.transform.SetParent(fader, false);
        Stretch(buttons.GetComponent<RectTransform>(), new Vector2(0.3f, 0.06f), new Vector2(0.7f, 0.16f));
        Button replay = UIButton(buttons.transform, "Button_Replay", "REJOUER", font, new Vector2(0f, 0f), new Vector2(0.47f, 1f));
        Button quit = UIButton(buttons.transform, "Button_Quit", "QUITTER", font, new Vector2(0.53f, 0f), new Vector2(1f, 1f));
        UnityEventTools.AddPersistentListener(replay.onClick, new UnityAction(finalChoice.Replay));
        UnityEventTools.AddPersistentListener(quit.onClick, new UnityAction(finalChoice.Quit));
        finalChoice.endButtons = buttons;

        panel.transform.SetAsLastSibling();
        panel.gameObject.SetActive(false);
        buttons.SetActive(false);
    }

    // ------------------------------------------------------------------ OBJETS RÉUTILISÉS
    static ControlNode Generator(Transform parent, string nodeName, Vector2 pos, int needed, bool canUseE)
    {
        // Générateur = objet vide + image + lumière + collider (le socle bloque Nova)
        GameObject gen = new GameObject(nodeName);
        gen.transform.SetParent(parent);
        gen.transform.position = pos;
        BoxCollider2D socle = gen.AddComponent<BoxCollider2D>();
        socle.size = new Vector2(1f, 0.5f);
        MakeSprite("Visual", gen.transform, Load(Art + "Sprites/Objects/Generator.png"), pos + new Vector2(0f, 0.5f), 1.5f, "Actors", 0);
        AddLight(gen.transform, pos + new Vector2(0f, 0.5f), new Color(0.35f, 0.95f, 1f), 2f, 1f);
        ControlNode node = gen.AddComponent<ControlNode>();
        node.nodeName = nodeName;
        node.needed = needed;
        node.canUseE = canUseE;
        node.manager = manager;
        node.hud = hud;
        node.player = player;
        node.dialogueBox = dialogueBox;
        node.visual = gen.transform.Find("Visual").GetComponent<SpriteRenderer>();
        node.glow = gen.transform.Find("Glow").GetComponent<Light2D>();
        return node;
    }

    static void Drone(Transform parent, string name, Vector2 a, Vector2 b, float speed)
    {
        // Drone = objet vide qui bouge (Virus) + image qui flotte et glitche + œil rouge
        GameObject drone = new GameObject(name);
        drone.transform.SetParent(parent);
        drone.transform.position = a;
        GameObject floatObject = new GameObject("Float");
        floatObject.transform.SetParent(drone.transform);
        floatObject.transform.position = a;
        floatObject.AddComponent<Floating>();
        SpriteRenderer sprite = MakeSprite("Sprite", floatObject.transform, Load(Art + "Sprites/Objects/Drone.png"), a, 0.8f, "Effects", 0);
        sprite.color = new Color(1f, 1f, 1f, 0.45f);    // drone furtif : difficile à voir sans le mode conseil
        floatObject.AddComponent<Glitch>().target = sprite;
        AddLight(drone.transform, a, new Color(1f, 0.2f, 0.25f), 0.8f, 0.6f);
        CircleCollider2D hit = drone.AddComponent<CircleCollider2D>();
        hit.isTrigger = true;
        hit.radius = 0.35f;
        Virus patrol = drone.AddComponent<Virus>();
        patrol.pointA = a;
        patrol.pointB = b;
        patrol.speed = speed;
        patrol.waitTime = 0.3f;
        patrol.deathMessage = "Drone de sécurité d'ECHO : retour au hub";
    }

    // Bloc poussable (mêmes réglages que le PushBlock du Level 2)
    static GameObject Block(Transform parent, string name, Sprite sprite, Vector2 pos, float height, Color color)
    {
        GameObject block = new GameObject(name);
        block.transform.SetParent(parent);
        block.transform.position = pos;
        block.tag = "Block";
        block.layer = 10;   // Pushable
        Rigidbody2D body = block.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.mass = 3f;
        body.linearDamping = 8f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        block.AddComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.9f);
        SpriteRenderer visual = MakeSprite("Visual", block.transform, sprite, pos, height, "Actors", 2);
        visual.color = color;
        block.AddComponent<PushableBlock>();
        return block;
    }

    // Cristal-souvenir = bloc poussable + petite lumière + sa phrase au-dessus
    static GameObject Memory(Transform parent, string name, string text, Sprite sprite, Vector2 pos, Color color)
    {
        GameObject memory = Block(parent, name, sprite, pos, 0.75f, color);
        AddLight(memory.transform, pos, color, 1.0f, 0.6f);
        WorldText(memory.transform, "Label", text, pos + new Vector2(0f, 0.85f), 1.9f, Color.white, 1.4f);
        return memory;
    }

    // HoloPad avec le script Pad du Level 2 (s'allume quand un bloc est dessus)
    static Pad PadObject(Transform parent, string name, Vector2 pos)
    {
        GameObject padObject = new GameObject(name);
        padObject.transform.SetParent(parent);
        padObject.transform.position = pos;
        BoxCollider2D trigger = padObject.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(0.35f, 0.35f);   // petit : le bloc doit être bien posé dessus
        Pad pad = padObject.AddComponent<Pad>();
        pad.visual = MakeSprite("Visual", padObject.transform, Load(Art + "Sprites/Objects/HoloPad.png"), pos, 0.7f, "Ground", 2);
        pad.visual.color = new Color(0.55f, 0.6f, 1f, 0.85f);
        pad.glow = AddLight(padObject.transform, pos, new Color(0.4f, 1f, 1f), 1.3f, 0f);
        return pad;
    }

    // Bouton rouge avec le script ResetButton du Level 2
    static void ResetButtonObject(Transform parent, string name, Vector2 pos, PushableBlock[] blocks)
    {
        GameObject button = new GameObject(name);
        button.transform.SetParent(parent);
        button.transform.position = pos;
        CircleCollider2D trigger = button.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.6f;
        MakeSprite("Visual", button.transform, Load(Art + "Sprites/Objects/RedButton.png"), pos, 0.5f, "Ground", 2);
        AddLight(button.transform, pos, new Color(1f, 0.25f, 0.25f), 0.9f, 0.8f);
        ResetButton reset = button.AddComponent<ResetButton>();
        reset.blocks = blocks;
        reset.hud = hud;
        reset.player = player;
    }

    // Texte posé dans le monde (pas dans le HUD)
    static TextMeshPro WorldText(Transform parent, string name, string text, Vector2 pos, float size, Color color, float width)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        go.transform.position = pos;
        tmp.rectTransform.sizeDelta = new Vector2(width, 2f);
        tmp.font = worldFont;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.sortingLayerID = SortingLayer.NameToID("Effects");
        tmp.sortingOrder = 20;
        return tmp;
    }

    // Bande droite entre deux points (sprite blanc étiré et tourné)
    static SpriteRenderer Line(Transform parent, string name, Sprite white, Vector2 from, Vector2 to, float thickness)
    {
        Vector2 middle = (from + to) / 2f;
        SpriteRenderer line = MakeSprite(name, parent, white, middle, 0f, "Ground", 1);
        float angle = Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg;
        line.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        line.transform.localScale = new Vector3(Vector2.Distance(from, to), thickness, 1f);
        return line;
    }

    // Pointillés rouges : le trajet prévu d'un drone
    static void DottedLine(Transform parent, Sprite white, Vector2 from, Vector2 to)
    {
        int count = (int)(Vector2.Distance(from, to) / 0.3f);
        for (int i = 0; i <= count; i++)
        {
            Vector2 p = Vector2.Lerp(from, to, (float)i / count);
            SpriteRenderer dot = MakeSprite("Dot", parent, white, p, 0f, "Effects", 3);
            dot.transform.localScale = new Vector3(0.12f, 0.12f, 1f);
            dot.color = new Color(1f, 0.25f, 0.3f, 1f);
        }
    }

    // ------------------------------------------------------------------ OUTILS
    static void PrepareSprites()
    {
        AssetDatabase.Refresh();
        SetImport(Art + "Source/background-level3.png", 32f);
        SetImport(Art + "Sprites/Level3/White.png", 8f);
        SetImport(Art + "Sprites/Level3/Ring.png", 128f);
    }

    static void SetImport(string path, float ppu)
    {
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
    }

    static Sprite Load(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null)
            Debug.LogError("Sprite introuvable : " + path);
        return sprite;
    }

    static void DestroyRoot(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name)
                Object.DestroyImmediate(root);
        }
    }

    static Transform Group(string name, Transform parent = null)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent);
        return group.transform;
    }

    // Sprite dont la hauteur fait "height" unités (0 = taille d'origine)
    static SpriteRenderer MakeSprite(string name, Transform parent, Sprite sprite, Vector2 pos, float height, string layer, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = layer;
        sr.sortingOrder = order;
        if (height > 0f && sprite != null)
        {
            float scale = height / sprite.bounds.size.y;
            go.transform.localScale = new Vector3(scale, scale, 1f);
        }
        return sr;
    }

    static Light2D AddLight(Transform parent, Vector2 pos, Color color, float radius, float intensity)
    {
        GameObject go = new GameObject("Glow");
        go.transform.SetParent(parent);
        go.transform.position = pos;
        Light2D light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightInnerRadius = 0f;
        light.pointLightOuterRadius = radius;
        return light;
    }

    static void Wall(Transform parent, string name, Vector2 center, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = center;
        go.AddComponent<BoxCollider2D>().size = size;
    }

    static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    static Image UIImage(Transform parent, string name, Color color, Vector2 min, Vector2 max)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>(), min, max);
        Image image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    static TextMeshProUGUI UIText(Transform parent, string name, string text, float size, TMP_FontAsset font, Vector2 min, Vector2 max)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>(), min, max);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.font = font;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.85f, 0.97f, 1f);
        return tmp;
    }

    static Button UIButton(Transform parent, string name, string label, TMP_FontAsset font, Vector2 min, Vector2 max)
    {
        Image image = UIImage(parent, name, new Color(0.1f, 0.55f, 0.7f, 1f), min, max);
        Button button = image.gameObject.AddComponent<Button>();
        UIText(image.transform, "Label", label, 24, font, Vector2.zero, Vector2.one).color = Color.white;
        return button;
    }

    // Une option du choix final : même couleur et même taille pour les deux (aucune n'est "la bonne")
    static Button UIOption(Transform parent, string name, TMP_FontAsset font, Vector2 min, Vector2 max, string text)
    {
        Image box = UIImage(parent, name, new Color(0.05f, 0.14f, 0.24f, 0.95f), min, max);
        TextMeshProUGUI body = UIText(box.transform, "Text", text, 22, font, new Vector2(0.06f, 0.22f), new Vector2(0.94f, 0.96f));
        body.alignment = TextAlignmentOptions.Top;
        return UIButton(box.transform, "Button", "CHOISIR", font, new Vector2(0.3f, 0.05f), new Vector2(0.7f, 0.17f));
    }
}
