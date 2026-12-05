using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// Générateur (nœud de contrôle d'ECHO).
// GEN-1 et GEN-2 s'éteignent quand leur défi est réussi (AddProgress).
// GEN-3 s'éteint à la main avec E (canUseE = true).
public class ControlNode : MonoBehaviour
{
    public string nodeName = "GEN-1";
    public int needed = 3;            // nombre de réussites pour l'éteindre (défi 1 : 3, défi 2 : 4)
    public bool canUseE = false;      // true seulement pour GEN-3
    public Level3Manager manager;
    public GameHUD hud;
    public PlayerMovement player;
    public DialogueBox dialogueBox;
    public SpriteRenderer visual;     // image du générateur
    public Light2D glow;              // lumière du générateur

    public bool isOff = false;

    private int progress = 0;
    private bool playerNear = false;

    // Appelée par un défi à chaque bonne action
    public void AddProgress()
    {
        progress = progress + 1;
        if (progress >= needed)
            SwitchOff();
    }

    public void SwitchOff()
    {
        if (isOff)
            return;

        isOff = true;
        visual.color = new Color(0.35f, 0.35f, 0.45f, 1f);   // gris : plus d'énergie
        glow.color = Color.red;                               // alarme rouge
        glow.intensity = 0.5f;
        hud.HidePrompt();
        hud.ShowMessage(nodeName + " désactivé");
        manager.NodeOff();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && canUseE && isOff == false)
        {
            playerNear = true;
            hud.ShowPrompt("Désactiver " + nodeName);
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
        if (playerNear && canUseE && isOff == false && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SwitchOff();
        }
    }
}
