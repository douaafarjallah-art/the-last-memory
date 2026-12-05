using UnityEngine;

public class LevelStart : MonoBehaviour
{
    public string[] introLines;      
    public DialogueBox dialogueBox;

    void Awake()
    {
        PlayerPrefs.SetInt("fragments", 1);   
    }

    void Start()
    {
        Invoke("PlayIntro", 1.2f);   
    }

    void PlayIntro()
    {
        dialogueBox.Show(introLines);
    }
}
