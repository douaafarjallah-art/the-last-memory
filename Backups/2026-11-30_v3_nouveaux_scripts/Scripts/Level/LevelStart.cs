using UnityEngine;

// Début du niveau : Nova a déjà le fragment du Level 1, puis le dialogue d'accueil commence.
public class LevelStart : MonoBehaviour
{
    public string[] introLines;      // texte d'accueil ("ERROR 404...")
    public DialogueBox dialogueBox;

    void Awake()
    {
        PlayerPrefs.SetInt("fragments", 1);   // 1 fragment récupéré dans le Level 1
    }

    void Start()
    {
        Invoke("PlayIntro", 1.2f);   // attendre 1,2 seconde avant le dialogue
    }

    void PlayIntro()
    {
        dialogueBox.Show(introLines);
    }
}
