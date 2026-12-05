using TheLastMemory.Dialogue;
using TheLastMemory.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastMemory.EditorTools
{
    /// <summary>Construit le Canvas du niveau : HUD, invite d'interaction, boîte de dialogue, fondus.</summary>
    internal sealed class Level2UiBuilder
    {
        private const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        private const string DialogueBoxPath = Art.ObjectsFolder + "DialogueBox.png";

        private static readonly Color Cyan = new Color(0.4f, 0.95f, 1f);
        private static readonly Color Lavender = new Color(0.78f, 0.75f, 1f);
        private static readonly Color Pale = new Color(0.85f, 0.92f, 1f);

        private TMP_FontAsset font;
        private Sprite boxSprite;

        public HudController Hud { get; private set; }
        public DialogueController Dialogue { get; private set; }
        public ScreenFader Fader { get; private set; }

        public void Build(Transform parent)
        {
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            boxSprite = PrepareDialogueBox();

            var canvasObject = new GameObject("HUD Canvas", typeof(RectTransform));
            canvasObject.transform.SetParent(parent, false);
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            RectTransform root = (RectTransform)canvasObject.transform;

            BuildHud(root);
            BuildDialogue(root);
            BuildFader(root);
        }

        // La DialogueBox est étirée en 9-slice : les coins gardent leurs pixels nets.
        private static Sprite PrepareDialogueBox()
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(DialogueBoxPath);
            var border = new Vector4(24f, 24f, 24f, 24f);
            if (importer.spriteBorder != border)
            {
                importer.spriteBorder = border;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(DialogueBoxPath);
        }

        private void BuildHud(RectTransform root)
        {
            RectTransform hudRoot = Rect("HUD", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Hud = hudRoot.gameObject.AddComponent<HudController>();

            // Compteurs en haut à gauche, avec les icônes du jeu.
            Icon("FragmentIcon", hudRoot, Art.Object("MemoryFragment"), new Vector2(0f, 1f), new Vector2(40f, -42f), new Vector2(22f, 38f));
            TMP_Text fragments = Text("FragmentsLabel", hudRoot, "FRAGMENTS  1/3", 22, Cyan, TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(212f, -42f), new Vector2(280f, 34f));
            Icon("ClueIcon", hudRoot, Art.Object("DocumentFile"), new Vector2(0f, 1f), new Vector2(40f, -88f), new Vector2(24f, 30f));
            TMP_Text clues = Text("CluesLabel", hudRoot, "INDICES  0/3", 20, Lavender, TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(212f, -88f), new Vector2(280f, 30f));

            TMP_Text objective = Text("ObjectiveLabel", hudRoot, string.Empty, 19, Pale, TextAlignmentOptions.TopRight,
                new Vector2(1f, 1f), new Vector2(-320f, -48f), new Vector2(600f, 60f));

            // Titre de zone, centré en haut.
            RectTransform zone = Rect("ZoneTitle", hudRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(900f, 110f));
            CanvasGroup zoneGroup = Hidden(zone);
            TMP_Text zoneTitle = Text("Title", zone, "ZONE", 40, Cyan, TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0f, -28f), new Vector2(900f, 56f), FontStyles.Bold);
            TMP_Text zoneSubtitle = Text("Subtitle", zone, string.Empty, 20, Lavender, TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0f, -78f), new Vector2(900f, 32f), FontStyles.Italic);

            // Message court sous le titre.
            RectTransform toast = Box("Toast", hudRoot, new Vector2(0.5f, 1f), new Vector2(0f, -270f), new Vector2(560f, 54f), 0.92f);
            CanvasGroup toastGroup = Hidden(toast);
            TMP_Text toastLabel = Text("Label", toast, string.Empty, 19, Pale, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 44f));

            // Invite d'interaction au-dessus de la boîte de dialogue.
            RectTransform prompt = Box("InteractionPrompt", hudRoot, new Vector2(0.5f, 0f), new Vector2(0f, 230f), new Vector2(380f, 50f), 0.95f);
            CanvasGroup promptGroup = Hidden(prompt);
            TMP_Text promptLabel = Text("Label", prompt, "[E]  Interagir", 20, Cyan, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(350f, 40f));

            Ser.Ref(Hud, "fragmentsLabel", fragments);
            Ser.Ref(Hud, "cluesLabel", clues);
            Ser.Ref(Hud, "objectiveLabel", objective);
            Ser.Ref(Hud, "zoneGroup", zoneGroup);
            Ser.Ref(Hud, "zoneTitle", zoneTitle);
            Ser.Ref(Hud, "zoneSubtitle", zoneSubtitle);
            Ser.Ref(Hud, "toastGroup", toastGroup);
            Ser.Ref(Hud, "toastLabel", toastLabel);
            Ser.Ref(Hud, "promptGroup", promptGroup);
            Ser.Ref(Hud, "promptLabel", promptLabel);
        }

        private void BuildDialogue(RectTransform root)
        {
            RectTransform panel = Box("DialogueBox", root, new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(1000f, 180f), 1f);
            CanvasGroup group = Hidden(panel);
            TMP_Text speaker = Text("Speaker", panel, "SYSTÈME", 22, Cyan, TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(240f, -34f), new Vector2(420f, 32f), FontStyles.Bold);
            TMP_Text body = Text("Body", panel, string.Empty, 24, Color.white, TextAlignmentOptions.TopLeft,
                new Vector2(0.5f, 0.5f), new Vector2(0f, -14f), new Vector2(920f, 100f));
            TMP_Text hint = Text("ContinueHint", panel, "E  >", 18, Cyan, TextAlignmentOptions.Right,
                new Vector2(1f, 0f), new Vector2(-70f, 26f), new Vector2(100f, 26f));

            Dialogue = panel.gameObject.AddComponent<DialogueController>();
            Ser.Ref(Dialogue, "panel", group);
            Ser.Ref(Dialogue, "speakerLabel", speaker);
            Ser.Ref(Dialogue, "bodyText", body);
            Ser.Ref(Dialogue, "continueHint", hint.gameObject);
        }

        private void BuildFader(RectTransform root)
        {
            RectTransform faderRoot = Rect("ScreenFader", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Fader = faderRoot.gameObject.AddComponent<ScreenFader>();

            RectTransform black = Rect("Black", faderRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            black.gameObject.AddComponent<Image>().color = new Color(0.02f, 0.01f, 0.06f, 1f);
            // Transparent dans l'éditeur ; le LevelController le passe au noir au lancement puis fait un fondu.
            CanvasGroup blackGroup = Hidden(black);

            RectTransform flash = Rect("Flash", faderRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Image flashImage = flash.gameObject.AddComponent<Image>();
            flashImage.color = new Color(1f, 1f, 1f, 0f);
            flashImage.raycastTarget = false;

            RectTransform captionRoot = Rect("Caption", faderRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            CanvasGroup captionGroup = captionRoot.gameObject.AddComponent<CanvasGroup>();
            captionGroup.alpha = 0f;
            TMP_Text caption = Text("Text", captionRoot, string.Empty, 34, Pale, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1100f, 200f), FontStyles.Italic);

            Ser.Ref(Fader, "blackGroup", blackGroup);
            Ser.Ref(Fader, "flashImage", flashImage);
            Ser.Ref(Fader, "captionGroup", captionGroup);
            Ser.Ref(Fader, "caption", caption);
        }

        // ---------- Utilitaires ----------

        // Les éléments temporaires sont invisibles par défaut : la scène reste lisible pendant l'édition.
        private static CanvasGroup Hidden(RectTransform rect)
        {
            CanvasGroup group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            return group;
        }

        private static RectTransform Rect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private RectTransform Box(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, float alpha)
        {
            RectTransform rect = Rect(name, parent, anchor, anchor, position, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = boxSprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1.6f;
            image.color = new Color(1f, 1f, 1f, alpha);
            image.raycastTarget = false;
            return rect;
        }

        private static void Icon(string name, Transform parent, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size)
        {
            RectTransform rect = Rect(name, parent, anchor, anchor, position, size);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        private TMP_Text Text(string name, Transform parent, string value, float size, Color color, TextAlignmentOptions alignment,
            Vector2 anchor, Vector2 position, Vector2 boxSize, FontStyles style = FontStyles.Normal)
        {
            RectTransform rect = Rect(name, parent, anchor, anchor, position, boxSize);
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = style;
            text.raycastTarget = false;
            text.textWrappingMode = TextWrappingModes.Normal;
            return text;
        }
    }
}
