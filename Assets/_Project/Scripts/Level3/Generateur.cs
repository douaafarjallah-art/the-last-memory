using UnityEngine;
using UnityEngine.Rendering.Universal;
public class Generateur : MonoBehaviour
{
    public string[] reponseEcho;    
    public string[] texteErreur;    
    public Light2D lumiere;         
    public GameObject dalles;       
    public Generateur suivant;      
    public Bouclier bouclier;       
    public PcEcho pc;
    public DialogueBox dialogue;
    public GameHUD hud;

    public void Commencer()             
    {
        lumiere.color = Color.yellow;
        dalles.SetActive(true);
        pc.reponseEcho = reponseEcho;   
    }

    public void Repondre(bool bonneReponse)   
    {
        if (bonneReponse)
        {
            lumiere.color = Color.cyan;     
            dalles.SetActive(false);
            hud.AddClue();
            if (suivant != null) suivant.Commencer();
            else bouclier.Ouvrir();
        }
        else
        {
            lumiere.color = Color.red;      
            dialogue.Show(texteErreur);
            Invoke("Commencer", 0.5f);      
        }
    }
}
