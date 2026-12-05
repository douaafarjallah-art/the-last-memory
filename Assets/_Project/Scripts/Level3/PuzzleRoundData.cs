using UnityEngine;

namespace TheLastMemory
{
    // Une preuve (document) posée près du générateur.
    [System.Serializable]
    public class RoundDocument
    {
        public string title = "DOCUMENT";          // nom affiché sur le document et dans le dialogue
        [TextArea(2, 4)] public string[] lines;    // une ligne = une page du dialogue
    }

    // Toutes les données d'UN round (un générateur).
    // On modifie le contenu ici, dans l'Inspector, sans toucher au code.
    // Créer un nouveau round : clic droit > Create > THE LAST MEMORY > Puzzle Round.
    [CreateAssetMenu(fileName = "Round", menuName = "THE LAST MEMORY/Puzzle Round")]
    public class PuzzleRoundData : ScriptableObject
    {
        [Header("Générateur")]
        public string generatorName = "GEN-1";
        [TextArea(2, 4)] public string question;

        [Header("Preuves (3 maximum)")]
        public RoundDocument[] documents;

        [Header("Réponse d'ECHO au terminal (format \"ECHO : texte\")")]
        [TextArea(2, 4)] public string[] echoAnswer;
        public bool echoIsRight = true;             // false = ECHO se trompe dans ce round

        [Header("Choix sur le panneau du générateur (4 maximum)")]
        public string[] choices;
        public int correctChoice = 0;               // 0 = premier choix, 1 = deuxième...

        [Header("Réactions (format \"NOM : texte\")")]
        [TextArea(2, 4)] public string[] linesIfWrong;
        [TextArea(2, 4)] public string[] linesIfRight;
    }
}
