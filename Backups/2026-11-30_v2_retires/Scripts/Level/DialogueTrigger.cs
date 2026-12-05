using UnityEngine;

// Lance un dialogue au début du niveau (playOnStart) ou quand Nova entre dans la zone.
public class DialogueTrigger : MonoBehaviour
{
    public DialogueData dialogue;          // le texte à afficher
    public DialogueController controller;  // la boîte de dialogue
    public bool playOnStart;               // true = au début du niveau
    public float startDelay = 1.2f;        // attente avant le dialogue de début

    bool played; // le dialogue ne se joue qu'une fois

    void Start()
    {
        if (playOnStart)
        {
            Invoke("PlayDialogue", startDelay); // appelle PlayDialogue() après startDelay secondes
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!playOnStart && other.GetComponent<PlayerController>() != null)
        {
            PlayDialogue();
        }
    }

    void PlayDialogue()
    {
        if (!played)
        {
            played = true;
            controller.Play(dialogue);
        }
    }
}
