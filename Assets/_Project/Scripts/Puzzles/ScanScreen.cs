using UnityEngine;
using UnityEngine.InputSystem;

// Écran de scan : avec E, le pont invisible apparaît pendant quelques secondes.
public class ScanScreen : MonoBehaviour
{
    public GameObject bridge;          // le pont (désactivé au départ)
    public float showTime = 8f;        // durée pendant laquelle le pont est visible
    public GameHUD hud;
    public PlayerMovement player;
    public string promptText = "Scanner le secteur";                                      // Level 3 : "Mode conseil d'ECHO"
    public string scanMessage = "Scan : un passage se matérialise... mémorise-le !";       // texte affiché au scan

    private bool playerNear = false;
    private float timer = 0f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            hud.ShowPrompt(promptText);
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
            bridge.SetActive(true);   // le pont apparaît
            ShowBridge(true);
            timer = showTime;
            hud.ShowMessage(scanMessage);
        }

        if (timer > 0)
        {
            timer = timer - Time.deltaTime;

            if (timer <= 0)
            {
                bridge.SetActive(false);   // le pont disparaît
            }
            else if (timer < 1.5f)
            {
                // Les dernières secondes, le pont clignote pour prévenir
                bool visible = (int)(timer * 10) % 2 == 0;
                ShowBridge(visible);
            }
        }
    }

    // Affiche ou cache les images du pont (sans toucher aux colliders)
    void ShowBridge(bool visible)
    {
        SpriteRenderer[] parts = bridge.GetComponentsInChildren<SpriteRenderer>();
        for (int i = 0; i < parts.Length; i++)
        {
            parts[i].enabled = visible;
        }
    }
}
