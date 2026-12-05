using System.Linq;
using TheLastMemory.Characters;
using TheLastMemory.Effects;
using TheLastMemory.Enemies;
using TheLastMemory.Interaction;
using TheLastMemory.Level;
using TheLastMemory.Player;
using TheLastMemory.Puzzles;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Crée (ou régénère) tous les prefabs du Level 2 à partir des sprites fournis.
    /// Convention : la logique et les colliders sont sur la racine (unités monde, 1 case = 1 unité),
    /// les sprites sont dans des enfants mis à l'échelle.
    /// </summary>
    internal sealed class Level2PrefabFactory
    {
        private const string PrefabRoot = "Assets/_Project/Prefabs/";
        private const string ControlsPath = "Assets/_Project/Input/GameControls.inputactions";
        private const string NovaSpriteSetPath = "Assets/_Project/Data/Characters/Nova_SpriteSet.asset";
        private const string ParticleMaterialPath = "Assets/_Project/Art/Materials/M_SpriteParticle.mat";

        private static readonly Color Cyan = new Color(0.35f, 0.95f, 1f);
        private static readonly Color Red = new Color(1f, 0.2f, 0.25f);
        private static readonly Color Magenta = new Color(1f, 0.25f, 0.6f);

        private readonly Level2Content content;
        private Material particleMaterial;

        public GameObject Nova, UnstableTile, PushBlock, HoloPad, RecycleBin, ResetButton, SequenceSwitch, Document,
            Scanner, Virus, VirusCorrupted, Checkpoint, MemoryFragment, SlidingDoor, LaserGate, AmbientParticles,
            Plant, Console, ServerBox, Generator, SecurityCamera, Drone, RedPillar, GlassTube;

        public Level2PrefabFactory(Level2Content content)
        {
            this.content = content;
        }

        public CharacterSpriteSet NovaSprites { get; private set; }

        public void CreateAll()
        {
            AssetFolders.Ensure(PrefabRoot + "Characters", PrefabRoot + "Puzzles", PrefabRoot + "Interactables",
                PrefabRoot + "Enemies", PrefabRoot + "Level", PrefabRoot + "Gates", PrefabRoot + "Props",
                PrefabRoot + "Effects", "Assets/_Project/Data/Characters", "Assets/_Project/Art/Materials");

            particleMaterial = CreateParticleMaterial();
            NovaSprites = CreateNovaSpriteSet();
            Nova = CreateNova();
            UnstableTile = CreateUnstableTile();
            PushBlock = CreatePushBlock();
            HoloPad = CreateHoloPad();
            RecycleBin = CreateRecycleBin();
            ResetButton = CreateResetButton();
            SequenceSwitch = CreateSequenceSwitch();
            Document = CreateDocument();
            Scanner = CreateScanner();
            Virus = CreateVirus("Virus", Art.Object("Virus"), 0.8f, PatrolStyle.Smooth, Red);
            VirusCorrupted = CreateVirus("VirusCorrupted", Art.Object("VirusCorrupted"), 0.9f, PatrolStyle.Glitch, Magenta);
            Checkpoint = CreateCheckpoint();
            MemoryFragment = CreateMemoryFragment();
            SlidingDoor = CreateGate("SlidingDoor", Art.Object("Door"), 2.6f, GateStyle.SlidingDoor, Cyan, 0.6f);
            LaserGate = CreateGate("LaserGate", Art.Object("LaserGate"), 3f, GateStyle.LaserBarrier, Red, 1.2f);
            AmbientParticles = CreateAmbientParticles();

            Plant = CreateProp("Plant", 0.85f, new Vector2(0.5f, 0.3f));
            Console = CreateProp("Console", 1.3f, new Vector2(1.1f, 0.5f), Cyan);
            ServerBox = CreateProp("ServerBox", 1f, new Vector2(0.9f, 0.5f), Cyan);
            Generator = CreateProp("Generator", 1.1f, new Vector2(1f, 0.5f), Cyan);
            RedPillar = CreateProp("RedPillar", 0.55f, new Vector2(0.45f, 0.3f), Red);
            GlassTube = CreateProp("GlassTube", 0.9f, new Vector2(0.8f, 0.4f));
            SecurityCamera = CreateProp("Camera", 0.8f, Vector2.zero, Red, "SecurityCamera");
            Drone = CreateDrone();
        }

        // ---------- Nova ----------

        private static CharacterSpriteSet CreateNovaSpriteSet()
        {
            var set = AssetFolders.LoadOrCreate<CharacterSpriteSet>(NovaSpriteSetPath);
            // WalkBack3 de la planche montre Nova de profil : la marche de dos n'utilise que 2 images.
            set.EditorAssign(Art.Nova("IdleFront"), Art.Nova("IdleBack"), Art.Nova("IdleSide"), Art.Nova("IdleThreeQuarter"),
                new[] { Art.Nova("WalkFront1"), Art.Nova("WalkFront2"), Art.Nova("WalkFront3"), Art.Nova("WalkFront2") },
                new[] { Art.Nova("WalkBack1"), Art.Nova("WalkBack2") },
                new[] { Art.Nova("WalkSide1"), Art.Nova("WalkSide2"), Art.Nova("WalkSide3"), Art.Nova("WalkSide4"), Art.Nova("WalkSide5"), Art.Nova("WalkSide6") },
                Art.Nova("Interact"), Art.Nova("InteractionPanel"));
            EditorUtility.SetDirty(set);
            return set;
        }

        private GameObject CreateNova()
        {
            var root = new GameObject("Nova") { layer = PhysicsLayers.Player };
            var body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            // Collision aux pieds seulement : en vue 3/4, la tête peut passer devant les murs du haut.
            var feet = root.AddComponent<CapsuleCollider2D>();
            feet.direction = CapsuleDirection2D.Horizontal;
            feet.size = new Vector2(0.55f, 0.28f);
            feet.offset = new Vector2(0f, 0.14f);

            var renderer = root.AddComponent<SpriteRenderer>();
            renderer.sprite = NovaSprites.GetIdle(Facing.Down);
            renderer.sortingLayerName = SortingLayers.Actors;
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;

            var controller = root.AddComponent<PlayerController>();
            Ser.Ref(controller, "moveAction", FindAction("Move"));

            var animator = root.AddComponent<CharacterSpriteAnimator>();
            Ser.Ref(animator, "spriteSet", NovaSprites);
            Ser.Ref(animator, "controller", controller);

            SpriteRenderer panel = Art.Visual(root.transform, "InteractionPanel", NovaSprites.InteractionPanel, 0.5f,
                SortingLayers.Effects, 0, new Vector3(0.5f, 1.05f, 0f));
            var interactor = root.AddComponent<PlayerInteractor>();
            Ser.Ref(interactor, "interactAction", FindAction("Interact"));
            Ser.Ref(interactor, "spriteAnimator", animator);
            Ser.Ref(interactor, "interactionPanel", panel);

            root.AddComponent<PlayerPusher>();
            root.AddComponent<PlayerFallDetector>();
            var fx = root.AddComponent<PlayerVisualFx>();
            Ser.Ref(fx, "spriteRenderer", renderer);

            // Halo discret qui garde Nova lisible dans l'ambiance sombre.
            LightingUtility.PointLight(root.transform, "NovaGlow", new Color(0.55f, 0.85f, 1f), 0.7f, 2.6f, new Vector3(0f, 0.6f, 0f));
            return Save(root, "Characters/Nova");
        }

        private static InputActionReference FindAction(string actionName)
        {
            InputActionReference reference = AssetDatabase.LoadAllAssetsAtPath(ControlsPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && r.action.name == actionName);
            if (reference == null)
            {
                Debug.LogError($"[Level2PrefabFactory] Action « {actionName} » introuvable dans {ControlsPath}.");
            }

            return reference;
        }

        // ---------- Puzzles ----------

        private GameObject CreateUnstableTile()
        {
            var root = new GameObject("UnstableTile");
            var trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(0.8f, 0.8f);
            SpriteRenderer visual = Art.Visual(root.transform, "Visual", Art.Object("FloorTileBlue"), 0.98f, SortingLayers.Ground, 2);
            var tile = root.AddComponent<UnstableTile>();
            Ser.Ref(tile, "settings", content.TileSettings);
            Ser.Ref(tile, "visual", visual);
            Ser.Ref(tile, "stableSprite", Art.Object("FloorTileBlue"));
            Ser.Ref(tile, "crackedSprite", Art.Object("FloorTileCracked"));
            return Save(root, "Puzzles/UnstableTile");
        }

        private GameObject CreatePushBlock()
        {
            var root = new GameObject("PushBlock") { layer = PhysicsLayers.Pushable };
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            root.AddComponent<BoxCollider2D>().size = new Vector2(0.9f, 0.9f);

            Transform pivot = Pivot(root.transform, "Visual", new Vector3(0f, -0.48f, 0f));
            Art.Visual(pivot, "Sprite", Art.Object("PushBlock"), 0.96f, SortingLayers.Actors);
            var block = root.AddComponent<PushBlock>();
            Ser.Ref(block, "visual", pivot);
            return Save(root, "Puzzles/PushBlock");
        }

        private GameObject CreateHoloPad()
        {
            var root = new GameObject("HoloPad");
            SpriteRenderer visual = Art.Visual(root.transform, "Visual", Art.Object("HoloPad"), 1f, SortingLayers.Ground, 1);
            Light2D glow = LightingUtility.PointLight(root.transform, "Glow", Cyan, 0f, 1.8f);
            var pad = root.AddComponent<PressurePad>();
            Ser.Ref(pad, "visual", visual);
            Ser.Ref(pad, "glow", glow);
            return Save(root, "Puzzles/HoloPad");
        }

        private GameObject CreateRecycleBin()
        {
            var root = new GameObject("RecycleBin");
            root.AddComponent<BoxCollider2D>().size = new Vector2(0.8f, 0.8f);
            Transform pivot = Pivot(root.transform, "Visual", new Vector3(0f, -0.45f, 0f));
            Art.Visual(pivot, "Sprite", Art.Object("RecycleBin"), 0.8f, SortingLayers.Actors);
            Light2D glow = LightingUtility.PointLight(root.transform, "Glow", Cyan, 0f, 2f);
            var bin = root.AddComponent<RecycleBin>();
            Ser.Ref(bin, "visual", pivot);
            Ser.Ref(bin, "glow", glow);
            return Save(root, "Puzzles/RecycleBin");
        }

        // ---------- Interactifs ----------

        private GameObject CreateResetButton()
        {
            GameObject root = InteractableRoot("ResetButton", new Vector2(0.75f, 0.45f));
            Art.Visual(root.transform, "Visual", Art.Object("RedButton"), 0.75f, SortingLayers.Actors, 0, new Vector3(0f, -0.45f, 0f));
            LightingUtility.PointLight(root.transform, "Glow", Red, 0.6f, 1.2f);
            var terminal = root.AddComponent<ResetTerminal>();
            Ser.Str(terminal, "prompt", "Réinitialiser les blocs");
            return Save(root, "Interactables/ResetButton");
        }

        private GameObject CreateSequenceSwitch()
        {
            GameObject root = InteractableRoot("SequenceSwitch", new Vector2(0.9f, 0.45f));
            SpriteRenderer visual = Art.Visual(root.transform, "Visual", Art.Object("Switch"), 0.95f, SortingLayers.Actors, 0, new Vector3(0f, -0.45f, 0f));
            Light2D glow = LightingUtility.PointLight(root.transform, "Glow", Cyan, 0.8f, 1.7f, new Vector3(0f, 0.2f, 0f));
            var pulse = root.AddComponent<PulseEffect>();
            Ser.Ref(pulse, "lightTarget", glow);
            Ser.Float(pulse, "scaleAmount", 0f);

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(root.transform, false);
            labelObject.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            var label = labelObject.AddComponent<TextMeshPro>();
            label.text = "A";
            label.fontSize = 4f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta = new Vector2(1f, 0.6f);
            label.GetComponent<MeshRenderer>().sortingLayerName = SortingLayers.Effects;

            var sequenceSwitch = root.AddComponent<SequenceSwitch>();
            Ser.Ref(sequenceSwitch, "visual", visual);
            Ser.Ref(sequenceSwitch, "glow", glow);
            Ser.Ref(sequenceSwitch, "idlePulse", pulse);
            Ser.Ref(sequenceSwitch, "labelText", label);
            return Save(root, "Interactables/SequenceSwitch");
        }

        private GameObject CreateDocument()
        {
            var root = new GameObject("MemoryDocument") { layer = PhysicsLayers.Interactable };
            var trigger = root.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = 0.4f;

            Transform floating = Pivot(root.transform, "Float", new Vector3(0f, 0.25f, 0f));
            floating.gameObject.AddComponent<FloatEffect>();
            SpriteRenderer visual = Art.Visual(floating, "Sprite", Art.Object("DocumentFile"), 0.42f, SortingLayers.Actors);
            var glitch = visual.gameObject.AddComponent<GlitchEffect>();
            Ser.Ref(glitch, "target", visual);
            Light2D glow = LightingUtility.PointLight(root.transform, "Glow", new Color(0.8f, 0.85f, 1f), 0.9f, 1.5f, new Vector3(0f, 0.25f, 0f));

            var document = root.AddComponent<MemoryDocument>();
            Ser.Ref(document, "visual", visual);
            Ser.Ref(document, "glitch", glitch);
            Ser.Ref(document, "glow", glow);
            return Save(root, "Interactables/MemoryDocument");
        }

        private GameObject CreateScanner()
        {
            GameObject root = InteractableRoot("Scanner", new Vector2(1f, 0.45f));
            Art.Visual(root.transform, "Visual", Art.Object("ScreenCircuit"), 1.1f, SortingLayers.Actors, 0, new Vector3(0f, -0.48f, 0f));
            Light2D glow = LightingUtility.PointLight(root.transform, "Glow", Cyan, 0.8f, 2f, new Vector3(0f, 0.1f, 0f));
            var pulse = root.AddComponent<PulseEffect>();
            Ser.Ref(pulse, "lightTarget", glow);
            Ser.Float(pulse, "scaleAmount", 0f);
            var scanner = root.AddComponent<Scanner>();
            Ser.Str(scanner, "prompt", "Scanner le secteur");
            return Save(root, "Interactables/Scanner");
        }

        // ---------- Ennemis ----------

        private GameObject CreateVirus(string name, Sprite sprite, float width, PatrolStyle style, Color lightColor)
        {
            var root = new GameObject(name) { layer = PhysicsLayers.Hazard };
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            var hitbox = root.AddComponent<CircleCollider2D>();
            hitbox.isTrigger = true;
            hitbox.radius = 0.32f;
            hitbox.offset = new Vector2(0f, 0.1f);

            Transform pivot = Pivot(root.transform, "Visual", new Vector3(0f, 0.35f, 0f));
            SpriteRenderer spriteRenderer = Art.Visual(pivot, "Sprite", sprite, width, SortingLayers.Actors);
            if (style == PatrolStyle.Glitch)
            {
                var glitch = spriteRenderer.gameObject.AddComponent<GlitchEffect>();
                Ser.Ref(glitch, "target", spriteRenderer);
                Ser.Float(glitch, "jitter", 0.1f);
                Ser.Float(glitch, "burstDuration", 0.25f);
            }

            LightingUtility.PointLight(root.transform, "Glow", lightColor, 0.9f, 1.8f, new Vector3(0f, 0.35f, 0f));
            var patrol = root.AddComponent<VirusPatrol>();
            Ser.Ref(patrol, "visual", pivot);
            Ser.Enum(patrol, "style", (int)style);
            Ser.Float(patrol, "speed", style == PatrolStyle.Glitch ? 1.8f : 1.3f);
            return Save(root, "Enemies/" + name);
        }

        // ---------- Niveau ----------

        private GameObject CreateCheckpoint()
        {
            var root = new GameObject("Checkpoint");
            var trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.2f, 1.2f);
            SpriteRenderer hologram = Art.Visual(root.transform, "Hologram", Art.Object("HologramNova"), 1f, SortingLayers.Actors, 0, new Vector3(0f, -0.5f, 0f));
            Light2D glow = LightingUtility.PointLight(root.transform, "Glow", Cyan, 0.8f, 2.2f, new Vector3(0f, 0.2f, 0f));
            var pulse = root.AddComponent<PulseEffect>();
            Ser.Ref(pulse, "lightTarget", glow);
            Ser.Float(pulse, "scaleAmount", 0f);
            Transform spawn = Pivot(root.transform, "SpawnPoint", new Vector3(1f, -0.4f, 0f));

            var checkpoint = root.AddComponent<Checkpoint>();
            Ser.Ref(checkpoint, "spawnPoint", spawn);
            Ser.Ref(checkpoint, "hologram", hologram);
            Ser.Ref(checkpoint, "glow", glow);
            Ser.Ref(checkpoint, "pulse", pulse);
            return Save(root, "Level/Checkpoint");
        }

        private GameObject CreateMemoryFragment()
        {
            var root = new GameObject("MemoryFragment") { layer = PhysicsLayers.Interactable };
            var zone = root.AddComponent<CircleCollider2D>();
            zone.isTrigger = true;
            zone.radius = 1f;

            var pedestal = new GameObject("Pedestal");
            pedestal.transform.SetParent(root.transform, false);
            var pedestalCollider = pedestal.AddComponent<BoxCollider2D>();
            pedestalCollider.size = new Vector2(0.8f, 0.4f);
            pedestalCollider.offset = new Vector2(0f, -0.3f);
            Art.Visual(pedestal.transform, "Visual", Art.Object("GlassTube"), 0.9f, SortingLayers.Actors, 0, new Vector3(0f, -0.5f, 0f));

            Transform fragment = Pivot(root.transform, "Fragment", new Vector3(0f, 1.15f, 0f));
            fragment.gameObject.AddComponent<FloatEffect>();
            SpriteRenderer crystal = Art.Visual(fragment, "Crystal", Art.Object("MemoryFragment"), 0.5f, SortingLayers.Effects);
            Light2D glow = LightingUtility.PointLight(fragment, "Glow", new Color(0.6f, 0.95f, 1f), 1.4f, 3.5f);
            var pulse = fragment.gameObject.AddComponent<PulseEffect>();
            Ser.Ref(pulse, "scaleTarget", crystal.transform);
            Ser.Float(pulse, "scaleAmount", 0.08f);
            Ser.Ref(pulse, "lightTarget", glow);
            Ser.Vec2(pulse, "lightIntensityRange", new Vector2(1f, 1.8f));
            CreateSparkles(fragment);

            var pickup = root.AddComponent<MemoryFragmentPickup>();
            Ser.Str(pickup, "prompt", "Récupérer le fragment de mémoire");
            Ser.Ref(pickup, "fragmentVisual", fragment.gameObject);
            return Save(root, "Level/MemoryFragment");
        }

        private GameObject CreateGate(string name, Sprite sprite, float width, GateStyle style, Color lightColor, float lightIntensity)
        {
            var root = new GameObject(name) { layer = PhysicsLayers.Walls };
            var blocker = root.AddComponent<BoxCollider2D>();
            blocker.size = new Vector2(3f, 2f);
            blocker.offset = new Vector2(0f, 1f);
            SpriteRenderer visual = Art.Visual(root.transform, "Visual", sprite, width, SortingLayers.Actors);
            Light2D glow = LightingUtility.PointLight(root.transform, "Glow", lightColor, lightIntensity, 2.5f, new Vector3(0f, 1f, 0f));
            var gate = root.AddComponent<GateDoor>();
            Ser.Enum(gate, "style", (int)style);
            Ser.Ref(gate, "visual", visual);
            Ser.Ref(gate, "blocker", blocker);
            Ser.Ref(gate, "glow", glow);
            return Save(root, "Gates/" + name);
        }

        // ---------- Décor et effets ----------

        private GameObject CreateProp(string spriteName, float width, Vector2 colliderSize, Color? lightColor = null, string prefabName = null)
        {
            var root = new GameObject(prefabName ?? spriteName);
            if (colliderSize != Vector2.zero)
            {
                var box = root.AddComponent<BoxCollider2D>();
                box.size = colliderSize;
                box.offset = new Vector2(0f, -0.5f + colliderSize.y * 0.5f);
            }

            Sprite sprite = Art.Object(spriteName);
            Art.Visual(root.transform, "Visual", sprite, width, SortingLayers.Actors, 0, new Vector3(0f, -0.5f, 0f));
            if (lightColor.HasValue)
            {
                float height = Art.HeightFor(sprite, width);
                LightingUtility.PointLight(root.transform, "Glow", lightColor.Value, 0.55f, 1.4f, new Vector3(0f, -0.5f + height * 0.6f, 0f));
            }

            return Save(root, "Props/" + root.name);
        }

        private GameObject CreateDrone()
        {
            var root = new GameObject("Drone");
            Transform floating = Pivot(root.transform, "Float", new Vector3(0f, 0.6f, 0f));
            var bob = floating.gameObject.AddComponent<FloatEffect>();
            Ser.Float(bob, "amplitude", 0.15f);
            Ser.Float(bob, "speed", 1.4f);
            SpriteRenderer sprite = Art.Visual(floating, "Sprite", Art.Object("Drone"), 0.9f, SortingLayers.Effects);
            var glitch = sprite.gameObject.AddComponent<GlitchEffect>();
            Ser.Ref(glitch, "target", sprite);
            LightingUtility.PointLight(floating, "Eye", Red, 0.5f, 1.2f);
            return Save(root, "Props/Drone");
        }

        private GameObject CreateAmbientParticles()
        {
            var root = new GameObject("AmbientDataParticles");
            var particles = root.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(7f, 11f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.18f, 0.32f);
            main.startRotation = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
            main.startColor = new Color(0.7f, 0.8f, 1f, 0.28f);
            main.maxParticles = 40;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.prewarm = true;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 3f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(17f, 11f, 0.1f);

            ParticleSystem.VelocityOverLifetimeModule velocity = particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.04f, 0.04f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.05f, 0.16f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            ConfigureFade(particles);
            ConfigureSprite(particles, Art.Object("DocumentFile"), SortingLayers.Ground, 50);
            return Save(root, "Effects/AmbientDataParticles");
        }

        private void CreateSparkles(Transform parent)
        {
            var go = new GameObject("Sparkles");
            go.transform.SetParent(parent, false);
            var particles = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.14f);
            main.startColor = new Color(0.7f, 1f, 1f, 0.9f);
            main.maxParticles = 30;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 7f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.4f;

            ConfigureFade(particles);
            ConfigureSprite(particles, Art.Object("MemoryFragment"), SortingLayers.Effects, 5);
        }

        private static void ConfigureFade(ParticleSystem particles)
        {
            ParticleSystem.ColorOverLifetimeModule color = particles.colorOverLifetime;
            color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            color.color = gradient;
        }

        // Les particules réutilisent un sprite existant (aucune nouvelle image).
        private void ConfigureSprite(ParticleSystem particles, Sprite sprite, string sortingLayer, int order)
        {
            ParticleSystem.TextureSheetAnimationModule sheet = particles.textureSheetAnimation;
            sheet.enabled = true;
            sheet.mode = ParticleSystemAnimationMode.Sprites;
            sheet.SetSprite(0, sprite);

            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = particleMaterial;
            renderer.sortingLayerName = sortingLayer;
            renderer.sortingOrder = order;
        }

        private static Material CreateParticleMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(ParticleMaterialPath);
            if (material != null)
            {
                return material;
            }

            material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            AssetDatabase.CreateAsset(material, ParticleMaterialPath);
            return material;
        }

        // ---------- Utilitaires ----------

        private static GameObject InteractableRoot(string name, Vector2 colliderSize)
        {
            var root = new GameObject(name) { layer = PhysicsLayers.Interactable };
            var box = root.AddComponent<BoxCollider2D>();
            box.size = colliderSize;
            box.offset = new Vector2(0f, -0.5f + colliderSize.y * 0.5f);
            return root;
        }

        private static Transform Pivot(Transform parent, string name, Vector3 localPosition)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            return go.transform;
        }

        private static GameObject Save(GameObject root, string relativePath)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabRoot + relativePath + ".prefab");
            Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
