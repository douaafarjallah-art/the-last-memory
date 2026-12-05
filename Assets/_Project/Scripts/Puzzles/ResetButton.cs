using UnityEngine;
using UnityEngine.InputSystem;

// Bouton rouge : avec E, tous les blocs retournent à leur place.
public class ResetButton : MonoBehaviour
{
    public PushableBlock[] blocks;   // les blocs de la salle
    public GameHUD hud;
    public PlayerMovement player;

    private bool playerNear = false; // Nova est-elle à côté du bouton ?

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            hud.ShowPrompt("Réinitialiser les blocs");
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
            for (int i = 0; i < blocks.Length; i++)
            {
                blocks[i].ResetPosition();
            }

            hud.ShowMessage("Blocs réinitialisés");
        }
    }
}
