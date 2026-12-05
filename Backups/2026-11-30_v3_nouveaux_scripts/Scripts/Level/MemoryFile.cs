using UnityEngine;
using UnityEngine.InputSystem;

// Fichier mémoire : avec E, Nova lit un texte qui contient un indice.
// Le premier fichier ouvre aussi la porte de la zone A.
public class MemoryFile : MonoBehaviour
{
    public string[] lines;             // texte du fichier ("NOM : phrase")
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public PlayerMovement player;
    public SpriteRenderer visual;      // image du fichier (devient pâle une fois lu)
    public GameObject doorToOpen;      // porte à ouvrir après la lecture (peut être vide)
    public string doorMessage;

    private bool playerNear = false;
    private bool isRead = false;       // déjà lu ?
    private bool reading = false;      // en train d'être lu ?

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            if (isRead)
                hud.ShowPrompt("Relire le fichier");
            else
                hud.ShowPrompt("Lire le fichier corrompu");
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
        // Appui sur E à côté du fichier : on ouvre le dialogue
        if (playerNear && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
        {
            dialogueBox.Show(lines);
            reading = true;
        }

        // Le dialogue vient de se fermer : on compte l'indice (une seule fois)
        if (reading && dialogueBox.isOpen == false)
        {
            reading = false;
            if (isRead == false)
            {
                isRead = true;
                hud.AddClue();
                hud.ShowPrompt("Relire le fichier");
                visual.color = new Color(0.65f, 0.7f, 0.95f, 0.75f);

                if (doorToOpen != null)
                {
                    doorToOpen.SetActive(false);   // la porte disparaît
                    hud.ShowMessage(doorMessage);
                }
            }
        }
    }
}
