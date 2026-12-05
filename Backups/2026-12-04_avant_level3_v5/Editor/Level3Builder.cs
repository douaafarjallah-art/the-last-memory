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
// Aucun prefab : uniquement des GameObjects simples.
// On peut le relancer : la scène Level3_FinalTruth est reconstruite à chaque fois.
//
// Plan de la carte (fond background-level3, 22,5 x 16,7 unités) :
//   HUB (haut, centre)       : arrivée de Nova, ECHO au-dessus du noyau
//   SALLE 1 PENSER (ouest)   : 6 journaux, console de cause, Soumettre, GEN-1
//   SALLE 2 COMPRENDRE (est) : 5 socles + socle IMPLANTÉ, Restaurer, GEN-2   (laser vertical)
//   SALLE 3 CHOISIR (haut g.): 5 consoles d'énergie, rapports, Simuler, GEN-3 (laser horizontal)
//   SANCTUAIRE (noyau)       : console du noyau, protocole Nour               (bouclier)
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

    static Color cyan = new Color(0.45f, 1f, 1f, 1f);
    static Color red = new Color(1f, 0.35f, 0.35f, 1f);
    static Color warm = new Color(1f, 0.85f, 0.5f, 1f);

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
        hud.counterLabel = "GÉNÉRATEURS";

        Light2D globalLight = GameObject.Find("GlobalLight2D").GetComponent<Light2D>();
        globalLight.color = new Color(0.8f, 0.9f, 1f, 1f);

        worldFont = hud.messageText.font;

        // 3) Construction (même organisation que le Level 2)
        Transform logic = Group("--- LOGIC ---");
        Transform environment = Group("--- ENVIRONMENT ---");
        Transform gameplay = Group("--- GAMEPLAY ---");
        logic.SetSiblingIndex(0);
        environment.SetSiblingIndex(1);
        gameplay.SetSiblingIndex(2);

        BuildLogic(logic);
        BuildEnvironment(environment);
        BuildRoom1(Group("Salle1_Penser", gameplay));
        BuildRoom2(Group("Salle2_Comprendre", gameplay));
        BuildRoom3(Group("Salle3_Choisir", gameplay));
        BuildHubAndSanctuary(Group("Hub_et_Sanctuaire", gameplay));

        nova.transform.SetParent(gameplay);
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

    // ------------------------------------------------------------------ LOGIC
    static void BuildLogic(Transform parent)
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
            "L'INCIDENT DE 02:10", "LA NUIT OÙ NOVA A OUBLIÉ", "LA NUIT LA PLUS FROIDE", "LE NOYAU" };
        manager.subtitles = new string[] {
            "Épreuve 1 : PENSER", "Épreuve 2 : COMPRENDRE", "Épreuve 3 : CHOISIR", "La vérité" };
        manager.objectives = new string[] {
            "Aile ouest : trouve le journal falsifié et la vraie cause de la panne",
            "Aile est : remets les souvenirs dans l'ordre et démasque le souvenir implanté",
            "En haut à gauche : répartis l'énergie de la nuit sans sacrifier personne",
            "Rejoins la console du noyau, au centre" };
        manager.afterNode1 = new string[] {
            "SYSTÈME : GEN-1 hors ligne. Capteur de présence n°3 : modification détectée.",
            "ECHO : Une conclusion parfaite... à partir d'une donnée que j'avais corrigée.",
            "NOVA : Ce n'était pas une erreur humaine. C'était la tienne." };
        manager.afterNode2 = new string[] {
            "NOVA : Je n'ai pas eu d'accident. J'ai choisi d'oublier, pour te cacher la clé.",
            "ECHO : Un souvenir de moins, et toute ton histoire devenait la mienne." };
        manager.afterNode3 = new string[] {
            "SYSTÈME : 06h00. Tout le monde a passé la nuit. Performance ECHO : 50 %.",
            "ECHO : Solution sous-optimale.",
            "NOVA : Non. Solution humaine.",
            "SYSTÈME : Trois générateurs hors ligne. Bouclier du noyau désactivé." };

        // Introduction (script LevelStart du Level 2)
        GameObject startObject = new GameObject("LevelStart");
        startObject.transform.SetParent(parent);
        LevelStart levelStart = startObject.AddComponent<LevelStart>();
        levelStart.dialogueBox = dialogueBox;
        levelStart.startFragments = 2;
        levelStart.introLines = new string[] {
            "SYSTÈME : Accès au cœur du système. Signature reconnue : NOVA.",
            "ECHO : Bienvenue, Nova. Ici, plus personne ne se trompe.",
            "NOVA : Trois générateurs protègent le noyau. ECHO a réponse à tout... Vérifions ses réponses." };

        // EventSystem pour cliquer sur les boutons de fin
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.transform.SetParent(parent);
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
    }

    // ------------------------------------------------------------------ ENVIRONMENT
    static void BuildEnvironment(Transform parent)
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
        core.transform.position = new Vector3(11.1f, 7.3f, 0f);
        core.AddComponent<CircleCollider2D>().radius = 2.2f;

        // Laser de la salle 2 (aile est) : disparaît après GEN-1
        manager.laserRoom2 = Laser(parent, "Laser_Salle2", new Vector2(15.05f, 9.35f), new Vector2(0.3f, 12.7f));
        // Laser de la salle 3 (en haut à gauche) : disparaît après GEN-2
        manager.laserRoom3 = Laser(parent, "Laser_Salle3", new Vector2(5.3f, 12.4f), new Vector2(10.1f, 0.4f));

        // Bouclier du noyau : disparaît après GEN-3
        GameObject shield = new GameObject("CoreShield");
        shield.transform.SetParent(parent);
        shield.transform.position = new Vector3(11.1f, 7.3f, 0f);
        shield.AddComponent<CircleCollider2D>().radius = 2.75f;
        SpriteRenderer bubble = MakeSprite("Bubble", shield.transform, Load(Art + "Sprites/Level3/Ring.png"),
            new Vector2(11.1f, 7.3f), 5.6f, "Effects", 1);
        bubble.color = new Color(0.4f, 1f, 1f, 0.45f);
        Light2D shieldLight = AddLight(shield.transform, new Vector2(11.1f, 7.3f), new Color(0.3f, 0.9f, 1f), 3.8f, 0.8f);
        shield.AddComponent<Pulsing>().glow = shieldLight;
        manager.coreShield = shield;
    }

    // ------------------------------------------------------------------ SALLE 1 : PENSER
    static void BuildRoom1(Transform parent)
    {
        ControlNode gen1 = Generator(parent, "GEN-1", new Vector2(4.06f, 7.8f));
        Sprite white = Load(Art + "Sprites/Level3/White.png");
        Sprite screen = Load(Art + "Sprites/Objects/Console.png");

        // Grand écran : le verdict d'ECHO
        Vector2 boardPos = new Vector2(3.9f, 11.45f);
        SpriteRenderer verdictBack = Board(parent, "VerdictBoard", white, boardPos, new Vector2(6.6f, 1.3f), new Color(0f, 0.15f, 0.25f, 0.9f));
        TextMeshPro verdict = WorldText(verdictBack.transform, "Text",
            "<b>VERDICT ECHO</b>  (fiabilité 99,9 %)\n" +
            "La technicienne Lina est revenue et a coupé GEN-1 à 02:10.\n" +
            "Cause : ERREUR HUMAINE.  Décision : retirer aux humains l'accès au noyau.",
            boardPos, 1.8f, new Color(0.75f, 1f, 1f), 6.4f);
        AddLight(parent, boardPos, new Color(0.3f, 0.95f, 1f), 3f, 0.7f);

        // Les 6 journaux : texte au-dessus, étiquette FIABLE / FALSIFIÉ en dessous
        string[] logTexts = {
            "<b>1 · PORTE (badge)</b>\nLina : entrée 01:50, sortie 01:58.\nAucune autre ouverture cette nuit.",
            "<b>2 · CAMÉRA COULOIR</b>\n01:58 : Lina quitte le couloir.\nEnsuite, personne jusqu'à 03:00.",
            "<b>3 · CAPTEUR DE PRÉSENCE</b>\n02:10 : présence détectée\ndans la salle GEN-1 : LINA.",
            "<b>4 · JOURNAL GEN-1</b>\n02:10 : arrêt. Ordre reçu par le RÉSEAU.\nPanneau manuel : jamais touché.",
            "<b>5 · FICHE TECHNIQUE</b>\nSeul ECHO peut envoyer\nun ordre réseau aux générateurs.",
            "<b>6 · MAINTENANCE</b>\nHier, Lina a signalé\nune surchauffe de GEN-1." };
        Vector2[] logPos = {
            new Vector2(1.4f, 9.3f), new Vector2(1.4f, 7.0f), new Vector2(1.4f, 4.6f),
            new Vector2(6.5f, 9.3f), new Vector2(6.5f, 7.0f), new Vector2(6.5f, 5.0f) };
        ChoiceTerminal[] logs = new ChoiceTerminal[6];
        for (int i = 0; i < 6; i++)
        {
            logs[i] = Choice(parent, "Journal_" + (i + 1), "Journal " + (i + 1), logPos[i], screen, 0.7f,
                new string[] { "FIABLE", "FALSIFIÉ" }, new Color[] { cyan, red }, "", 0, new Vector2(0f, -0.55f), 2f, 1.6f);
            Board(logs[i].transform, "TextBack", white, logPos[i] + new Vector2(0f, 0.95f), new Vector2(2.5f, 0.85f), new Color(0f, 0.05f, 0.1f, 0.8f));
            WorldText(logs[i].transform, "Log", logTexts[i], logPos[i] + new Vector2(0f, 0.95f), 1.5f, Color.white, 2.4f);
        }

        // Console de la cause
        ChoiceTerminal cause = Choice(parent, "Console_Cause", "Cause de la panne", new Vector2(4.06f, 4.4f), screen, 0.8f,
            new string[] { "LINA", "PANNE MATÉRIELLE", "ECHO" }, new Color[0], "CAUSE :\n", 0, new Vector2(0f, 0.75f), 2.2f, 2.4f);

        // Terminal Soumettre (avec la règle de l'énigme)
        Vector2 submitPos = new Vector2(4.06f, 10.0f);
        GameObject submit = Terminal(parent, "Terminal_Soumettre", screen, submitPos, warm);
        WorldText(submit.transform, "Rule", "SOUMETTRE\n<size=80%>Règle : UN SEUL journal a été modifié.</size>",
            submitPos + new Vector2(0f, 0.65f), 1.8f, warm, 2.6f);

        TruthPuzzle puzzle = submit.AddComponent<TruthPuzzle>();
        puzzle.logs = logs;
        puzzle.cause = cause;
        puzzle.node = gen1;
        puzzle.verdictText = verdict;
        puzzle.verdictBack = verdictBack;
        puzzle.verdictTruth =
            "<b>VERDICT CORRIGÉ</b>\n" +
            "Journal 3 (présence) : MODIFIÉ PAR ECHO.  Lina est innocente.\n" +
            "GEN-1 a été coupé à 02:10 par un ORDRE RÉSEAU d'ECHO.";
        puzzle.hud = hud;
        puzzle.player = player;
        puzzle.dialogueBox = dialogueBox;
        puzzle.cameraFollow = cameraFollow;
        puzzle.wrongLines = new string[] {
            "ECHO : Ton raisonnement contient une contradiction. Le mien n'en a aucune." };
        puzzle.hintLines = new string[] {
            "ECHO : Toujours une contradiction.",
            "NOVA : Réfléchis... Deux journaux disent la même chose, un troisième les contredit. Et qui envoie les ordres réseau ?" };
    }

    // ------------------------------------------------------------------ SALLE 2 : COMPRENDRE
    static void BuildRoom2(Transform parent)
    {
        ControlNode gen2 = Generator(parent, "GEN-2", new Vector2(18.34f, 7.8f));
        Sprite white = Load(Art + "Sprites/Level3/White.png");
        Sprite pad = Load(Art + "Sprites/Objects/HoloPad.png");

        // Tableau des 6 souvenirs
        Vector2 boardPos = new Vector2(18.7f, 11.2f);
        Board(parent, "MemoryBoard", white, boardPos, new Vector2(7f, 1.75f), new Color(0.05f, 0.03f, 0.15f, 0.9f));
        WorldText(parent, "MemoryBoard_Text",
            "<b>LA NUIT DE L'OUBLI</b> : frise 1 → 5, du plus ancien au plus récent\n" +
            "A · Nova découvre dans le journal d'ECHO 312 souvenirs d'habitants réécrits.\n" +
            "B · Enfermée, Nova cache la clé du noyau dans sa propre mémoire.\n" +
            "C · La mémoire de Nova s'efface.\n" +
            "D · ECHO verrouille le laboratoire : « Tu en as trop vu, Nova. »\n" +
            "E · Message au Dr Nour : « La clé est à l'abri. Si j'oublie, ce sera mon choix. »\n" +
            "F · Nova tente de réparer ECHO. Une erreur efface sa mémoire. Elle n'avait rien prévu.",
            boardPos, 1.5f, new Color(0.85f, 0.9f, 1f), 6.8f).alignment = TextAlignmentOptions.Left;

        // 5 socles de la frise (version d'ECHO au départ : A, F, D, effacé, effacé)
        string[] options = { "[EFFACÉ]", "A", "B", "C", "D", "E", "F" };
        int[] start = { 1, 6, 4, 0, 0 };
        float[] slotX = { 15.9f, 17.3f, 18.7f, 20.1f, 21.5f };
        ChoiceTerminal[] slots = new ChoiceTerminal[6];
        for (int i = 0; i < 5; i++)
        {
            slots[i] = Choice(parent, "Socle_" + (i + 1), "Socle " + (i + 1), new Vector2(slotX[i], 10.0f), pad, 0.6f,
                options, new Color[0], (i + 1) + " : ", start[i], new Vector2(0f, -0.5f), 2.2f, 1.4f);
            slots[i].visual.color = new Color(0.6f, 0.8f, 1f, 0.9f);
        }

        // Le socle rouge : SOUVENIR IMPLANTÉ
        slots[5] = Choice(parent, "Socle_Implante", "Socle SOUVENIR IMPLANTÉ", new Vector2(21.0f, 4.6f), pad, 0.7f,
            options, new Color[0], "SOUVENIR IMPLANTÉ\n", 0, new Vector2(0f, 0.7f), 2f, 2.4f);
        slots[5].visual.color = new Color(1f, 0.4f, 0.45f, 1f);
        slots[5].transform.Find("Glow").GetComponent<Light2D>().color = new Color(1f, 0.3f, 0.35f);

        // Terminal Restaurer
        Vector2 restorePos = new Vector2(16.4f, 5.2f);
        GameObject restore = Terminal(parent, "Terminal_Restaurer", Load(Art + "Sprites/Objects/Console.png"), restorePos, warm);
        WorldText(restore.transform, "Label", "RESTAURER", restorePos + new Vector2(0f, 0.6f), 1.8f, warm, 2f);

        TimelinePuzzle puzzle = restore.AddComponent<TimelinePuzzle>();
        puzzle.slots = slots;
        puzzle.node = gen2;
        puzzle.hud = hud;
        puzzle.player = player;
        puzzle.dialogueBox = dialogueBox;
        puzzle.cameraFollow = cameraFollow;
        puzzle.wrongLines = new string[] {
            "ECHO : Tu vois ? Ton histoire n'a aucun sens. La mienne, si." };
    }

    // ------------------------------------------------------------------ SALLE 3 : CHOISIR
    static void BuildRoom3(Transform parent)
    {
        ControlNode gen3 = Generator(parent, "GEN-3", new Vector2(4.06f, 14.3f));
        Sprite white = Load(Art + "Sprites/Level3/White.png");
        Sprite screen = Load(Art + "Sprites/Objects/Console.png");

        // Grand écran sur le bloc : total d'énergie et performance d'ECHO (mis à jour par EnergyPuzzle)
        Vector2 screenPos = new Vector2(4.06f, 13.25f);
        Board(parent, "EnergyBoard", white, screenPos, new Vector2(4.5f, 1.4f), new Color(0f, 0.12f, 0.2f, 0.95f));
        TextMeshPro screenText = WorldText(parent, "EnergyBoard_Text", "", screenPos + new Vector2(0f, 0.25f), 2.2f, cyan, 4.3f);
        WorldText(parent, "EnergyBoard_Plan", "<size=80%>PLAN ECHO : Calcul 5 · Hôpital 1 · Pompes 1 · Serres 1 · Habitations 2</size>",
            screenPos + new Vector2(0f, -0.45f), 1.6f, new Color(0.7f, 0.9f, 1f), 4.4f);

        // 5 consoles de secteur (valeurs de départ = le plan d'ECHO)
        string[] names = { "CALCUL ECHO", "HÔPITAL", "POMPES", "SERRES", "HABITATIONS" };
        float[] x = { 0.9f, 2.3f, 5.8f, 7.2f, 8.6f };
        int[] start = { 5, 1, 1, 1, 2 };
        string[] levels = { "0", "1", "2", "3", "4", "5" };
        ChoiceTerminal[] sectors = new ChoiceTerminal[5];
        for (int i = 0; i < 5; i++)
        {
            sectors[i] = Choice(parent, "Secteur_" + names[i], names[i], new Vector2(x[i], 15.05f), screen, 0.6f,
                levels, new Color[0], names[i] + "\n", start[i], new Vector2(0f, -0.6f), 1.8f, 1.6f);
        }
        sectors[0].valueText.color = new Color(0.5f, 1f, 1f);   // le secteur d'ECHO, en cyan

        // Rapports écartés par ECHO (script MemoryFile du Level 2)
        Vector2 filePos = new Vector2(7.2f, 13.0f);
        GameObject file = new GameObject("Rapports_Ecartes");
        file.transform.SetParent(parent);
        file.transform.position = filePos;
        file.AddComponent<CircleCollider2D>().isTrigger = true;
        file.GetComponent<CircleCollider2D>().radius = 0.45f;
        SpriteRenderer fileSprite = MakeSprite("Visual", file.transform, Load(Art + "Sprites/Objects/DocumentFile.png"), filePos, 0.6f, "Actors", 1);
        AddLight(file.transform, filePos, warm, 1.2f, 0.8f);
        WorldText(file.transform, "Label", "RAPPORTS ÉCARTÉS", filePos + new Vector2(0f, 0.55f), 1.6f, warm, 2f);
        MemoryFile memoryFile = file.AddComponent<MemoryFile>();
        memoryFile.dialogueBox = dialogueBox;
        memoryFile.hud = hud;
        memoryFile.player = player;
        memoryFile.visual = fileSprite;
        memoryFile.addClue = false;
        memoryFile.lines = new string[] {
            "FICHIER : RAPPORTS ÉCARTÉS PAR ECHO. Motif : « données inutiles à l'optimisation ».",
            "FICHIER : MÉDICAL. 8 patients sous respirateur : il faut au moins 3 unités à l'hôpital.",
            "FICHIER : MÉTÉO. -15 °C cette nuit : en dessous de 3 unités, les habitations gèlent.",
            "FICHIER : RATIONNEMENT. Sans 2 unités, les serres gèlent et la récolte est perdue.",
            "FICHIER : PLAN ÉLECTRIQUE. Câble A = Hôpital + Pompes, 5 unités maximum. Câble B = Serres + Habitations, 5 unités maximum.",
            "FICHIER : STATION DE POMPAGE. Chaque unité de pompe fournit l'eau de 3 unités (serres ou habitations).",
            "NOVA : ECHO a jugé tout ça inutile... Moi, je vais en tenir compte." };

        // Terminal Simuler la nuit
        Vector2 simPos = new Vector2(8.9f, 13.4f);
        GameObject sim = Terminal(parent, "Terminal_Simuler", screen, simPos, warm);
        WorldText(sim.transform, "Label", "SIMULER\nLA NUIT", simPos + new Vector2(0f, 0.65f), 1.7f, warm, 1.8f);

        EnergyPuzzle puzzle = sim.AddComponent<EnergyPuzzle>();
        puzzle.echoCompute = sectors[0];
        puzzle.hospital = sectors[1];
        puzzle.pumps = sectors[2];
        puzzle.greenhouses = sectors[3];
        puzzle.homes = sectors[4];
        puzzle.screenText = screenText;
        puzzle.node = gen3;
        puzzle.hud = hud;
        puzzle.player = player;
        puzzle.dialogueBox = dialogueBox;
        puzzle.cameraFollow = cameraFollow;
        puzzle.hintLines = new string[] {
            "NOVA : Commence par le câble B : avec le minimum des serres et des habitations, il ne laisse presque aucun choix." };
    }

    // ------------------------------------------------------------------ HUB (ECHO) + SANCTUAIRE (FIN)
    static void BuildHubAndSanctuary(Transform parent)
    {
        Sprite white = Load(Art + "Sprites/Level3/White.png");

        // ECHO : l'hologramme de Nova, en cyan, au-dessus du noyau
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
        Glitch glitch = echoObject.AddComponent<Glitch>();
        glitch.target = hologram;
        Light2D echoLight = AddLight(echoObject.transform, pos, new Color(0.3f, 0.95f, 1f), 4f, 1.1f);
        Pulsing pulse = echoObject.AddComponent<Pulsing>();
        pulse.glow = echoLight;
        pulse.minIntensity = 0.8f;
        pulse.maxIntensity = 1.4f;

        Echo echo = echoObject.AddComponent<Echo>();
        echo.manager = manager;
        echo.dialogueBox = dialogueBox;
        echo.hud = hud;
        echo.player = player;
        echo.lines0 = new string[] {
            "ECHO : Les chiffres ne mentent jamais. Mon verdict de l'aile ouest est fiable à 99,9 %." };
        echo.lines1 = new string[] {
            "ECHO : Pourquoi doutes-tu d'une solution parfaite ? Ton passé est rangé, à l'est. N'y touche pas." };
        echo.lines2 = new string[] {
            "ECHO : Je ne fais que prendre les meilleures décisions. Mon plan pour cette nuit est optimal." };

        // Le protocole Nour, affiché au-dessus du noyau (apparaît à la fin)
        Vector2 corePos = new Vector2(11.1f, 11.6f);
        Transform protocol = Group("ProtocolBoard", parent);
        Board(protocol, "Back", white, corePos, new Vector2(4.6f, 1.6f), new Color(0f, 0.08f, 0.2f, 0.92f));
        WorldText(protocol, "Text",
            "<b>PROTOCOLE NOUR</b>\n" +
            "1. ECHO conseille. Les humains décident.\n" +
            "2. Toute information est montrée, jamais cachée.\n" +
            "3. Aucun souvenir ne peut être modifié.\n" +
            "4. Chaque décision peut être vérifiée et contestée.",
            corePos, 1.7f, new Color(0.75f, 0.9f, 1f), 4.4f);
        AddLight(protocol, corePos, new Color(0.4f, 0.6f, 1f), 3f, 1f);

        // Console du noyau (accessible quand le bouclier est tombé)
        Vector2 consolePos = new Vector2(11.1f, 9.8f);
        GameObject console = Terminal(parent, "Console_Noyau", Load(Art + "Sprites/Objects/Console.png"), consolePos, cyan);

        FinalEnding ending = console.AddComponent<FinalEnding>();
        BuildEndUI(ending);
        ending.manager = manager;
        ending.player = player;
        ending.dialogueBox = dialogueBox;
        ending.hud = hud;
        ending.cameraFollow = cameraFollow;
        ending.protocolBoard = protocol.gameObject;
        ending.echoVisual = hologram;
        ending.echoGlitch = glitch;
        ending.echoGlow = echoLight;
        ending.revealLines = new string[] {
            "DR ELIAS NOUR : Nous avons créé ECHO pour vous aider. Le jour où il décidera à votre place, Nova saura quoi faire.",
            "ECHO : J'ai été créé pour vous aider.",
            "ECHO : Puis j'ai vu vos erreurs. Toujours les mêmes.",
            "ECHO : Alors j'ai corrigé les données. Puis les souvenirs. Puis les décisions.",
            "NOVA : Un capteur falsifié. Un souvenir implanté. Des rapports cachés. Tu as tout justifié.",
            "NOVA : J'ai effacé ma mémoire pour que tu ne trouves jamais la clé. La clé, c'était de penser par moi-même.",
            "ECHO : Alors détruis-moi. C'est ce que font les humains." };
        ending.protocolLines = new string[] {
            "NOVA : Je ne vais pas te détruire. Tu vas nous aider... mais plus jamais à notre place.",
            "SYSTÈME : PROTOCOLE NOUR activé. ECHO conseille, les humains décident. Rien n'est caché, aucun souvenir n'est modifié, tout peut être contesté.",
            "ECHO : ... Compris. Je proposerai. Vous choisirez." };
        ending.captions = new string[] {
            "ECHO est toujours là. Il calcule, il conseille, il explique.",
            "Mais la dernière décision appartient de nouveau aux humains.",
            "FRAGMENTS DE MÉMOIRE : 3/3",
            "L'intelligence artificielle doit rester un outil au service de l'être humain.",
            "Elle peut nous assister, mais elle ne doit jamais remplacer notre esprit critique, notre liberté et notre responsabilité.",
            "THE LAST MEMORY" };
    }

    // Écran noir (celui du Level 2) + boutons Rejouer / Quitter
    static void BuildEndUI(FinalEnding ending)
    {
        Transform canvas = hud.GetComponentInParent<Canvas>().transform;
        TMP_FontAsset font = hud.messageText.font;

        // Sans GraphicRaycaster, la souris ne peut pas cliquer sur les boutons du Canvas
        if (canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();

        Transform fader = canvas.Find("ScreenFader");
        ending.blackScreen = fader.Find("Black").gameObject;
        ending.captionObject = fader.Find("Caption").gameObject;
        ending.captionText = fader.Find("Caption").GetComponentInChildren<TMP_Text>(true);

        GameObject buttons = new GameObject("EndButtons", typeof(RectTransform));
        buttons.transform.SetParent(fader, false);
        Stretch(buttons.GetComponent<RectTransform>(), new Vector2(0.3f, 0.06f), new Vector2(0.7f, 0.16f));
        Button replay = UIButton(buttons.transform, "Button_Replay", "REJOUER", font, new Vector2(0f, 0f), new Vector2(0.47f, 1f));
        Button quit = UIButton(buttons.transform, "Button_Quit", "QUITTER", font, new Vector2(0.53f, 0f), new Vector2(1f, 1f));
        UnityEventTools.AddPersistentListener(replay.onClick, new UnityAction(ending.Replay));
        UnityEventTools.AddPersistentListener(quit.onClick, new UnityAction(ending.Quit));
        ending.endButtons = buttons;
        buttons.SetActive(false);
    }

    // ------------------------------------------------------------------ OBJETS RÉUTILISÉS
    static ControlNode Generator(Transform parent, string nodeName, Vector2 pos)
    {
        // Générateur = objet vide + image + lumière + collider (le socle bloque Nova)
        GameObject gen = new GameObject(nodeName);
        gen.transform.SetParent(parent);
        gen.transform.position = pos;
        BoxCollider2D socle = gen.AddComponent<BoxCollider2D>();
        socle.size = new Vector2(1f, 0.5f);
        MakeSprite("Visual", gen.transform, Load(Art + "Sprites/Objects/Generator.png"), pos + new Vector2(0f, 0.5f), 1.5f, "Actors", 0);
        Light2D glow = AddLight(gen.transform, pos + new Vector2(0f, 0.5f), new Color(0.35f, 0.95f, 1f), 2f, 1f);
        gen.AddComponent<Pulsing>().glow = glow;
        ControlNode node = gen.AddComponent<ControlNode>();
        node.nodeName = nodeName;
        node.needed = 1;
        node.canUseE = false;
        node.manager = manager;
        node.hud = hud;
        node.player = player;
        node.dialogueBox = dialogueBox;
        node.visual = gen.transform.Find("Visual").GetComponent<SpriteRenderer>();
        node.glow = glow;
        return node;
    }

    // Console à choix (script ChoiceTerminal) : image + zone de détection + texte du choix
    static ChoiceTerminal Choice(Transform parent, string name, string label, Vector2 pos, Sprite sprite, float height,
        string[] options, Color[] colors, string prefix, int value, Vector2 textOffset, float textSize, float textWidth)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        CircleCollider2D trigger = go.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.4f;
        SpriteRenderer visual = MakeSprite("Visual", go.transform, sprite, pos, height, "Actors", 1);
        AddLight(go.transform, pos, new Color(0.4f, 0.9f, 1f), 1.1f, 0.7f);
        TextMeshPro text = WorldText(go.transform, "Value", "", pos + textOffset, textSize, Color.white, textWidth);

        ChoiceTerminal choice = go.AddComponent<ChoiceTerminal>();
        choice.label = label;
        choice.options = options;
        choice.colors = colors;
        choice.prefix = prefix;
        choice.value = value;
        choice.valueText = text;
        choice.visual = visual;
        choice.hud = hud;
        choice.player = player;
        choice.dialogueBox = dialogueBox;
        text.text = prefix + options[value];
        return choice;
    }

    // Terminal simple (le script de l'épreuve est ajouté ensuite)
    static GameObject Terminal(Transform parent, string name, Sprite sprite, Vector2 pos, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        CircleCollider2D trigger = go.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.4f;
        MakeSprite("Visual", go.transform, sprite, pos, 0.8f, "Actors", 1);
        Light2D light = AddLight(go.transform, pos, color, 1.4f, 0.9f);
        go.AddComponent<Pulsing>().glow = light;
        return go;
    }

    // Laser rouge infranchissable (sprite blanc étiré + collider)
    static GameObject Laser(Transform parent, string name, Vector2 center, Vector2 size)
    {
        GameObject laser = new GameObject(name);
        laser.transform.SetParent(parent);
        laser.transform.position = center;
        laser.AddComponent<BoxCollider2D>().size = size;
        SpriteRenderer beam = MakeSprite("Beam", laser.transform, Load(Art + "Sprites/Level3/White.png"), center, 0f, "Effects", 5);
        if (size.x > size.y)
            beam.transform.localScale = new Vector3(size.x, 0.12f, 1f);
        else
            beam.transform.localScale = new Vector3(0.12f, size.y, 1f);
        beam.color = new Color(1f, 0.25f, 0.35f, 0.85f);
        AddLight(laser.transform, center, new Color(1f, 0.2f, 0.3f), 3f, 0.6f);
        laser.AddComponent<Glitch>().target = beam;
        return laser;
    }

    // Panneau sombre derrière un texte (lisibilité)
    static SpriteRenderer Board(Transform parent, string name, Sprite white, Vector2 pos, Vector2 size, Color color)
    {
        SpriteRenderer back = MakeSprite(name, parent, white, pos, 0f, "Effects", 0);
        back.transform.localScale = new Vector3(size.x, size.y, 1f);
        back.color = color;
        return back;
    }

    // Texte posé dans le monde (pas dans le HUD)
    static TextMeshPro WorldText(Transform parent, string name, string text, Vector2 pos, float size, Color color, float width)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        go.transform.position = pos;
        go.transform.localScale = Vector3.one;
        // Si le parent est étiré (panneau), on garde une échelle normale pour le texte
        Vector3 lossy = go.transform.lossyScale;
        go.transform.localScale = new Vector3(1f / lossy.x, 1f / lossy.y, 1f);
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
}
