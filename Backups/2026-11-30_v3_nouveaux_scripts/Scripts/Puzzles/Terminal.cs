using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// Un terminal (A, B, C ou D) de la zone C. Avec E, il envoie sa lettre au TerminalCode.
public class Terminal : MonoBehaviour
{
    public string letter = "A";      // lettre du terminal
    public TerminalCode code;        // vérifie l'ordre des lettres
    public SpriteRenderer visual;    // image du terminal
    public Light2D glow;             // lumière du terminal
    public GameHUD hud;
    public PlayerMovement player;

    private bool playerNear = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            hud.ShowPrompt("Activer le terminal " + letter);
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
            code.Press(this);
        }
    }

    // Change la couleur du terminal (cyan = bon, rouge = erreur)
    public void SetColor(Color color)
    {
        visual.color = color;
        glow.color = color;
    }
}
