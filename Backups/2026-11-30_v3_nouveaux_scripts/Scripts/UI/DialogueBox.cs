using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Boîte de dialogue : affiche des phrases lettre par lettre. E passe à la suite.
// Chaque phrase s'écrit "NOM : texte" (ex : "NOVA : Où suis-je ?").
public class DialogueBox : MonoBehaviour
{
    public GameObject panel;             // la boîte (cachée quand il n'y a pas de dialogue)
    public TMP_Text nameText;            // qui parle
    public TMP_Text messageText;         // ce qui est dit
    public GameObject continueHint;      // petit "E >" en bas à droite
    public PlayerMovement player;
    public float lettersPerSecond = 48f;

    public bool isOpen = false;          // true quand un dialogue est affiché

    private string[] lines;              // toutes les phrases du dialogue
    private int lineIndex = 0;           // numéro de la phrase affichée
    private string currentText = "";     // texte de la phrase affichée
    private float letters = 0f;          // nombre de lettres déjà affichées
    private int openFrame = -1;          // image où le dialogue s'est ouvert
    private int closeFrame = -1;         // image où le dialogue s'est fermé

    public void Show(string[] newLines)
    {
        // Pas deux dialogues en même temps, ni avec le E qui vient de fermer le précédent
        if (isOpen || Time.frameCount == closeFrame)
            return;

        lines = newLines;
        lineIndex = 0;
        isOpen = true;
        openFrame = Time.frameCount;
        panel.SetActive(true);
        player.canMove = false;
        Time.timeScale = 0f;   // pause : les virus et les dalles s'arrêtent
        ShowLine();
    }

    void ShowLine()
    {
        // On coupe "NOM : texte" en deux morceaux
        string line = lines[lineIndex];
        int separator = line.IndexOf(" : ");
        nameText.text = line.Substring(0, separator);
        currentText = line.Substring(separator + 3);
        letters = 0f;
        messageText.text = "";
    }

    void Update()
    {
        if (isOpen == false)
            return;

        // Machine à écrire : quelques lettres de plus à chaque image
        if (letters < currentText.Length)
        {
            letters = letters + lettersPerSecond * Time.unscaledDeltaTime;
            int count = Mathf.Min((int)letters, currentText.Length);
            messageText.text = currentText.Substring(0, count);
        }

        continueHint.SetActive(letters >= currentText.Length);

        // Touche E (pas celle qui a ouvert le dialogue)
        if (Keyboard.current.eKey.wasPressedThisFrame && Time.frameCount != openFrame)
        {
            if (letters < currentText.Length)
            {
                letters = currentText.Length;          // afficher toute la phrase
                messageText.text = currentText;
            }
            else
            {
                lineIndex = lineIndex + 1;             // phrase suivante
                if (lineIndex < lines.Length)
                    ShowLine();
                else
                    Close();
            }
        }
    }

    void Close()
    {
        isOpen = false;
        closeFrame = Time.frameCount;
        panel.SetActive(false);
        player.canMove = true;
        Time.timeScale = 1f;   // fin de la pause
    }
}
