using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Fragment : MonoBehaviour
{
    public string[] revelationLines;    
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public PlayerMovement player;
    public CameraFollow cameraFollow;
    public GameObject crystal;          
    public GameObject memoryHologram;   
    public GameObject blackScreen;      
    public GameObject captionObject;    
    public TMP_Text captionText;

    private bool playerNear = false;
    private bool collected = false;     
    private bool endStarted = false;    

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
        
        if (playerNear && collected == false && player.canMove && Keyboard.current.eKey.wasPressedThisFrame)
        {
            collected = true;
            crystal.SetActive(false);
            memoryHologram.SetActive(true);
            hud.HidePrompt();
            cameraFollow.Shake();

            PlayerPrefs.SetInt("fragments", 2);   
            hud.SetFragments(2);
            hud.ShowMessage("Fragment de mémoire restauré : 2/3");
            dialogueBox.Show(revelationLines);
        }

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
