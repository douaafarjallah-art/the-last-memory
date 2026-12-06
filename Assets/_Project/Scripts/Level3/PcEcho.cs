using UnityEngine;

public class PcEcho : MonoBehaviour
{
    public DialogueBox dialogue;
    public GameHUD hud;
    public string[] reponseEcho;    

    bool joueurPresent = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            joueurPresent = true;
            hud.ShowPrompt("Interroger ECHO");
        }
    }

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
        if (joueurPresent && Input.GetKeyDown(KeyCode.E) && dialogue.isOpen == false)
        {
            dialogue.Show(reponseEcho);
        }
    }
}
