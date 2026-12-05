using UnityEngine;
using UnityEngine.Rendering.Universal;

// Fichier mémoire flottant : en le lisant (E), Nova découvre un indice.
// On peut le relire ; une fois lu, il devient plus pâle.
public class MemoryDocument : Interactable
{
    public int clueId;                   // numéro de l'indice (1, 2 ou 3)
    public DialogueData log;             // le texte affiché
    public DialogueController dialogue;  // la boîte de dialogue
    public ClueJournal journal;          // la liste des indices lus
    public SpriteRenderer visual;        // l'image du fichier
    public GlitchEffect glitch;          // effet de glitch sur l'image
    public Light2D glow;                 // sa lumière
    public Color readColor = new Color(0.65f, 0.7f, 0.95f, 0.75f); // couleur une fois lu

    bool waitingForDialogue; // true pendant la lecture du fichier

    public override string GetPrompt()
    {
        if (journal.Has(clueId))
        {
            return "Relire le fichier";
        }

        return "Lire le fichier corrompu";
    }

    public override void Interact()
    {
        dialogue.Play(log);
        waitingForDialogue = true;
    }

    void Update()
    {
        // Quand le dialogue est fermé, on enregistre l'indice
        if (waitingForDialogue && !dialogue.isOpen)
        {
            waitingForDialogue = false;
            journal.Add(clueId);
        }

        // Apparence : pâle si déjà lu, normal sinon
        if (journal.Has(clueId))
        {
            glitch.baseColor = readColor;
            glow.intensity = 0.3f;
        }
        else
        {
            glitch.baseColor = Color.white;
            glow.intensity = 0.9f;
        }
    }
}
