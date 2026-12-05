using UnityEngine;

public class LevelStart : MonoBehaviour
{
    public string[] introLines;      
    public DialogueBox dialogueBox;
    public int startFragments = 1;   // Level 2 : 1, Level 3 : 2

    void Awake()
    {
        PlayerPrefs.SetInt("fragments", startFragments);   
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
