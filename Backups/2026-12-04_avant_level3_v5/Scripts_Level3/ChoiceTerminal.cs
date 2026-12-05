using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Une console à choix : chaque appui sur E affiche le choix suivant (puis revient au premier).
// Elle sert dans les 3 épreuves :
// - Épreuve 1 : étiquette FIABLE / FALSIFIÉ d'un journal, et console de la cause.
// - Épreuve 2 : socle de la frise (souvenir A, B, C...).
// - Épreuve 3 : jauge d'énergie d'un secteur (0 à 5).
// L'épreuve lit simplement "value" pour savoir ce que le joueur a choisi.
public class ChoiceTerminal : MonoBehaviour
{
    public string label = "Console";    // nom affiché dans l'invite [E]
    public string[] options;            // les choix possibles (texte court)
    public string prefix = "";          // texte affiché avant le choix (ex. "HÔPITAL\n")
    public Color[] colors;              // couleur pour chaque choix (peut rester vide)
    public int value = 0;               // choix actuel
    public bool locked = false;         // true quand l'épreuve est réussie : on ne peut plus changer

    public TMP_Text valueText;          // texte dans le monde
    public SpriteRenderer visual;       // image de la console (prend la couleur du choix)
    public GameHUD hud;
    public PlayerMovement player;
    public DialogueBox dialogueBox;

    private bool playerNear = false;

    void Start()
    {
        Refresh();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
            ShowPrompt();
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
        if (playerNear && locked == false && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            value = value + 1;
            if (value >= options.Length)
                value = 0;
            Refresh();
            ShowPrompt();
        }
    }

    // Met à jour le texte et la couleur
    public void Refresh()
    {
        valueText.text = prefix + options[value];
        if (value < colors.Length)
        {
            valueText.color = colors[value];
            if (visual != null)
                visual.color = colors[value];
        }
    }

    void ShowPrompt()
    {
        if (locked)
            hud.ShowPrompt(label + " : " + options[value] + " (verrouillé)");
        else
            hud.ShowPrompt(label + " : " + options[value]);
    }
}
