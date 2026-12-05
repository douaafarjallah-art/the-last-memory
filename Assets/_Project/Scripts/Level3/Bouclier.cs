using UnityEngine;
using UnityEngine.Rendering.Universal;

// Le bouclier du MEMORY CORE : il tombe quand les 3 générateurs sont activés
public class Bouclier : MonoBehaviour
{
    public GameObject bouclier;     // le bouclier autour du MEMORY CORE
    public Light2D lumiereCoeur;    // la lumière du MEMORY CORE
    public SpriteRenderer echo;     // l'hologramme d'ECHO
    public string[] dialogueFin;    // la confession d'ECHO et la décision de Nova
    public DialogueBox dialogue;
    public GameHUD hud;
    public EcranFin ecranFin;

    void Start()
    {
        lumiereCoeur.enabled = false;   // le coeur est éteint au début
    }

    // appelée par le dernier générateur
    public void Ouvrir()
    {
        bouclier.SetActive(false);
        lumiereCoeur.enabled = true;
        echo.color = new Color(0.55f, 0.75f, 1f, 0.9f);   // ECHO devient bleue et calme
        hud.SetFragments(3);                              // fragments 3/3
        dialogue.Show(dialogueFin);
        Invoke("Fin", 0.5f);            // après le dialogue
    }

    void Fin()
    {
        ecranFin.Afficher();
    }
}
