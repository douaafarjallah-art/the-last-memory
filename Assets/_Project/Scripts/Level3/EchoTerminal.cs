using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory
{
    // Le PC "Terminal ECHO". Avec E, ECHO donne sa réponse pour le générateur en cours.
    // ECHO parle toujours avec assurance... même quand elle se trompe.
    public class EchoTerminal : MonoBehaviour
    {
        [SerializeField] private RoundController rounds;
        [SerializeField] private DialogueBox dialogueBox;
        [SerializeField] private GameHUD hud;
        [SerializeField] private PlayerMovement player;
        [SerializeField] private string[] linesWhenDone = { "ECHO : Les trois générateurs sont en ligne. Je n'ai plus rien à te répondre." };

        [Header("Glitch quand ECHO se trompe (le seul indice visuel)")]
        [SerializeField] private SpriteRenderer echoHologram;
        [SerializeField] private SpriteRenderer terminalScreen;   // l'écran du PC
        [SerializeField] private Light2D terminalLight;           // la lumière du PC (visible autour de Nova)
        [SerializeField] private Color glitchColor = new Color(1f, 0.3f, 0.8f, 0.85f);

        private bool playerNear = false;
        private bool lying = false;        // vrai pendant une réponse fausse d'ECHO
        private Color normalColor;
        private Color screenColor;
        private Color lightColor;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerNear = true;
                hud.ShowPrompt("Interroger ECHO");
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
            if (playerNear && player.canMove && dialogueBox.JustClosed() == false
                && Keyboard.current.eKey.wasPressedThisFrame)
            {
                PuzzleRoundData round = rounds.CurrentRound;
                if (round == null)
                {
                    dialogueBox.Show(linesWhenDone);
                }
                else
                {
                    dialogueBox.Show(round.echoAnswer);
                    if (round.echoIsRight == false)
                    {
                        lying = true;
                        normalColor = echoHologram.color;
                        screenColor = terminalScreen.color;
                        lightColor = terminalLight.color;
                    }
                }
                return;
            }

            // Pendant qu'ECHO se trompe, son hologramme et le PC clignotent (le jeu est en pause : temps "unscaled")
            if (lying)
            {
                if (dialogueBox.isOpen)
                {
                    bool flash = Mathf.Repeat(Time.unscaledTime, 0.5f) < 0.15f;
                    if (flash)
                    {
                        echoHologram.color = glitchColor;
                        terminalScreen.color = glitchColor;
                        terminalLight.color = glitchColor;
                    }
                    else
                    {
                        echoHologram.color = normalColor;
                        terminalScreen.color = screenColor;
                        terminalLight.color = lightColor;
                    }
                }
                else
                {
                    echoHologram.color = normalColor;
                    terminalScreen.color = screenColor;
                    terminalLight.color = lightColor;
                    lying = false;
                }
            }
        }
    }
}
