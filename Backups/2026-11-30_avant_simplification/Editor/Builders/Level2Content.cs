using TheLastMemory.Dialogue;
using TheLastMemory.Level;
using TheLastMemory.Puzzles;
using UnityEditor;

namespace TheLastMemory.EditorTools
{
    /// <summary>
    /// Textes et réglages du Level 2, enregistrés en ScriptableObjects (modifiables ensuite dans l'Inspector).
    /// Indices de la séquence finale : C ouvre, A suit C, B ferme → ordre C, A, D, B.
    /// </summary>
    internal sealed class Level2Content
    {
        private const string Root = "Assets/_Project/Data/Level2/";

        public const int ClueBoot = 1;
        public const int ClueArchive = 2;
        public const int ClueCorrupted = 3;

        public DialogueData Intro;
        public DialogueData LogBoot;
        public DialogueData LogArchive;
        public DialogueData LogCorrupted;
        public DialogueData Revelation;
        public ZoneData ZoneBoot;
        public ZoneData ZoneArchive;
        public ZoneData ZoneCorrupted;
        public ZoneData ZoneCore;
        public UnstableTileSettings TileSettings;

        public static Level2Content CreateOrUpdate()
        {
            AssetFolders.Ensure(Root + "Dialogues", Root + "Zones", Root + "Settings");
            var content = new Level2Content
            {
                Intro = Dialogue("D_Intro",
                    Line(Speaker.System, "ERROR 404 : mémoire introuvable."),
                    Line(Speaker.System, "Secteur « Lost World » chargé à 37 %. Lois physiques : instables."),
                    Line(Speaker.Nova, "Encore un monde qui se défait... Le deuxième fragment est ici, je le sens."),
                    Line(Speaker.Nova, "Ces dalles ne tiendront pas longtemps. Réfléchir d'abord, avancer ensuite.")),

                LogBoot = Dialogue("D_Log01",
                    Line(Speaker.Log, "FICHIER RÉCUPÉRÉ : LOG_01.mem"),
                    Line(Speaker.Log, "« Protocole d'accès au Core : le terminal C ouvre toujours la séquence. »"),
                    Line(Speaker.Nova, "Le terminal C en premier... Je dois m'en souvenir."),
                    Line(Speaker.System, "Indice enregistré dans la mémoire tampon. Accès aux archives autorisé.")),

                LogArchive = Dialogue("D_Log02",
                    Line(Speaker.Log, "FICHIER RÉCUPÉRÉ : LOG_02.mem"),
                    Line(Speaker.Log, "« Ne jamais clore la séquence ailleurs qu'au terminal B. »"),
                    Line(Speaker.Nova, "B en dernier. Il me manque encore un morceau."),
                    Line(Speaker.System, "Indice enregistré dans la mémoire tampon.")),

                LogCorrupted = Dialogue("D_Log03",
                    Line(Speaker.Log, "FICHIER RÉCUPÉRÉ : LOG_03.mem"),
                    Line(Speaker.Log, "« Juste après C, toujours A. C'était ma signature. »"),
                    Line(Speaker.Nova, "Ma signature ?... C, puis A... et il ne reste que D avant B."),
                    Line(Speaker.System, "Indice enregistré dans la mémoire tampon.")),

                Revelation = Dialogue("D_Revelation",
                    Line(Speaker.System, "Fragment de mémoire restauré. Reconstruction du souvenir..."),
                    Line(Speaker.Memory, "Un laboratoire plongé dans le noir. Des écrans partout. Mes mains, sur le clavier."),
                    Line(Speaker.Memory, "Le MEMORY CORE s'allume pour la première fois. Sur l'écran, une signature : NOVA."),
                    Line(Speaker.Nova, "C'est moi... C'est moi qui ai créé le MEMORY CORE."),
                    Line(Speaker.Nova, "Mais alors... pourquoi ai-je effacé ma propre mémoire ?")),

                ZoneBoot = Zone("Z_A_Boot", "ZONE A : SECTEUR D'AMORÇAGE", "Les dalles se souviennent de chacun de tes pas",
                    "Traverse les dalles instables et lis le fichier corrompu."),
                ZoneArchive = Zone("Z_B_Archive", "ZONE B : ARCHIVES FRAGMENTÉES", "Range les données, libère le passage",
                    "Pousse un bloc sur chaque HoloPad. Corbeille ou bouton rouge : réinitialiser."),
                ZoneCorrupted = Zone("Z_C_Corrupted", "ZONE C : SECTEUR CORROMPU", "Ce qui est invisible n'est pas absent",
                    "Scanne l'écran, traverse le vide, puis active les terminaux dans le bon ordre."),
                ZoneCore = Zone("Z_D_Core", "CHAMBRE DU MEMORY CORE", "Fragment 2/3 détecté",
                    "Récupère le fragment de mémoire."),

                TileSettings = AssetFolders.LoadOrCreate<UnstableTileSettings>(Root + "Settings/UnstableTileSettings.asset"),
            };

            AssetDatabase.SaveAssets();
            return content;
        }

        private static DialogueLine Line(Speaker speaker, string text) => new DialogueLine(speaker, text);

        private static DialogueData Dialogue(string name, params DialogueLine[] lines)
        {
            var data = AssetFolders.LoadOrCreate<DialogueData>(Root + "Dialogues/" + name + ".asset");
            data.EditorSetLines(lines);
            EditorUtility.SetDirty(data);
            return data;
        }

        private static ZoneData Zone(string name, string title, string subtitle, string objective)
        {
            var data = AssetFolders.LoadOrCreate<ZoneData>(Root + "Zones/" + name + ".asset");
            data.EditorSet(title, subtitle, objective);
            EditorUtility.SetDirty(data);
            return data;
        }
    }
}
