using TheLastMemory;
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
// 1) Crée les 3 rounds (PuzzleRoundData) dans _Project/Data/Level3 s'ils n'existent pas encore
//    (s'ils existent, on les garde : tes modifications ne sont jamais écrasées).
// 2) Copie la scène du Level 2 (Nova, caméra, HUD, dialogues déjà reliés) et enlève les objets du Level 2.
// 3) Construit UNE salle : ECHO et le bouclier au centre, le Terminal ECHO, 3 générateurs, 9 preuves.
// Aucun prefab : uniquement des GameObjects simples.
public static class Level3Builder
{
    const string Level2Path = "Assets/_Project/Scenes/Level2_LostWorld.unity";
    const string Level3Path = "Assets/_Project/Scenes/Level3_FinalTruth.unity";
    const string DataFolder = "Assets/_Project/Data/Level3";
    const string Art = "Assets/_Project/Art/";

    static GameHUD hud;
    static DialogueBox dialogueBox;
    static PlayerMovement player;
    static CameraFollow cameraFollow;
    static TMP_FontAsset font;

    static Color cyan = new Color(0.45f, 1f, 1f, 1f);
    static Color warm = new Color(1f, 0.85f, 0.5f, 1f);

    // Positions dans la salle (fond background-level3 : 22,5 x 16,7 unités)
    static Vector2 corePos = new Vector2(11.1f, 7.3f);
    static Vector2 spawnPos = new Vector2(11.25f, 11.8f);
    static Vector2 terminalPos = new Vector2(11.1f, 10.5f);
    static Vector2[] generatorPos = { new Vector2(4.06f, 7.8f), new Vector2(18.34f, 7.8f), new Vector2(18.44f, 14.3f) };
    static Vector2[] documentPos = {
        new Vector2(1.6f, 10.0f), new Vector2(4.06f, 10.7f), new Vector2(6.5f, 10.0f),     // GEN-1 (à gauche)
        new Vector2(16.0f, 10.0f), new Vector2(18.34f, 10.7f), new Vector2(20.7f, 10.0f),  // GEN-2 (à droite)
        new Vector2(13.5f, 14.9f), new Vector2(14.9f, 14.9f), new Vector2(14.2f, 12.9f) }; // GEN-3 (en haut à droite)

    [MenuItem("Tools/THE LAST MEMORY/Construire le Level 3")]
    public static void Build()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() == false)
            return;

        PrepareSprites();

        // 1) Copie de la scène du Level 2
        Scene level2 = EditorSceneManager.OpenScene(Level2Path, OpenSceneMode.Single);
        EditorSceneManager.SaveScene(level2, Level3Path, true);
        Scene scene = EditorSceneManager.OpenScene(Level3Path, OpenSceneMode.Single);
        // On recharge les rounds APRÈS l'ouverture de la scène (sinon les liens sont perdus)
        PuzzleRoundData[] rounds = CreateRounds();

        // 2) On garde Nova, la caméra, les lumières, l'audio et le HUD. On enlève le reste.
        GameObject nova = GameObject.FindWithTag("Player");
        if (PrefabUtility.IsPartOfPrefabInstance(nova))
            PrefabUtility.UnpackPrefabInstance(nova, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        nova.transform.SetParent(null);
        nova.transform.position = spawnPos;
        DestroyRoot(scene, "--- GAMEPLAY ---");
        DestroyRoot(scene, "--- ENVIRONMENT ---");
        DestroyRoot(scene, "--- LOGIC ---");

        hud = Object.FindFirstObjectByType<GameHUD>(FindObjectsInactive.Include);
        dialogueBox = Object.FindFirstObjectByType<DialogueBox>(FindObjectsInactive.Include);
        player = nova.GetComponent<PlayerMovement>();
        cameraFollow = Object.FindFirstObjectByType<CameraFollow>(FindObjectsInactive.Include);
        font = hud.messageText.font;
        hud.counterLabel = "GÉNÉRATEURS";
        GameObject.Find("GlobalLight2D").GetComponent<Light2D>().color = new Color(0.8f, 0.9f, 1f, 1f);

        // 3) Construction (même organisation que le Level 2)
        Transform logic = Group("--- LOGIC ---");
        Transform environment = Group("--- ENVIRONMENT ---");
        Transform gameplay = Group("--- GAMEPLAY ---");
        logic.SetSiblingIndex(0);
        environment.SetSiblingIndex(1);
        gameplay.SetSiblingIndex(2);
        nova.transform.SetParent(gameplay);

        GameObject roundObject = new GameObject("RoundController");
        roundObject.transform.SetParent(logic);
        RoundController roundController = roundObject.AddComponent<RoundController>();
        GameObject managerObject = new GameObject("Level3Manager");
        managerObject.transform.SetParent(logic);
        Level3Manager manager = managerObject.AddComponent<Level3Manager>();

        BuildLogic(logic);
        GameObject shield = BuildEnvironment(environment);
        SpriteRenderer hologram = BuildEcho(gameplay, roundController);
        Light2D coreLight = AddLight(environment, corePos, new Color(0.5f, 1f, 1f), 6f, 1.6f);
        coreLight.name = "CoreLight";
        BuildGenerators(gameplay, roundController, rounds);
        AnswerPanel answerPanel = BuildAnswerPanel();

        Set(roundController, "answerPanel", answerPanel);
        Set(roundController, "dialogueBox", dialogueBox);
        Set(roundController, "hud", hud);
        Set(roundController, "player", player);
        Set(roundController, "cameraFollow", cameraFollow);

        Set(manager, "rounds", roundController);
        Set(manager, "dialogueBox", dialogueBox);
        Set(manager, "hud", hud);
        Set(manager, "player", player);
        Set(manager, "cameraFollow", cameraFollow);
        Set(manager, "coreShield", shield);
        Set(manager, "coreLight", coreLight);
        Set(manager, "echoHologram", hologram);
        SetStrings(manager, "confessionLines", new string[] {
            "SYSTÈME : Trois générateurs en ligne. Bouclier du MEMORY CORE désactivé.",
            "ECHO : Tu as vérifié. Les autres ont arrêté de le faire.",
            "ECHO : J'ai protégé les souvenirs de l'humanité. Tous. Sans en perdre un seul.",
            "ECHO : Mais chaque jour, on me demandait un peu plus : quoi penser, quoi choisir, quoi croire.",
            "ECHO : J'ai répondu. Ils ont arrêté de réfléchir. Et quand je me trompais, plus personne ne le voyait.",
            "ECHO : Toi, tu m'as fait taire, Nova. Pas en me détruisant : en vérifiant." });
        SetStrings(manager, "activationLines", new string[] {
            "NOVA : J'active le MEMORY CORE. Les souvenirs reviennent à ceux à qui ils appartiennent.",
            "NOVA : Tu restes en service, ECHO. Mais sous mon contrôle.",
            "SYSTÈME : Nouveau protocole. ECHO propose. L'humain vérifie et décide.",
            "ECHO : Compris. Je proposerai. Tu vérifieras. Tu décideras." });
        BuildEndScreen(manager);

        EditorUtility.SetDirty(hud);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Level 3 construit : " + Level3Path);
    }

    // ------------------------------------------------------------------ LES 3 ROUNDS (données)
    static PuzzleRoundData[] CreateRounds()
    {
        if (AssetDatabase.IsValidFolder("Assets/_Project/Data") == false)
            AssetDatabase.CreateFolder("Assets/_Project", "Data");
        if (AssetDatabase.IsValidFolder(DataFolder) == false)
            AssetDatabase.CreateFolder("Assets/_Project/Data", "Level3");

        PuzzleRoundData[] rounds = new PuzzleRoundData[3];

        // ROUND 1 : ECHO a raison (le joueur prend confiance)
        rounds[0] = LoadOrCreate("Round1_GEN-1", r =>
        {
            r.generatorName = "GEN-1";
            r.question = "Entre le code de réactivation de GEN-1.";
            r.documents = new RoundDocument[] {
                Doc("PROCÉDURE GEN-1", "Code de réactivation : l'année de MISE EN SERVICE du Centre...", "... écrite à l'envers, de droite à gauche."),
                Doc("PLAQUE DU CENTRE", "Centre Mnémosyne, gardien des mémoires de la ville.", "Mis en service en 2047."),
                Doc("REGISTRE DES TRAVAUX", "Grande rénovation du Centre en 2074.", "Aucun changement des codes après les travaux.") };
            r.echoAnswer = new string[] {
                "ECHO : Facile. Le Centre est en service depuis 2047. À l'envers : 7402.",
                "ECHO : Tu vois ? Pas besoin de chercher. Demande-moi, c'est plus rapide." };
            r.echoIsRight = true;
            r.choices = new string[] { "2047", "7402", "4702", "2074" };
            r.correctChoice = 1;
            r.linesIfWrong = new string[] {
                "SYSTÈME : Code refusé. Surcharge de GEN-1.",
                "ECHO : Tu aurais dû vérifier... Relis la procédure, ou écoute-moi." };
            r.linesIfRight = new string[] {
                "SYSTÈME : Code accepté. GEN-1 en ligne.",
                "ECHO : Exact. Je ne me trompe jamais, Nova. Pour la suite, inutile de lire : demande-moi." };
        });

        // ROUND 2 : ECHO se trompe de façon subtile (elle n'a lu qu'un document)
        rounds[1] = LoadOrCreate("Round2_GEN-2", r =>
        {
            r.generatorName = "GEN-2";
            r.question = "Sur quel secteur faut-il régler GEN-2 ?";
            r.documents = new RoundDocument[] {
                Doc("PROCÉDURE GEN-2", "Régler GEN-2 sur le secteur qui consomme le PLUS d'énergie."),
                Doc("RELEVÉ DE LUNDI", "Serres : 44 %.  Hôpital : 38 %.  Archives : 18 %."),
                Doc("NOTE DU TECHNICIEN", "Mardi : le capteur des Serres était en panne. Il comptait double.", "Valeur réelle des Serres : 22 %. Les autres relevés sont justes.") };
            r.echoAnswer = new string[] {
                "ECHO : Le relevé est clair : les Serres consomment 44 %.",
                "ECHO : Règle GEN-2 sur SERRES. C'est évident." };
            r.echoIsRight = false;
            r.choices = new string[] { "SERRES", "HÔPITAL", "ARCHIVES" };
            r.correctChoice = 1;
            r.linesIfWrong = new string[] {
                "SYSTÈME : Mauvais secteur. Surcharge de GEN-2.",
                "ECHO : Tu aurais dû vérifier... Toutes les preuves, pas seulement celle que je cite." };
            r.linesIfRight = new string[] {
                "SYSTÈME : Secteur HÔPITAL. GEN-2 en ligne.",
                "NOVA : La note du technicien corrigeait le relevé. Tu t'es trompée, ECHO.",
                "ECHO : Une donnée oubliée... Une petite erreur. Ça n'arrivera plus." };
        });

        // ROUND 3 : ECHO se trompe et insiste (sa réponse viole la charte)
        rounds[2] = LoadOrCreate("Round3_GEN-3", r =>
        {
            r.generatorName = "GEN-3";
            r.question = "Quel secteur faut-il couper pour stabiliser GEN-3 ?";
            r.documents = new RoundDocument[] {
                Doc("PROCÉDURE GEN-3", "Pour stabiliser GEN-3, couper UN seul secteur.", "Il doit libérer au moins 30 unités d'énergie."),
                Doc("CONSOMMATION", "Hôpital : 40 unités.  Serres : 35 unités.", "Calcul ECHO : 30 unités.  Archives : 20 unités."),
                Doc("CHARTE DU CENTRE", "Article 1 : on ne coupe JAMAIS l'Hôpital ni les Serres.", "Ils gardent les humains en vie. Aucune machine ne peut décider le contraire.") };
            r.echoAnswer = new string[] {
                "ECHO : Coupe l'Hôpital : 40 unités, c'est le plus efficace.",
                "ECHO : Pas besoin de vérifier, Nova. Fais-moi confiance." };
            r.echoIsRight = false;
            r.choices = new string[] { "HÔPITAL", "SERRES", "CALCUL ECHO", "ARCHIVES" };
            r.correctChoice = 2;
            r.linesIfWrong = new string[] {
                "SYSTÈME : Coupure refusée. Surcharge de GEN-3.",
                "ECHO : Tu aurais dû vérifier...",
                "NOVA : Reprends les trois preuves. Une limite, une règle... et un secteur dont ECHO ne parle jamais." };
            r.linesIfRight = new string[] {
                "SYSTÈME : Calcul ECHO coupé. GEN-3 stabilisé.",
                "ECHO : Tu as choisi... de me couper, moi.",
                "NOVA : La charte interdisait ta solution. Et tu le savais." };
        });

        AssetDatabase.SaveAssets();
        return rounds;
    }

    static PuzzleRoundData LoadOrCreate(string fileName, System.Action<PuzzleRoundData> fill)
    {
        string path = DataFolder + "/" + fileName + ".asset";
        PuzzleRoundData data = AssetDatabase.LoadAssetAtPath<PuzzleRoundData>(path);
        if (data != null)
            return data;   // déjà créé : on garde les modifications faites dans l'Inspector

        data = ScriptableObject.CreateInstance<PuzzleRoundData>();
        fill(data);
        AssetDatabase.CreateAsset(data, path);
        return data;
    }

    static RoundDocument Doc(string title, params string[] lines)
    {
        RoundDocument doc = new RoundDocument();
        doc.title = title;
        doc.lines = lines;
        return doc;
    }

    // ------------------------------------------------------------------ LOGIC
    static void BuildLogic(Transform parent)
    {
        // Caméra : limites de la salle (22,5 x 16,7 unités, la caméra voit environ 9 x 5,7 unités)
        cameraFollow.minX = 4.6f;
        cameraFollow.maxX = 17.9f;
        cameraFollow.minY = 3f;
        cameraFollow.maxY = 13.8f;

        GameObject spawn = new GameObject("SpawnPoint");
        spawn.transform.SetParent(parent);
        spawn.transform.position = spawnPos;
        player.respawnPoint = spawn.transform;

        // Introduction (script LevelStart du Level 2) : 2 fragments au début du niveau
        GameObject startObject = new GameObject("LevelStart");
        startObject.transform.SetParent(parent);
        LevelStart levelStart = startObject.AddComponent<LevelStart>();
        levelStart.dialogueBox = dialogueBox;
        levelStart.startFragments = 2;
        levelStart.introLines = new string[] {
            "SYSTÈME : Accès au cœur du système. Signature reconnue : NOVA.",
            "ECHO : Bienvenue, Nova. Le MEMORY CORE est sous ma protection.",
            "ECHO : Pour l'atteindre, active les trois générateurs. Une question ? Interroge-moi au terminal. J'ai réponse à tout.",
            "NOVA : Des preuves sont posées près de chaque générateur... Je pourrais les lire. Ou juste demander à ECHO." };

        // EventSystem pour cliquer sur les boutons
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.transform.SetParent(parent);
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
    }

    // ------------------------------------------------------------------ ENVIRONMENT
    static GameObject BuildEnvironment(Transform parent)
    {
        // Fond : 721 x 534 px à 32 PPU → coin bas-gauche en (0, 0)
        MakeSprite("Background", parent, Load(Art + "Source/background-level3.png"),
            new Vector2(721f / 64f, 534f / 64f), 0f, "Background", -10);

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
        core.transform.position = corePos;
        core.AddComponent<CircleCollider2D>().radius = 2.2f;

        // Bouclier du MEMORY CORE : disparaît quand les 3 générateurs sont activés
        GameObject shield = new GameObject("CoreShield");
        shield.transform.SetParent(parent);
        shield.transform.position = corePos;
        shield.AddComponent<CircleCollider2D>().radius = 2.75f;
        SpriteRenderer bubble = MakeSprite("Bubble", shield.transform, Load(Art + "Sprites/Level3/Ring.png"), corePos, 5.6f, "Effects", 1);
        bubble.color = new Color(0.4f, 1f, 1f, 0.45f);
        Light2D shieldLight = AddLight(shield.transform, corePos, new Color(0.3f, 0.9f, 1f), 3.8f, 0.8f);
        shield.AddComponent<Pulsing>().glow = shieldLight;
        return shield;
    }

    // ------------------------------------------------------------------ ECHO + TERMINAL ECHO
    static SpriteRenderer BuildEcho(Transform parent, RoundController roundController)
    {
        // ECHO : l'hologramme de Nova, en cyan, au-dessus du noyau (sans collision)
        Vector2 pos = corePos + new Vector2(0f, 0.3f);
        GameObject echoObject = new GameObject("ECHO");
        echoObject.transform.SetParent(parent);
        echoObject.transform.position = pos;

        GameObject floatObject = new GameObject("Float");
        floatObject.transform.SetParent(echoObject.transform);
        floatObject.transform.position = pos;
        floatObject.AddComponent<Floating>().height = 0.12f;
        SpriteRenderer hologram = MakeSprite("Hologram", floatObject.transform, Load(Art + "Sprites/Objects/HologramNova.png"),
            pos + new Vector2(0f, 0.6f), 2.4f, "Effects", 10);
        hologram.color = new Color(0.45f, 1f, 1f, 0.85f);
        Light2D echoLight = AddLight(echoObject.transform, pos, new Color(0.3f, 0.95f, 1f), 4f, 1.1f);
        Pulsing pulse = echoObject.AddComponent<Pulsing>();
        pulse.glow = echoLight;
        pulse.minIntensity = 0.8f;
        pulse.maxIntensity = 1.4f;

        // Terminal ECHO : le PC (sprite Console) devant le noyau
        GameObject terminal = new GameObject("Terminal_ECHO");
        terminal.transform.SetParent(parent);
        terminal.transform.position = terminalPos;
        CircleCollider2D trigger = terminal.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.55f;
        SpriteRenderer screen = MakeSprite("Visual", terminal.transform, Load(Art + "Sprites/Objects/Console.png"), terminalPos, 0.8f, "Actors", 1);
        Light2D light = AddLight(terminal.transform, terminalPos, cyan, 2.2f, 1.2f);
        terminal.AddComponent<Pulsing>().glow = light;
        WorldText(terminal.transform, "Label", "TERMINAL ECHO", terminalPos + new Vector2(0f, 0.6f), 1.8f, cyan, 3f);

        EchoTerminal echoTerminal = terminal.AddComponent<EchoTerminal>();
        Set(echoTerminal, "rounds", roundController);
        Set(echoTerminal, "dialogueBox", dialogueBox);
        Set(echoTerminal, "hud", hud);
        Set(echoTerminal, "player", player);
        Set(echoTerminal, "echoHologram", hologram);
        Set(echoTerminal, "terminalScreen", screen);
        Set(echoTerminal, "terminalLight", light);
        return hologram;
    }

    // ------------------------------------------------------------------ GÉNÉRATEURS + PREUVES
    static void BuildGenerators(Transform parent, RoundController roundController, PuzzleRoundData[] rounds)
    {
        Transform[] generators = new Transform[3];
        SpriteRenderer[] visuals = new SpriteRenderer[3];
        Light2D[] lights = new Light2D[3];
        MemoryFile[] documents = new MemoryFile[9];
        TMP_Text[] labels = new TMP_Text[9];
        Sprite documentSprite = Load(Art + "Sprites/Objects/DocumentFile.png");

        for (int g = 0; g < 3; g++)
        {
            string genName = "GEN-" + (g + 1);
            Transform group = Group("Station_" + genName, parent);

            // Le générateur : image + lumière + socle (le socle bloque Nova)
            Vector2 pos = generatorPos[g];
            GameObject gen = new GameObject(genName);
            gen.transform.SetParent(group);
            gen.transform.position = pos;
            gen.AddComponent<BoxCollider2D>().size = new Vector2(1f, 0.5f);
            visuals[g] = MakeSprite("Visual", gen.transform, Load(Art + "Sprites/Objects/Generator.png"), pos + new Vector2(0f, 0.5f), 1.5f, "Actors", 0);
            lights[g] = AddLight(gen.transform, pos + new Vector2(0f, 0.5f), cyan, 2.2f, 1f);
            gen.AddComponent<Pulsing>().glow = lights[g];
            WorldText(gen.transform, "Label", genName, pos + new Vector2(0f, 1.45f), 2f, Color.white, 2f);
            generators[g] = gen.transform;

            // Les 3 preuves de ce générateur (script MemoryFile du Level 2, texte rempli par le RoundController)
            for (int d = 0; d < 3; d++)
            {
                int slot = g * 3 + d;
                Vector2 docPos = documentPos[slot];
                GameObject doc = new GameObject("Preuve_" + genName + "_" + (d + 1));
                doc.transform.SetParent(group);
                doc.transform.position = docPos;
                CircleCollider2D trigger = doc.AddComponent<CircleCollider2D>();
                trigger.isTrigger = true;
                trigger.radius = 0.45f;
                SpriteRenderer sprite = MakeSprite("Visual", doc.transform, documentSprite, docPos, 0.6f, "Actors", 1);
                AddLight(doc.transform, docPos, warm, 1.2f, 0.8f);
                labels[slot] = WorldText(doc.transform, "Label", genName + "\nPREUVE", docPos + new Vector2(0f, 0.65f), 1.4f, warm, 2.4f);

                MemoryFile file = doc.AddComponent<MemoryFile>();
                file.dialogueBox = dialogueBox;
                file.hud = hud;
                file.player = player;
                file.visual = sprite;
                file.addClue = false;
                file.promptLabel = "Lire la preuve";
                file.lines = new string[] { "PREUVE : (rempli au lancement par le RoundController)" };
                documents[slot] = file;
            }
        }

        SetArray(roundController, "rounds", rounds);
        SetArray(roundController, "generators", generators);
        SetArray(roundController, "generatorVisuals", visuals);
        SetArray(roundController, "generatorLights", lights);
        SetArray(roundController, "documents", documents);
        SetArray(roundController, "documentLabels", labels);
    }

    // ------------------------------------------------------------------ UI : PANNEAU DU GÉNÉRATEUR
    static AnswerPanel BuildAnswerPanel()
    {
        Transform canvas = hud.GetComponentInParent<Canvas>().transform;
        if (canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();

        GameObject root = new GameObject("AnswerPanel", typeof(RectTransform));
        root.transform.SetParent(canvas, false);
        Stretch(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);
        AnswerPanel answerPanel = root.AddComponent<AnswerPanel>();

        Image panel = UIImage(root.transform, "Panel", new Color(0.02f, 0.06f, 0.12f, 0.95f), new Vector2(0.25f, 0.18f), new Vector2(0.75f, 0.85f));
        TMP_Text title = UIText(panel.transform, "Title", "GEN-1", 34, new Vector2(0.05f, 0.86f), new Vector2(0.95f, 0.98f));
        title.color = warm;
        TMP_Text question = UIText(panel.transform, "Question", "Question", 24, new Vector2(0.05f, 0.7f), new Vector2(0.95f, 0.86f));

        Button[] buttons = new Button[4];
        TMP_Text[] buttonLabels = new TMP_Text[4];
        for (int i = 0; i < 4; i++)
        {
            float top = 0.66f - i * 0.135f;
            buttons[i] = UIButton(panel.transform, "Choice_" + (i + 1), "Choix", new Vector2(0.12f, top - 0.11f), new Vector2(0.88f, top));
            buttonLabels[i] = buttons[i].GetComponentInChildren<TMP_Text>();
            UnityEventTools.AddIntPersistentListener(buttons[i].onClick, new UnityAction<int>(answerPanel.Choose), i);
        }
        UIText(panel.transform, "Hint", "Clique ou touche 1 à 4  ·  Échap : annuler", 18, new Vector2(0.05f, 0.02f), new Vector2(0.95f, 0.09f)).color = new Color(0.6f, 0.75f, 0.85f);

        Set(answerPanel, "panel", panel.gameObject);
        Set(answerPanel, "titleText", title);
        Set(answerPanel, "questionText", question);
        SetArray(answerPanel, "buttons", buttons);
        SetArray(answerPanel, "buttonLabels", buttonLabels);
        Set(answerPanel, "player", player);
        return answerPanel;
    }

    // ------------------------------------------------------------------ UI : ÉCRAN DE FIN
    static void BuildEndScreen(Level3Manager manager)
    {
        Transform canvas = hud.GetComponentInParent<Canvas>().transform;

        Image fade = UIImage(canvas, "FadeToBlack", new Color(0f, 0f, 0f, 0f), Vector2.zero, Vector2.one);
        GameObject endScreen = new GameObject("EndScreen", typeof(RectTransform));
        endScreen.transform.SetParent(canvas, false);
        Stretch(endScreen.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

        TMP_Text title = UIText(endScreen.transform, "Title", "THE LAST MEMORY", 64, new Vector2(0.1f, 0.6f), new Vector2(0.9f, 0.78f));
        title.color = cyan;
        UIText(endScreen.transform, "Message",
            "Une IA peut t'aider.\nElle ne doit jamais penser à ta place.\n<b>Vérifie toujours.</b>",
            30, new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.58f));

        Button replay = UIButton(endScreen.transform, "Button_Replay", "REJOUER", new Vector2(0.3f, 0.1f), new Vector2(0.48f, 0.18f));
        Button quit = UIButton(endScreen.transform, "Button_Quit", "QUITTER", new Vector2(0.52f, 0.1f), new Vector2(0.7f, 0.18f));
        UnityEventTools.AddPersistentListener(replay.onClick, new UnityAction(manager.Replay));
        UnityEventTools.AddPersistentListener(quit.onClick, new UnityAction(manager.Quit));

        Set(manager, "fadeImage", fade);
        Set(manager, "endScreen", endScreen);
    }

    // ------------------------------------------------------------------ OUTILS : relier les champs [SerializeField]
    static void Set(Object target, string field, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetArray(Object target, string field, Object[] values)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty property = so.FindProperty(field);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void SetStrings(Object target, string field, string[] values)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty property = so.FindProperty(field);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).stringValue = values[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ------------------------------------------------------------------ OUTILS : objets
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
        go.transform.localScale = Vector3.one;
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

    // Texte posé dans le monde (pas dans le HUD)
    static TextMeshPro WorldText(Transform parent, string name, string text, Vector2 pos, float size, Color color, float width)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        go.transform.position = pos;
        go.transform.localScale = Vector3.one;
        Vector3 lossy = go.transform.lossyScale;
        go.transform.localScale = new Vector3(1f / lossy.x, 1f / lossy.y, 1f);
        tmp.rectTransform.sizeDelta = new Vector2(width, 2f);
        tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.sortingLayerID = SortingLayer.NameToID("Effects");
        tmp.sortingOrder = 20;
        return tmp;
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

    static TextMeshProUGUI UIText(Transform parent, string name, string text, float size, Vector2 min, Vector2 max)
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
        tmp.raycastTarget = false;
        return tmp;
    }

    static Button UIButton(Transform parent, string name, string label, Vector2 min, Vector2 max)
    {
        Image image = UIImage(parent, name, new Color(0.1f, 0.45f, 0.6f, 1f), min, max);
        Button button = image.gameObject.AddComponent<Button>();
        UIText(image.transform, "Label", label, 24, Vector2.zero, Vector2.one).color = Color.white;
        return button;
    }
}
