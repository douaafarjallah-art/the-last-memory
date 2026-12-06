using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Bouclier : MonoBehaviour
{
    public GameObject bouclier;     
    public Light2D lumiereCoeur;    
    public SpriteRenderer echo;     
    public string[] dialogueFin;    
    public DialogueBox dialogue;
    public GameHUD hud;
    public EcranFin ecranFin;

    void Start()
    {
        lumiereCoeur.enabled = false;  
    }

    public void Ouvrir()
    {
        bouclier.SetActive(false);
        lumiereCoeur.enabled = true;
        echo.color = new Color(0.55f, 0.75f, 1f, 0.9f);   
        hud.SetFragments(3);                              
        dialogue.Show(dialogueFin);
        Invoke("Fin", 0.5f);            
    }

    void Fin()
    {
        ecranFin.Afficher();
    }
}
