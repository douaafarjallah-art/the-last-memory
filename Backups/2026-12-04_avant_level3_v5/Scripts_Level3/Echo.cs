using UnityEngine;
using UnityEngine.InputSystem;

// ECHO, l'IA holographique au-dessus du noyau.
// Il ne parle pas beaucoup : une ou deux phrases, qui changent avec le nombre de générateurs éteints.
// Quand les 3 sont éteints, il se tait : la suite se passe à la console du noyau (FinalEnding).
public class Echo : MonoBehaviour
{
    public Level3Manager manager;
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public PlayerMovement player;

    public string[] lines0;            // aucun générateur éteint
    public string[] lines1;            // 1 générateur éteint
    public string[] lines2;            // 2 générateurs éteints

    private bool playerNear = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && manager.nodesOff < 3)
        {
            playerNear = true;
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
        if (playerNear && manager.nodesOff < 3 && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (manager.nodesOff == 0)
                dialogueBox.Show(lines0);
            else if (manager.nodesOff == 1)
                dialogueBox.Show(lines1);
            else
                dialogueBox.Show(lines2);
        }
    }
}
