using UnityEngine;
using UnityEngine.InputSystem;


public class MemoryFile : MonoBehaviour
{
    public string[] lines;            
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public PlayerMovement player;
    public SpriteRenderer visual;     
    public GameObject doorToOpen;      
    public string doorMessage;
    public bool addClue = true;       // Level 3 : false (les preuves ne comptent pas dans le compteur)
    public string promptLabel = "Lire le fichier corrompu";   // Level 3 : "Lire la preuve"

    private bool playerNear = false;
    private bool isRead = false;       
    private bool reading = false;      

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            if (isRead)
                hud.ShowPrompt("Relire le fichier");
            else
                hud.ShowPrompt(promptLabel);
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
        
        if (playerNear && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
        {
            dialogueBox.Show(lines);
            reading = true;
        }

        if (reading && dialogueBox.isOpen == false)
        {
            reading = false;
            if (isRead == false)
            {
                isRead = true;
                if (addClue)
                    hud.AddClue();
                hud.ShowPrompt("Relire le fichier");
                visual.color = new Color(0.65f, 0.7f, 0.95f, 0.75f);

                if (doorToOpen != null)
                {
                    doorToOpen.SetActive(false);   
                    hud.ShowMessage(doorMessage);
                }
            }
        }
    }
}
