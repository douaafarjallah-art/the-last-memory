using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Console du noyau : la fin unique du jeu.
// Étape 1 : E → révélation (message du Dr Nour, puis ECHO et Nova).
// Étape 2 : le PROTOCOLE NOUR s'affiche sur le noyau et ECHO l'accepte.
// Étape 3 : ECHO devient bleu et calme, 3/3 fragments, écran noir, phrases finales, boutons.
public class FinalEnding : MonoBehaviour
{
    public Level3Manager manager;
    public PlayerMovement player;
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public CameraFollow cameraFollow;

    public string[] revealLines;        // révélation
    public string[] protocolLines;      // Nova active le protocole, ECHO accepte
    public string[] captions;           // phrases sur l'écran noir
    public float captionTime = 4.5f;    // durée d'une phrase

    public GameObject protocolBoard;    // les 4 règles écrites sur le noyau (caché au début)
    public SpriteRenderer echoVisual;   // hologramme d'ECHO
    public Glitch echoGlitch;           // le glitch d'ECHO (on l'arrête à la fin)
    public Light2D echoGlow;

    public GameObject blackScreen;      // écran noir (celui du Level 2)
    public GameObject captionObject;
    public TMP_Text captionText;
    public GameObject endButtons;       // boutons Rejouer / Quitter

    private bool playerNear = false;
    private int step = 0;               // 0 = rien, 1 = révélation, 2 = protocole, 3 = phrases
    private int captionIndex = 0;
    private float timer = 0f;

    void Start()
    {
        protocolBoard.SetActive(false);
        endButtons.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && step == 0 && manager.nodesOff == 3)
        {
            playerNear = true;
            hud.ShowPrompt("Console du noyau");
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
        // Étape 1 : la révélation
        if (step == 0 && playerNear && manager.nodesOff == 3 && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            step = 1;
            hud.HidePrompt();
            dialogueBox.Show(revealLines);
            return;
        }

        // Étape 2 : fin de la révélation → le protocole apparaît sur le noyau
        // (JustClosed : on attend une image, sinon la boîte de dialogue refuse de se rouvrir)
        if (step == 1 && dialogueBox.isOpen == false && dialogueBox.JustClosed() == false)
        {
            step = 2;
            protocolBoard.SetActive(true);
            cameraFollow.Shake();
            dialogueBox.Show(protocolLines);
            return;
        }

        // Étape 3 : fin du dialogue → ECHO se calme, écran noir et première phrase
        if (step == 2 && dialogueBox.isOpen == false && dialogueBox.JustClosed() == false)
        {
            step = 3;
            player.canMove = false;
            echoGlitch.enabled = false;
            echoVisual.color = new Color(0.55f, 0.75f, 1f, 0.9f);   // bleu calme
            echoGlow.color = new Color(0.4f, 0.6f, 1f, 1f);
            PlayerPrefs.SetInt("fragments", 3);
            hud.SetFragments(3);
            hud.ShowMessage("Fragment de mémoire restauré : 3/3");
            blackScreen.SetActive(true);
            captionObject.SetActive(true);
            captionIndex = 0;
            captionText.text = captions[0];
            timer = captionTime;
            return;
        }

        // Les phrases défilent une par une, puis les boutons apparaissent
        if (step == 3)
        {
            timer = timer - Time.deltaTime;
            if (timer <= 0)
            {
                captionIndex = captionIndex + 1;
                if (captionIndex < captions.Length)
                {
                    captionText.text = captions[captionIndex];
                    timer = captionTime;
                }
                else
                {
                    step = 4;
                    endButtons.SetActive(true);
                }
            }
        }
    }

    public void Replay()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
