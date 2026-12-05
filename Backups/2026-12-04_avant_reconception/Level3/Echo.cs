using UnityEngine;
using UnityEngine.InputSystem;

// ECHO, l'IA holographique au centre du noyau.
// Ses répliques changent selon le nombre de générateurs éteints.
// Quand les 3 sont éteints : révélation finale, puis le choix (FinalChoice).
public class Echo : MonoBehaviour
{
    public Level3Manager manager;
    public FinalChoice finalChoice;
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public PlayerMovement player;

    public string[] lines0;            // aucun générateur éteint
    public string[] lines1;            // 1 générateur éteint
    public string[] lines2;            // 2 générateurs éteints
    public string[] revealLines;       // confrontation finale : si Nova a obéi à ECHO sans vérifier (# = nombre)
    public string[] revealLinesFree;   // confrontation finale : si Nova n'a jamais obéi aveuglément

    private bool playerNear = false;
    private bool revealing = false;    // la révélation est en cours de lecture
    private bool finished = false;     // le choix final a été lancé

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && finished == false)
        {
            playerNear = true;
            if (manager.nodesOff == 3)
                hud.ShowPrompt("Affronter ECHO");
            else
                hud.ShowPrompt("Parler à ECHO");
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
        if (playerNear && finished == false && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (manager.nodesOff == 0)
                dialogueBox.Show(lines0);
            else if (manager.nodesOff == 1)
                dialogueBox.Show(lines1);
            else if (manager.nodesOff == 2)
                dialogueBox.Show(lines2);
            else
            {
                if (manager.blindTrust > 0)
                {
                    // On remplace # par le nombre de fois où Nova a suivi ECHO sans vérifier
                    for (int i = 0; i < revealLines.Length; i++)
                        revealLines[i] = revealLines[i].Replace("#", manager.blindTrust.ToString());
                    dialogueBox.Show(revealLines);
                }
                else
                {
                    dialogueBox.Show(revealLinesFree);
                }
                revealing = true;
                finished = true;
                hud.HidePrompt();
            }
        }

        // Quand la révélation est terminée, on ouvre le choix final
        if (revealing && dialogueBox.isOpen == false)
        {
            revealing = false;
            finalChoice.Open();
        }
    }
}
