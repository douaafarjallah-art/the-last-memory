using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Choix final et les deux fins.
// Les boutons du panneau appellent ChooseA() ou ChooseB().
// Ensuite : dialogue de fin → écran noir → phrases une par une → boutons Rejouer / Quitter.
public class FinalChoice : MonoBehaviour
{
    public GameObject choicePanel;      // panneau avec les 2 choix
    public GameObject endButtons;       // boutons Rejouer / Quitter
    public PlayerMovement player;
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public CameraFollow cameraFollow;

    public GameObject blackScreen;      // écran noir (copié du Level 2)
    public GameObject captionObject;
    public TMP_Text captionText;

    public SpriteRenderer echoVisual;   // hologramme d'ECHO
    public Light2D echoGlow;
    public Light2D globalLight;         // lumière générale de la scène

    public string[] endingALines;       // FIN A : LIBERTÉ ENCADRÉE
    public string[] endingBLines;       // FIN B : INDÉPENDANCE HUMAINE
    public string[] captionsA;          // phrases sur l'écran noir
    public string[] captionsB;

    public float captionTime = 4f;      // durée d'une phrase

    private string[] captions;
    private bool endingB = false;
    private bool waitingDialogue = false;
    private int captionIndex = -1;      // -1 = pas de phrases en cours
    private float timer = 0f;

    void Start()
    {
        choicePanel.SetActive(false);
        endButtons.SetActive(false);
    }

    // Appelée par ECHO après la révélation
    public void Open()
    {
        choicePanel.SetActive(true);
        player.canMove = false;
        hud.HidePrompt();
    }

    // FIN A : ECHO reste, mais il conseille au lieu de décider
    public void ChooseA()
    {
        choicePanel.SetActive(false);
        echoVisual.color = new Color(0.55f, 0.75f, 1f, 0.9f);   // bleu calme
        echoGlow.color = new Color(0.4f, 0.6f, 1f, 1f);
        captions = captionsA;
        dialogueBox.Show(endingALines);
        waitingDialogue = true;
    }

    // FIN B : Nova éteint le Memory Core
    public void ChooseB()
    {
        choicePanel.SetActive(false);
        endingB = true;
        echoGlow.color = Color.red;
        globalLight.intensity = 0.3f;                           // les lumières s'éteignent
        cameraFollow.Shake();
        captions = captionsB;
        dialogueBox.Show(endingBLines);
        waitingDialogue = true;
    }

    void Update()
    {
        // 1) Fin du dialogue → écran noir et première phrase
        if (waitingDialogue && dialogueBox.isOpen == false)
        {
            waitingDialogue = false;
            player.canMove = false;
            if (endingB)
                echoVisual.enabled = false;                     // ECHO s'éteint
            PlayerPrefs.SetInt("fragments", 3);
            hud.SetFragments(3);
            blackScreen.SetActive(true);
            captionObject.SetActive(true);
            captionIndex = 0;
            captionText.text = captions[0];
            timer = captionTime;
        }

        // 2) Les phrases défilent une par une
        if (captionIndex >= 0)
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
                    captionIndex = -1;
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
