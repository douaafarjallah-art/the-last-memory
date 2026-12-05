using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;             
    public TMP_Text nameText;            
    public TMP_Text messageText;         
    public GameObject continueHint;      
    public PlayerMovement player;
    public float lettersPerSecond = 48f;

    public bool isOpen = false;         

    private string[] lines;              
    private int lineIndex = 0;           
    private string currentText = "";     
    private float letters = 0f;          
    private int openFrame = -1;          
    private int closeFrame = -1;         

    public void Show(string[] newLines)
    {
        if (isOpen || Time.frameCount == closeFrame)
            return;

        lines = newLines;
        lineIndex = 0;
        isOpen = true;
        openFrame = Time.frameCount;
        panel.SetActive(true);
        player.canMove = false;
        Time.timeScale = 0f;   
        ShowLine();
    }

    void ShowLine()
    {
         
        string line = lines[lineIndex];
        int separator = line.IndexOf(" : ");
        nameText.text = line.Substring(0, separator);
        currentText = line.Substring(separator + 3);
        letters = 0f;
        messageText.text = "";
    }

    void Update()
    {
        if (isOpen == false)
            return;

        if (letters < currentText.Length)
        {
            letters = letters + lettersPerSecond * Time.unscaledDeltaTime;
            int count = Mathf.Min((int)letters, currentText.Length);
            messageText.text = currentText.Substring(0, count);
        }

        continueHint.SetActive(letters >= currentText.Length);

        if (Keyboard.current.eKey.wasPressedThisFrame && Time.frameCount != openFrame)
        {
            if (letters < currentText.Length)
            {
                letters = currentText.Length;          // afficher toute la phrase
                messageText.text = currentText;
            }
            else
            {
                lineIndex = lineIndex + 1;             // phrase suivante
                if (lineIndex < lines.Length)
                    ShowLine();
                else
                    Close();
            }
        }
    }

    // Vrai pendant la frame où le dialogue se ferme :
    // évite que le même appui sur E relance tout de suite une autre action.
    public bool JustClosed()
    {
        return Time.frameCount == closeFrame;
    }

    void Close()
    {
        isOpen = false;
        closeFrame = Time.frameCount;
        panel.SetActive(false);
        player.canMove = true;
        Time.timeScale = 1f;   // fin de la pause
    }
}
