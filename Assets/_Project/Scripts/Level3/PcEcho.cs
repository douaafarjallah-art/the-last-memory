using UnityEngine;

// Le PC d'ECHO : Nova appuie sur E et ECHO donne sa réponse
public class PcEcho : MonoBehaviour
{
    public DialogueBox dialogue;
    public GameHUD hud;
    public string[] reponseEcho;    // la réponse d'ECHO (changée par chaque générateur)

    bool joueurPresent = false;

    // si le joueur arrive devant le PC
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            joueurPresent = true;
            hud.ShowPrompt("Interroger ECHO");
        }
    }

    // si le joueur part
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            joueurPresent = false;
            hud.HidePrompt();
        }
    }

    void Update()
    {
        // E devant le PC : ECHO répond
        if (joueurPresent && Input.GetKeyDown(KeyCode.E) && dialogue.isOpen == false)
        {
            dialogue.Show(reponseEcho);
        }
    }
}
