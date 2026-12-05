using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Le fragment de mémoire : avec E, on le récupère et le niveau se termine.
public class Fragment : MonoBehaviour
{
    public string[] revelationLines;    // texte de la révélation finale
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public PlayerMovement player;
    public CameraFollow cameraFollow;
    public GameObject crystal;          // le cristal (caché quand on le prend)
    public GameObject memoryHologram;   // hologramme du souvenir (affiché à la fin)
    public GameObject blackScreen;      // écran noir de fin
    public GameObject captionObject;    // texte au centre de l'écran noir
    public TMP_Text captionText;

    private bool playerNear = false;
    private bool collected = false;     // fragment récupéré ?
    private bool endStarted = false;    // écran de fin affiché ?

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && collected == false)
        {
            playerNear = true;
            hud.ShowPrompt("Récupérer le fragment de mémoire");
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
        // 1. On récupère le fragment
        if (playerNear && collected == false && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
        {
            collected = true;
            crystal.SetActive(false);
            memoryHologram.SetActive(true);
            hud.HidePrompt();
            cameraFollow.Shake();

            PlayerPrefs.SetInt("fragments", 2);   // sauvegarde : 2 fragments sur 3
            hud.SetFragments(2);
            hud.ShowMessage("Fragment de mémoire restauré : 2/3");
            dialogueBox.Show(revelationLines);
        }

        // 2. La révélation est finie : écran noir, question finale, puis Level 3
        if (collected && endStarted == false && dialogueBox.isOpen == false)
        {
            endStarted = true;
            player.canMove = false;
            blackScreen.SetActive(true);
            captionObject.SetActive(true);
            captionText.text = "Pourquoi ai-je effacé ma propre mémoire ?";
            Invoke("ShowLevelTitle", 3f);
            Invoke("LoadNextLevel", 5f);
        }
    }

    void ShowLevelTitle()
    {
        captionText.text = "LEVEL 3 : THE FINAL TRUTH";
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene("Level3_FinalTruth");
    }
}
