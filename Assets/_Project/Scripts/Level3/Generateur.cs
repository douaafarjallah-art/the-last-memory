using UnityEngine;
using UnityEngine.Rendering.Universal;
// Un générateur : il attend que Nova marche sur la bonne dalle
public class Generateur : MonoBehaviour
{
    public string[] reponseEcho;    // ce que dit ECHO au PC pour ce générateur
    public string[] texteErreur;    // ce qui est dit si on se trompe
    public Light2D lumiere;         // la lumière du générateur
    public GameObject dalles;       // les 3 dalles de ce générateur
    public Generateur suivant;      // le générateur d'après (vide pour GEN-3)
    public Bouclier bouclier;       // pour GEN-3 : le bouclier à ouvrir
    public PcEcho pc;
    public DialogueBox dialogue;
    public GameHUD hud;

    public void Commencer()             // c'est le tour de ce générateur
    {
        lumiere.color = Color.yellow;
        dalles.SetActive(true);
        pc.reponseEcho = reponseEcho;   // ECHO parle de ce générateur
    }

    public void Repondre(bool bonneReponse)   // appelée par une dalle
    {
        if (bonneReponse)
        {
            lumiere.color = Color.cyan;     // activé
            dalles.SetActive(false);
            hud.AddClue();
            if (suivant != null) suivant.Commencer();
            else bouclier.Ouvrir();
        }
        else
        {
            lumiere.color = Color.red;      // surcharge
            dialogue.Show(texteErreur);
            Invoke("Commencer", 0.5f);      // on recommence après le dialogue
        }
    }
}
