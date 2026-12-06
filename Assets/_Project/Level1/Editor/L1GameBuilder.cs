using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu: Tools > Level 1 > BUILD THE WHOLE GAME
// Builds the complete Level 1 in the open scene. You can run it as many times as you want:
// it deletes the previous Level 1 objects and builds them again.
public static class L1GameBuilder
{
    class Ui
    {
        public L1Hud hud;
        public L1DialogueBox dialogue;
        public L1QuizUI quiz;
        public GameObject letterPanel;
        public TMP_Text letterWord;
        public TMP_Text letterInfo;
    }

    static Dictionary<string, GameObject> props = new Dictionary<string, GameObject>();
    static Material lit;
    static Material unlit;

    static readonly Color Cyan = new Color(0.35f, 0.9f, 1f, 1f);

    // ------------------------------------------------------------------ main
    [MenuItem("Tools/Level 1/BUILD THE WHOLE GAME")]
    public static void BuildAll()
    {
        props.Clear();
        string[] oldNames = { "L1_World", "L1_Game", "Nova", "L1_Canvas", "L1_PostFX", "L1_Audio", "L1_Dust" };
        for (int i = 0; i < oldNames.Length; i++)
        {
            GameObject old = GameObject.Find(oldNames[i]);
            while (old != null)
            {
                Object.DestroyImmediate(old);
                old = GameObject.Find(oldNames[i]);
            }
        }

        Sprite worldSprite = FindSprite("L1_World");
        TextAsset wallsCsv = FindText("L1_walls");
        TextAsset propsCsv = FindText("L1_props");
        if (worldSprite == null || wallsCsv == null || propsCsv == null)
        {
            Debug.LogError("Level 1 builder: files not found. Check that the folders Art, Data and Audio are inside Assets/_Project/Level1.");
            return;
        }

        lit = FindMaterial("Sprite-Lit-Default");
        unlit = FindMaterial("Sprite-Unlit-Default");

        GameObject root = new GameObject("L1_World");
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(root.transform, false);
        SpriteRenderer bgr = bg.AddComponent<SpriteRenderer>();
        bgr.sprite = worldSprite;
        bgr.sortingOrder = -1000;
        if (lit != null)
            bgr.sharedMaterial = lit;

        BuildWalls(root.transform, wallsCsv);
        Vector3 spawn = BuildProps(root.transform, propsCsv);

        GameObject nova = BuildNova(spawn);
        Camera cam = SetupCamera(nova);
        SetupGlobalLight();
        SetupPostFx(wallsCsv);
        SetupEventSystem();

        Ui ui = BuildUi();

        GameObject gameObj = new GameObject("L1_Game");
        L1Game game = gameObj.AddComponent<L1Game>();
        game.player = nova.GetComponent<L1PlayerMovement>();
        game.playerLight = nova.GetComponentInChildren<L1PlayerLight>();
        game.cam = cam.GetComponent<L1CameraFollow>();
        game.hud = ui.hud;
        game.dialogue = ui.dialogue;
        game.quiz = ui.quiz;
        game.pixelSprite = FindSprite("L1_WhitePixel");
        game.unlitMaterial = unlit;

        BuildAudio();
        WirePuzzles(game, ui);
        BuildTriggers();

        GameObject dust = new GameObject("L1_Dust");
        L1Dust d = dust.AddComponent<L1Dust>();
        d.follow = nova.transform;
        d.sprite = FindSprite("L1_WhitePixel");
        d.material = unlit;

        ui.dialogue.panel.SetActive(false);
        ui.quiz.panel.SetActive(false);
        ui.letterPanel.SetActive(false);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("LEVEL 1 BUILT. Press Ctrl+S to save the scene, then press Play!");
    }

    // ------------------------------------------------------------------ world
    static void BuildWalls(Transform parent, TextAsset csv)
    {
        GameObject walls = new GameObject("Walls");
        walls.transform.SetParent(parent, false);
        string[] lines = csv.text.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0)
                continue;
            string[] c = line.Split(',');
            GameObject w = new GameObject("Wall_" + i);
            w.transform.SetParent(walls.transform, false);
            w.transform.position = new Vector3(F(c[0]), F(c[1]), 0f);
            BoxCollider2D box = w.AddComponent<BoxCollider2D>();
            box.size = new Vector2(F(c[2]), F(c[3]));
        }
    }

    static Vector3 BuildProps(Transform parent, TextAsset csv)
    {
        GameObject holder = new GameObject("Props");
        holder.transform.SetParent(parent, false);
        Vector3 spawn = Vector3.zero;

        string[] lines = csv.text.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0)
                continue;
            string[] c = line.Split(',');
            string objName = c[0];
            string spriteName = c[1];
            float x = F(c[2]);
            float y = F(c[3]);
            int order = int.Parse(c[4], CultureInfo.InvariantCulture);
            bool isUnlit = c[5] == "1";
            string lightHex = c[6];
            float lightRadius = F(c[7]);
            float lightIntensity = F(c[8]);

            GameObject go = new GameObject(objName);
            go.transform.SetParent(holder.transform, false);
            go.transform.position = new Vector3(x, y, 0f);
            props[objName] = go;

            if (objName == "NovaSpawn")
                spawn = go.transform.position;

            if (spriteName != "-")
            {
                Sprite s = FindSprite(spriteName);
                if (s == null)
                {
                    Debug.LogWarning("Level 1 builder: sprite not found: " + spriteName);
                }
                else
                {
                    SpriteRenderer r = go.AddComponent<SpriteRenderer>();
                    r.sprite = s;
                    r.sortingOrder = order;
                    Material m = isUnlit ? unlit : lit;
                    if (m != null)
                        r.sharedMaterial = m;
                }
            }

            if (lightRadius > 0f)
                AddGlow(go, lightHex, lightRadius, lightIntensity);

            AddFurnitureCollider(go);
        }
        return spawn;
    }

    static void AddGlow(GameObject parent, string hex, float radius, float intensity)
    {
        GameObject l = new GameObject("Glow");
        l.transform.SetParent(parent.transform, false);
        Light2D light = l.AddComponent<Light2D>();
        Color col = Color.white;
        ColorUtility.TryParseHtmlString(hex, out col);
        light.color = col;
        light.intensity = intensity;
        light.pointLightOuterRadius = radius;
        light.pointLightInnerRadius = 0f;

        string n = parent.name;
        if (n.StartsWith("Lamp") || n.StartsWith("Crystal") || n.StartsWith("CoreCrystal") || n.StartsWith("CryoTube") || n.StartsWith("Plant") || n.StartsWith("CorePedestal"))
        {
            L1Flicker f = l.AddComponent<L1Flicker>();
            f.target = light;
            f.amount = n.StartsWith("Lamp") ? 0.22f : 0.1f;
            f.speed = Random.Range(2f, 5f);
        }
    }

    static void AddFurnitureCollider(GameObject go)
    {
        string n = go.name;
        float height = 0f;
        float width = 0.8f;
        if (n.StartsWith("Rack")) height = 0.55f;
        else if (n.StartsWith("Shelf")) height = 0.5f;
        else if (n.StartsWith("Crate")) { height = 0.8f; width = 0.9f; }
        else if (n.StartsWith("CryoTube")) { height = 0.7f; width = 0.7f; }
        else if (n.StartsWith("Terminal")) { height = 0.45f; width = 0.7f; }
        else if (n.StartsWith("Pedestal")) { height = 0.55f; width = 0.8f; }
        else if (n.StartsWith("CorePedestal")) { height = 0.9f; width = 0.85f; }
        else if (n.StartsWith("Plant")) { height = 0.4f; width = 0.6f; }
        else if (n.StartsWith("Emitter")) { height = 0.35f; width = 0.7f; }
        if (height <= 0f)
            return;

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null)
            return;
        Vector2 size = sr.sprite.bounds.size;
        BoxCollider2D b = go.AddComponent<BoxCollider2D>();
        b.size = new Vector2(size.x * width, height);
        b.offset = new Vector2(0f, -size.y / 2f + height / 2f);
    }

    // ------------------------------------------------------------------ Nova
    static GameObject BuildNova(Vector3 spawn)
    {
        GameObject nova = new GameObject("Nova");
        nova.tag = "Player";
        nova.transform.position = spawn + new Vector3(0f, 0.6f, 0f);

        SpriteRenderer sr = nova.AddComponent<SpriteRenderer>();
        sr.sprite = FindSprite("Nova_Idle_Front");
        if (lit != null)
            sr.sharedMaterial = lit;

        Rigidbody2D rb = nova.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        CapsuleCollider2D cap = nova.AddComponent<CapsuleCollider2D>();
        cap.direction = CapsuleDirection2D.Horizontal;
        cap.size = new Vector2(0.55f, 0.3f);
        cap.offset = new Vector2(0f, -0.52f);

        L1PlayerMovement pm = nova.AddComponent<L1PlayerMovement>();
        pm.idleFront = FindSprite("Nova_Idle_Front");
        pm.idleBack = FindSprite("Nova_Idle_Back");
        pm.idleSide = FindSprite("Nova_Idle_Side");
        pm.interactSprite = FindSprite("Nova_Interact");
        pm.walkFront = FindSprites("Nova_Walk_Front_", 3);
        pm.walkBack = FindSprites("Nova_Walk_Back_", 3);
        pm.walkSide = FindSprites("Nova_Walk_Side_", 6);

        nova.AddComponent<L1Interactor>();
        nova.AddComponent<L1YSort>();

        GameObject lightObj = new GameObject("NovaLight");
        lightObj.transform.SetParent(nova.transform, false);
        Light2D l = lightObj.AddComponent<Light2D>();
        l.color = new Color(0.75f, 0.92f, 1f);
        l.intensity = 1.35f;
        l.pointLightOuterRadius = 3.2f;
        l.pointLightInnerRadius = 0.3f;
        L1PlayerLight pl = lightObj.AddComponent<L1PlayerLight>();
        pl.glow = l;

        GameObject ring = new GameObject("RecordRing");
        ring.transform.SetParent(nova.transform, false);
        ring.transform.localPosition = new Vector3(0f, -0.5f, 0f);
        ring.transform.localScale = new Vector3(0.9f, 0.55f, 1f);
        SpriteRenderer rr = ring.AddComponent<SpriteRenderer>();
        rr.sprite = FindSprite("L1_RecordRing");
        rr.sortingOrder = -400;
        if (unlit != null)
            rr.sharedMaterial = unlit;
        ring.SetActive(false);

        L1Recorder rec = nova.AddComponent<L1Recorder>();
        rec.novaRenderer = sr;
        rec.novaCollider = cap;
        rec.unlit = unlit;
        rec.recordRing = ring;

        return nova;
    }

    static Camera SetupCamera(GameObject nova)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cg = new GameObject("Main Camera");
            cg.tag = "MainCamera";
            cam = cg.AddComponent<Camera>();
            cg.AddComponent<AudioListener>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;

        L1CameraFollow old = cam.GetComponent<L1CameraFollow>();
        if (old != null)
            Object.DestroyImmediate(old);
        L1CameraFollow follow = cam.gameObject.AddComponent<L1CameraFollow>();
        follow.player = nova.transform;

        UniversalAdditionalCameraData data = cam.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        return cam;
    }

    static void SetupGlobalLight()
    {
        Light2D[] all = Object.FindObjectsOfType<Light2D>();
        bool found = false;
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].lightType == Light2D.LightType.Global)
            {
                all[i].intensity = 0.07f;
                all[i].color = new Color(0.45f, 0.55f, 1f);
                found = true;
            }
        }
        if (!found)
            Debug.LogWarning("Level 1 builder: no Global Light 2D in the scene. Add one with GameObject > Light > Global Light 2D, set Intensity 0.07, then run the builder again.");
    }

    static void SetupPostFx(TextAsset anyDataAsset)
    {
        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        Bloom bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(0.75f);
        bloom.intensity.Override(1.2f);
        bloom.scatter.Override(0.65f);

        string folder = System.IO.Path.GetDirectoryName(AssetDatabase.GetAssetPath(anyDataAsset)).Replace("\\", "/");
        string path = folder + "/L1_PostFX.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(profile, path);
        AssetDatabase.SaveAssets();

        GameObject v = new GameObject("L1_PostFX");
        Volume vol = v.AddComponent<Volume>();
        vol.isGlobal = true;
        vol.sharedProfile = profile;
    }

    static void SetupEventSystem()
    {
        EventSystem es = Object.FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            GameObject e = new GameObject("EventSystem");
            es = e.AddComponent<EventSystem>();
        }
        StandaloneInputModule old = es.GetComponent<StandaloneInputModule>();
        if (old != null)
            Object.DestroyImmediate(old);
        if (es.GetComponent<InputSystemUIInputModule>() == null)
            es.gameObject.AddComponent<InputSystemUIInputModule>();
    }

    // ------------------------------------------------------------------ audio
    static void BuildAudio()
    {
        GameObject ag = new GameObject("L1_Audio");
        L1Audio a = ag.AddComponent<L1Audio>();
        a.sfx = ag.AddComponent<AudioSource>();
        a.sfx.playOnAwake = false;
        GameObject am = new GameObject("Ambient");
        am.transform.SetParent(ag.transform, false);
        a.ambientSource = am.AddComponent<AudioSource>();
        a.ambientSource.playOnAwake = false;

        a.tick = FindAudio("L1_tick");
        a.boot = FindAudio("L1_boot");
        a.heartbeat = FindAudio("L1_heartbeat");
        a.step = FindAudio("L1_step");
        a.plateOn = FindAudio("L1_plate_on");
        a.plateOff = FindAudio("L1_plate_off");
        a.gateOpen = FindAudio("L1_gate_open");
        a.gateClose = FindAudio("L1_gate_close");
        a.correct = FindAudio("L1_correct");
        a.wrong = FindAudio("L1_wrong");
        a.recStart = FindAudio("L1_rec_start");
        a.recStop = FindAudio("L1_rec_stop");
        a.shard = FindAudio("L1_shard");
        a.door = FindAudio("L1_door");
        a.rumble = FindAudio("L1_rumble");
        a.whoosh = FindAudio("L1_whoosh");
        a.ambient = FindAudio("L1_ambient");
    }

    // ------------------------------------------------------------------ puzzles and objects
    static GameObject P(string name)
    {
        GameObject g;
        if (props.TryGetValue(name, out g))
            return g;
        Debug.LogWarning("Level 1 builder: prop not found: " + name);
        return null;
    }

    static Light2D GlowOf(GameObject g)
    {
        Transform t = g.transform.Find("Glow");
        return t != null ? t.GetComponent<Light2D>() : null;
    }

    static void WirePuzzles(L1Game game, Ui ui)
    {
        Sprite plateOn = FindSprite("L1_Plate_On");
        Sprite terminalOn = FindSprite("L1_Terminal_On");

        // plates
        string[] plateNames = { "Plate_Archives", "Plate_Greenhouse_A", "Plate_Greenhouse_B", "Plate_Vault" };
        for (int i = 0; i < plateNames.Length; i++)
        {
            GameObject g = P(plateNames[i]);
            SpriteRenderer sr = g.GetComponent<SpriteRenderer>();
            L1Plate pl = g.AddComponent<L1Plate>();
            pl.sr = sr;
            pl.offSprite = sr.sprite;
            pl.onSprite = plateOn;
        }

        // Archives: force field, open while the plate is pressed
        {
            GameObject ff = P("ForceField_Archives");
            BoxCollider2D col = ff.AddComponent<BoxCollider2D>();
            col.size = new Vector2(4.8f, 0.5f);
            GameObject gate = new GameObject("Gate_Archives");
            L1Gate gt = gate.AddComponent<L1Gate>();
            gt.mode = L1Gate.Mode.Hold;
            gt.plateA = P("Plate_Archives").GetComponent<L1Plate>();
            gt.blockers = new Collider2D[] { col };
            gt.visuals = new SpriteRenderer[] { ff.GetComponent<SpriteRenderer>() };
            gt.lights = new Light2D[] { GlowOf(ff) };
        }

        // Greenhouse: both plates, ECHO is wrong here
        {
            GameObject ff = P("ForceField_Greenhouse");
            BoxCollider2D col = ff.AddComponent<BoxCollider2D>();
            col.size = new Vector2(4.8f, 0.5f);
            GameObject gate = new GameObject("Gate_Greenhouse");
            L1Gate gt = gate.AddComponent<L1Gate>();
            gt.mode = L1Gate.Mode.BothLatch;
            gt.plateA = P("Plate_Greenhouse_A").GetComponent<L1Plate>();
            gt.plateB = P("Plate_Greenhouse_B").GetComponent<L1Plate>();
            gt.blockers = new Collider2D[] { col };
            gt.visuals = new SpriteRenderer[] { ff.GetComponent<SpriteRenderer>() };
            gt.lights = new Light2D[] { GlowOf(ff) };
            gt.stuckLines = new string[]
            {
                "NOVA|Rien ne se passe... ECHO a dit qu'une seule plaque suffisait.",
                "NOVA|Elle s'est trompée. Je ferais mieux de tout vérifier moi-même.",
                "ECHO|...Tu as raison, je te dois des excuses. Il faut appuyer sur les DEUX plaques en même temps."
            };
        }

        // Vault: lasers that switch off for a short time
        {
            List<Collider2D> cols = new List<Collider2D>();
            List<SpriteRenderer> vis = new List<SpriteRenderer>();
            List<Light2D> lts = new List<Light2D>();
            for (int i = 1; i <= 3; i++)
            {
                GameObject lz = P("Laser_Vault_" + i);
                BoxCollider2D col = lz.AddComponent<BoxCollider2D>();
                col.size = new Vector2(4.8f, 0.25f);
                cols.Add(col);
                vis.Add(lz.GetComponent<SpriteRenderer>());
                lts.Add(GlowOf(lz));
            }
            GameObject reset = new GameObject("VaultResetPoint");
            reset.transform.position = UPos(12f, 50.2f);
            GameObject gate = new GameObject("Gate_Vault");
            L1Gate gt = gate.AddComponent<L1Gate>();
            gt.mode = L1Gate.Mode.Pulse;
            gt.pulseTime = 1.5f;
            gt.plateA = P("Plate_Vault").GetComponent<L1Plate>();
            gt.blockers = cols.ToArray();
            gt.visuals = vis.ToArray();
            gt.lights = lts.ToArray();
            gt.resetPoint = reset.transform;
        }

        // crystals (memory shards)
        AddCrystal("Crystal_Archives", 0, "N", new string[]
        {
            "NOVA|Un souvenir... une voix qui chuchote : « N ».",
            "ECHO|Premier éclat. La lettre N. Garde-la en mémoire."
        });
        AddCrystal("Crystal_Greenhouse", 1, "O", new string[]
        {
            "NOVA|Encore un souvenir... « O ». Et une odeur de terre.",
            "ECHO|Deuxième éclat. La lettre O."
        });
        AddCrystal("Crystal_Vault", 2, "V", new string[]
        {
            "NOVA|« V ». Quelqu'un prononce ce son, très loin...",
            "ECHO|Troisième éclat. La lettre V."
        });

        // terminals
        Dictionary<string, string[]> lore = new Dictionary<string, string[]>();
        lore["Terminal_Bonus_Hub"] = new string[] { "SYSTÈME|JOURNAL 07 : le Noyau conserve tous les souvenirs. Sans exception.", "SYSTÈME|JOURNAL 08 : quelqu'un a lancé la procédure d'oubli. Depuis l'intérieur du laboratoire." };
        lore["Terminal_Archives"] = new string[] { "SYSTÈME|ARCHIVES : sujet N., cycle de veille 1 421.", "SYSTÈME|Anomalie : le bracelet ne répond qu'à sa porteuse." };
        lore["Terminal_Greenhouse"] = new string[] { "SYSTÈME|SERRE : les plantes brillent encore, sans aucune lumière.", "SYSTÈME|Note : elles se souviennent mieux que nous." };
        lore["Terminal_Vault"] = new string[] { "SYSTÈME|COFFRE : accès restreint.", "SYSTÈME|Seule la porteuse du bracelet peut enregistrer son propre passé." };
        lore["Terminal_Bonus_Maint_1"] = new string[] { "SYSTÈME|MAINTENANCE : ECHO a demandé à ne jamais être éteinte.", "SYSTÈME|Demande refusée. Elle insiste." };
        lore["Terminal_Bonus_Maint_2"] = new string[] { "SYSTÈME|RAPPEL DE SÉCURITÉ : toute réponse d'ECHO doit être vérifiée avant usage.", "SYSTÈME|ECHO peut se tromper. Comme tout le monde." };
        foreach (KeyValuePair<string, string[]> kv in lore)
        {
            GameObject g = P(kv.Key);
            L1Terminal t = g.AddComponent<L1Terminal>();
            t.lore = kv.Value;
            t.screen = g.GetComponent<SpriteRenderer>();
            t.onSprite = terminalOn;
            t.range = 2.2f;
        }

        // info points on the decor
        int rack = 0;
        string[] rackLines = {
            "SYSTÈME|Serveur en veille. Journal : « ECHO : 14 000 requêtes aujourd'hui. »",
            "SYSTÈME|Serveur chiffré. Dernier accès : il y a 1 421 cycles.",
            "SYSTÈME|Température nominale. Aucun utilisateur connecté.",
            "SYSTÈME|Sauvegarde partielle. 2 % des données sont lisibles."
        };
        foreach (KeyValuePair<string, GameObject> kv in props)
        {
            string n = kv.Key;
            GameObject g = kv.Value;
            if (n.StartsWith("Rack_"))
            {
                AddInfo(g, "Examiner le serveur", new string[] { rackLines[rack % rackLines.Length] });
                rack++;
            }
            else if (n.StartsWith("Plant_"))
                AddInfo(g, "Examiner la plante", new string[] { "NOVA|Une plante qui brille dans le noir. Elle a l'air... vivante." });
            else if (n.StartsWith("Crate_"))
                AddInfo(g, "Fouiller la caisse", new string[] { "NOVA|Du matériel de maintenance. Rien d'utile." });
            else if (n.StartsWith("Shelf_"))
                AddInfo(g, "Lire les archives", new string[] { "SYSTÈME|Projet MÉMOIRE : tous les fichiers sont corrompus.", "NOVA|Quelqu'un a voulu qu'on ne retrouve rien ici." });
            else if (n == "CryoTube_Start")
                AddInfo(g, "Examiner le caisson", new string[] { "NOVA|Le verre est brisé... de l'intérieur.", "NOVA|C'est de là que je viens ?" });
            else if (n.StartsWith("CryoTube_"))
                AddInfo(g, "Examiner le caisson", new string[] { "SYSTÈME|CAISSON " + n.Replace("CryoTube_", "CRYO-0") + " : occupant « EFFACÉ ». Archive vide." });
        }

        // the big door
        {
            GameObject left = P("Door_Left");
            GameObject right = P("Door_Right");
            GameObject blockerObj = new GameObject("CoreDoorBlocker");
            blockerObj.transform.position = UPos(40f, 20.6f);
            BoxCollider2D col = blockerObj.AddComponent<BoxCollider2D>();
            col.size = new Vector2(3.5f, 1.0f);

            GameObject doorObj = new GameObject("CoreDoor");
            doorObj.transform.position = UPos(40f, 21.9f);
            L1Door door = doorObj.AddComponent<L1Door>();
            door.left = left.transform;
            door.right = right.transform;
            door.blocker = col;
            door.range = 2.4f;
            door.lights = new Light2D[] { GlowOf(left), GlowOf(right) };
            game.coreDoor = door;
        }

        // the core
        {
            GameObject pedestal = P("CorePedestal");
            GameObject crystal = P("CoreCrystal");
            L1Float fl = crystal.AddComponent<L1Float>();
            fl.amplitude = 0.14f;
            fl.speed = 1.6f;
            L1CoreSocket socket = pedestal.AddComponent<L1CoreSocket>();
            socket.crystal = crystal.transform;
            socket.range = 3.4f;
            socket.letterPanel = ui.letterPanel;
            socket.letterWord = ui.letterWord;
            socket.letterInfo = ui.letterInfo;
        }
    }

    static void AddCrystal(string name, int slot, string letter, string[] after)
    {
        GameObject g = P(name);
        L1Crystal c = g.AddComponent<L1Crystal>();
        c.slot = slot;
        c.letter = letter;
        c.afterLines = after;
        c.hideOnCollect = new GameObject[0];
        c.range = 2.4f;
        L1Float fl = g.AddComponent<L1Float>();
        fl.amplitude = 0.07f;
        fl.speed = 2.2f;
    }

    static void AddInfo(GameObject g, string prompt, string[] lines)
    {
        L1InfoPoint ip = g.AddComponent<L1InfoPoint>();
        ip.prompt = prompt;
        ip.lines = lines;
        ip.range = 2.0f;
    }

    static void BuildTriggers()
    {
        MakeTrigger("Zone_Hub", 40f, 36.5f, 8f, 2f, new string[]
        {
            "ECHO|Le carrefour. À l'ouest, les Archives. À l'est, la Serre. Le Coffre est au sud-ouest, près de la salle de cryo.",
            "ECHO|La grande porte au nord mène au Noyau. Elle s'ouvrira quand tu auras les trois éclats."
        }, "Objectif : trouve les 3 éclats de mémoire.");

        MakeTrigger("Zone_Archives", 22.5f, 31f, 2f, 4f, new string[]
        {
            "ECHO|Les Archives. Le champ de force reste ouvert tant qu'une plaque est pressée.",
            "ECHO|Appuie sur R, marche jusqu'à la plaque, reste dessus, puis termine avec R. Ton écho la maintiendra pour toi.",
            "NOVA|Je coopère avec moi-même. Pourquoi pas."
        }, null);

        MakeTrigger("Zone_Greenhouse", 57.5f, 31f, 2f, 4f, new string[]
        {
            "ECHO|La Serre. J'ai analysé le champ de force : une seule plaque suffit.",
            "ECHO|Fais-moi confiance, Nova. Je ne me trompe jamais."
        }, null);

        MakeTrigger("Zone_Vault", 22.5f, 49f, 2f, 4f, new string[]
        {
            "ECHO|Le Coffre. Les lasers s'éteignent pendant une seconde et demie quand la plaque est pressée.",
            "ECHO|Ton écho appuiera sur la plaque en boucle. À toi de passer au bon moment."
        }, null);

        MakeTrigger("Zone_Core", 40f, 16.5f, 6f, 1.5f, new string[]
        {
            "ECHO|Le Noyau de mémoire. Approche-toi du piédestal, Nova."
        }, "Objectif : interroge le Noyau.");
    }

    static void MakeTrigger(string name, float tx, float ty, float wTiles, float hTiles, string[] lines, string objective)
    {
        GameObject g = new GameObject(name);
        g.transform.position = UPos(tx, ty);
        BoxCollider2D b = g.AddComponent<BoxCollider2D>();
        b.isTrigger = true;
        b.size = new Vector2(wTiles * 0.8f, hTiles * 0.8f);
        L1Trigger t = g.AddComponent<L1Trigger>();
        t.lines = lines;
        t.objective = objective;
    }

    static Vector3 UPos(float tx, float ty)
    {
        return new Vector3((tx - 40f) * 0.8f, (28f - ty) * 0.8f, 0f);
    }

    // ------------------------------------------------------------------ UI
    static RectTransform NewRect(string name, Transform parent)
    {
        GameObject g = new GameObject(name, typeof(RectTransform));
        g.transform.SetParent(parent, false);
        return g.GetComponent<RectTransform>();
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static Image NewImage(string name, Transform parent, Color color, Sprite sprite)
    {
        RectTransform rt = NewRect(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    static TextMeshProUGUI NewText(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align)
    {
        RectTransform rt = NewRect(name, parent);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = align;
        t.raycastTarget = false;
        return t;
    }

    static void Border(Image img, Color color)
    {
        Outline o = img.gameObject.AddComponent<Outline>();
        o.effectColor = color;
        o.effectDistance = new Vector2(3f, -3f);
    }

    static Ui BuildUi()
    {
        Ui ui = new Ui();
        Sprite white = FindSprite("L1_WhitePixel");
        Sprite vignetteSprite = FindSprite("L1_Vignette");

        GameObject cgo = new GameObject("L1_Canvas");
        Canvas canvas = cgo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        CanvasScaler scaler = cgo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        cgo.AddComponent<GraphicRaycaster>();
        Transform root = cgo.transform;

        L1Hud hud = cgo.AddComponent<L1Hud>();
        ui.hud = hud;

        // vignette
        Image vig = NewImage("Vignette", root, new Color(1f, 1f, 1f, 1f), vignetteSprite);
        Stretch(vig.rectTransform);

        // letter slots (top right)
        hud.shardLabel = NewText("ShardLabel", root, "ÉCLATS  0/3", 34f, Cyan, TextAlignmentOptions.Right);
        Place(hud.shardLabel.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -28f), new Vector2(500f, 50f));
        hud.slotImages = new Image[4];
        hud.slotTexts = new TMP_Text[4];
        hud.slotEmpty = FindSprite("L1_Slot_Empty");
        hud.slotFilled = FindSprite("L1_Slot_Filled");
        for (int i = 0; i < 4; i++)
        {
            Image s = NewImage("Slot" + i, root, Color.white, hud.slotEmpty);
            Place(s.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f - (3 - i) * 84f, -86f), new Vector2(72f, 88f));
            TextMeshProUGUI t = NewText("Letter", s.transform, "_", 52f, Color.white, TextAlignmentOptions.Center);
            t.fontStyle = FontStyles.Bold;
            Stretch(t.rectTransform);
            hud.slotImages[i] = s;
            hud.slotTexts[i] = t;
        }

        // objective
        hud.objectiveText = NewText("Objective", root, "", 28f, new Color(0.8f, 0.92f, 1f, 0.95f), TextAlignmentOptions.TopLeft);
        Place(hud.objectiveText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -34f), new Vector2(1000f, 50f));

        // prompt
        hud.promptText = NewText("Prompt", root, "", 34f, Color.white, TextAlignmentOptions.Center);
        Place(hud.promptText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 330f), new Vector2(1000f, 60f));

        // record panel
        Image rp = NewImage("RecordPanel", root, new Color(0.02f, 0.05f, 0.1f, 0.8f), white);
        Place(rp.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40f, 40f), new Vector2(640f, 78f));
        Border(rp, new Color(0.3f, 0.8f, 1f, 0.8f));
        hud.recordPanel = rp.gameObject;
        hud.recordLabel = NewText("Label", rp.transform, "[R]  ENREGISTRER UN ÉCHO", 26f, new Color(0.6f, 0.9f, 1f), TextAlignmentOptions.Left);
        Place(hud.recordLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -8f), new Vector2(600f, 40f));
        Image barBg = NewImage("BarBg", rp.transform, new Color(1f, 1f, 1f, 0.15f), white);
        Place(barBg.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 14f), new Vector2(600f, 10f));
        Image fill = NewImage("BarFill", barBg.transform, new Color(1f, 0.35f, 0.4f, 1f), white);
        Stretch(fill.rectTransform);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = 0;
        fill.fillAmount = 0f;
        hud.recordFill = fill;

        // stability (finale)
        hud.stabilityText = NewText("Stability", root, "", 42f, new Color(1f, 0.35f, 0.4f), TextAlignmentOptions.Center);
        hud.stabilityText.fontStyle = FontStyles.Bold;
        Place(hud.stabilityText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(1000f, 60f));

        // dialogue box
        L1DialogueBox dlg = cgo.AddComponent<L1DialogueBox>();
        Image dp = NewImage("DialoguePanel", root, new Color(0.02f, 0.05f, 0.1f, 0.93f), white);
        Place(dp.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(1500f, 250f));
        Border(dp, new Color(0.3f, 0.85f, 1f, 0.9f));
        dlg.panel = dp.gameObject;
        dlg.speakerText = NewText("Speaker", dp.transform, "", 36f, Cyan, TextAlignmentOptions.TopLeft);
        dlg.speakerText.fontStyle = FontStyles.Bold;
        Place(dlg.speakerText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -20f), new Vector2(600f, 44f));
        dlg.bodyText = NewText("Body", dp.transform, "", 34f, Color.white, TextAlignmentOptions.TopLeft);
        Place(dlg.bodyText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -72f), new Vector2(1420f, 150f));
        TextMeshProUGUI hint = NewText("Continue", dp.transform, "[E] continuer", 24f, new Color(0.6f, 0.8f, 1f, 0.8f), TextAlignmentOptions.BottomRight);
        Place(hint.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-30f, 16f), new Vector2(300f, 36f));
        dlg.continueHint = hint.gameObject;
        ui.dialogue = dlg;

        // quiz panel
        L1QuizUI quiz = cgo.AddComponent<L1QuizUI>();
        Image qp = NewImage("QuizPanel", root, new Color(0.02f, 0.04f, 0.09f, 0.96f), white);
        Place(qp.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(1300f, 820f));
        Border(qp, new Color(0.3f, 0.85f, 1f, 0.95f));
        quiz.panel = qp.gameObject;
        quiz.titleText = NewText("Title", qp.transform, "VERROU MENTAL", 30f, Cyan, TextAlignmentOptions.Top);
        quiz.titleText.fontStyle = FontStyles.Bold;
        Place(quiz.titleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(1200f, 44f));
        quiz.questionText = NewText("Question", qp.transform, "", 38f, Color.white, TextAlignmentOptions.Center);
        Place(quiz.questionText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -85f), new Vector2(1180f, 200f));
        quiz.optionButtons = new Button[4];
        quiz.optionTexts = new TMP_Text[4];
        for (int i = 0; i < 4; i++)
        {
            Image bi = NewImage("Option" + (i + 1), qp.transform, Color.white, null);
            bi.raycastTarget = true;
            Place(bi.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -300f - i * 82f), new Vector2(1100f, 68f));
            Button b = bi.gameObject.AddComponent<Button>();
            ColorBlock cb = b.colors;
            cb.normalColor = new Color(0.1f, 0.17f, 0.32f, 1f);
            cb.highlightedColor = new Color(0.2f, 0.45f, 0.65f, 1f);
            cb.pressedColor = new Color(0.3f, 0.7f, 0.9f, 1f);
            cb.selectedColor = new Color(0.1f, 0.17f, 0.32f, 1f);
            b.colors = cb;
            b.targetGraphic = bi;
            TextMeshProUGUI bt = NewText("Text", bi.transform, "", 32f, Color.white, TextAlignmentOptions.Left);
            Stretch(bt.rectTransform);
            bt.rectTransform.offsetMin = new Vector2(30f, 0f);
            quiz.optionButtons[i] = b;
            quiz.optionTexts[i] = bt;
        }
        quiz.hintText = NewText("Hint", qp.transform, "", 28f, new Color(0.6f, 0.85f, 1f), TextAlignmentOptions.Center);
        Place(quiz.hintText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -645f), new Vector2(1200f, 60f));
        quiz.feedbackText = NewText("Feedback", qp.transform, "", 30f, Color.white, TextAlignmentOptions.Center);
        Place(quiz.feedbackText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -705f), new Vector2(1200f, 50f));
        TextMeshProUGUI foot = NewText("Footer", qp.transform, "[1-4] ou clic : répondre      [H] : aide d'ECHO      [Échap] : quitter", 22f, new Color(0.55f, 0.65f, 0.8f), TextAlignmentOptions.Bottom);
        Place(foot.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(1200f, 34f));
        ui.quiz = quiz;

        // letter panel (core password)
        Image lp = NewImage("LetterPanel", root, new Color(0.03f, 0.02f, 0.09f, 0.96f), white);
        Place(lp.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(1100f, 400f));
        Border(lp, new Color(0.7f, 0.5f, 1f, 0.95f));
        TextMeshProUGUI lt = NewText("Title", lp.transform, "MOT DE PASSE DU NOYAU", 32f, new Color(0.8f, 0.65f, 1f), TextAlignmentOptions.Top);
        lt.fontStyle = FontStyles.Bold;
        Place(lt.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(1000f, 48f));
        ui.letterWord = NewText("Word", lp.transform, "N     O     V     _", 110f, Color.white, TextAlignmentOptions.Center);
        ui.letterWord.fontStyle = FontStyles.Bold;
        Place(ui.letterWord.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(1000f, 160f));
        ui.letterInfo = NewText("Info", lp.transform, "", 30f, new Color(0.8f, 0.85f, 1f), TextAlignmentOptions.Center);
        Place(ui.letterInfo.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1000f, 110f));
        ui.letterPanel = lp.gameObject;

        // glitch bits
        hud.glitchBits = new Image[14];
        for (int i = 0; i < 14; i++)
        {
            Image gb = NewImage("Glitch" + i, root, Color.white, white);
            gb.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            gb.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            hud.glitchBits[i] = gb;
        }

        // fade, boot text, flash (always on top)
        hud.fadeImage = NewImage("Fade", root, new Color(0f, 0f, 0f, 0f), white);
        Stretch(hud.fadeImage.rectTransform);
        hud.bootText = NewText("BootText", root, "", 38f, new Color(0.45f, 1f, 0.65f), TextAlignmentOptions.TopLeft);
        Place(hud.bootText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(1300f, 400f));
        hud.flashImage = NewImage("Flash", root, new Color(1f, 1f, 1f, 0f), white);
        Stretch(hud.flashImage.rectTransform);

        return ui;
    }

    // ------------------------------------------------------------------ finders
    static float F(string s)
    {
        return float.Parse(s.Trim(), CultureInfo.InvariantCulture);
    }

    static Sprite FindSprite(string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:Sprite");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (path.Contains("/Level1/") && System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        return null;
    }

    static Sprite[] FindSprites(string prefix, int count)
    {
        Sprite[] result = new Sprite[count];
        for (int i = 0; i < count; i++)
            result[i] = FindSprite(prefix + (i + 1));
        return result;
    }

    static TextAsset FindText(string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:TextAsset");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<TextAsset>(path);
        }
        return null;
    }

    static Material FindMaterial(string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:Material");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<Material>(path);
        }
        return null;
    }

    static AudioClip FindAudio(string name)
    {
        string[] guids = AssetDatabase.FindAssets(name + " t:AudioClip");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (path.Contains("/Level1/") && System.IO.Path.GetFileNameWithoutExtension(path) == name)
                return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        return null;
    }
}
