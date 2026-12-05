using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// ÉPREUVE 1 : PENSER — « L'incident de 02:10 ».
// Terminal "Soumettre" : avec E, on vérifie le raisonnement du joueur.
// Bonne réponse : le journal 3 est FALSIFIÉ (les autres FIABLES) et la cause est ECHO.
public class TruthPuzzle : MonoBehaviour
{
    public ChoiceTerminal[] logs;       // les 6 étiquettes (0 = FIABLE, 1 = FALSIFIÉ)
    public ChoiceTerminal cause;        // 0 = LINA, 1 = PANNE MATÉRIELLE, 2 = ECHO
    public int falseLog = 2;            // le journal n°3 (on compte à partir de 0)
    public int goodCause = 2;           // ECHO

    public ControlNode node;            // GEN-1
    public TMP_Text verdictText;        // le grand écran d'ECHO
    public string verdictTruth;         // ce que l'écran affiche quand la vérité est trouvée
    public SpriteRenderer verdictBack;  // fond de l'écran
    public GameHUD hud;
    public PlayerMovement player;
    public DialogueBox dialogueBox;
    public CameraFollow cameraFollow;

    public string[] wrongLines;         // ECHO, à la première erreur
    public string[] hintLines;          // indice, à partir de la 2e erreur

    private bool playerNear = false;
    private bool solved = false;
    private int errors = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && solved == false)
        {
            playerNear = true;
            hud.ShowPrompt("Soumettre ma conclusion");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            hud.HidePrompt();
        }
    }

    void Update()
    {
        if (playerNear && solved == false && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Check();
        }
    }

    void Check()
    {
        // 1) Règle de l'énigme : un seul journal a été modifié
        int marked = 0;
        for (int i = 0; i < logs.Length; i++)
        {
            if (logs[i].value == 1)
                marked = marked + 1;
        }
        if (marked != 1)
        {
            hud.ShowMessage("Règle : UN SEUL journal a été modifié. Tu en as marqué " + marked + ".");
            return;
        }

        // 2) Le bon journal et la bonne cause ?
        if (logs[falseLog].value == 1 && cause.value == goodCause)
        {
            solved = true;
            for (int i = 0; i < logs.Length; i++)
                logs[i].locked = true;
            cause.locked = true;
            verdictText.text = verdictTruth;
            verdictText.color = new Color(1f, 0.7f, 0.7f);
            verdictBack.color = new Color(0.3f, 0f, 0.05f, 0.9f);
            hud.HidePrompt();
            node.SwitchOff();                    // le Level3Manager affiche la réaction d'ECHO
            return;
        }

        // 3) Erreur : rien n'est remis à zéro, on peut corriger
        errors = errors + 1;
        cameraFollow.Shake();
        hud.ShowMessage("Conclusion rejetée");
        if (errors == 1)
            dialogueBox.Show(wrongLines);
        else
            dialogueBox.Show(hintLines);
    }
}
