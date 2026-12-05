using UnityEngine;

// Zone invisible qui couvre une salle : quand Nova entre, on affiche le titre et l'objectif.
public class ZoneTitle : MonoBehaviour
{
    public string title;       // ex : "ZONE A : SECTEUR D'AMORÇAGE"
    public string subtitle;
    public string objective;   // affiché en haut à droite
    public GameHUD hud;

    void OnTriggerEnter2D(Collider2D other)
    {
        // On n'affiche le titre que si on change vraiment de zone
        if (other.CompareTag("Player") && hud.currentZone != title)
        {
            hud.ShowZone(title, subtitle, objective);
        }
    }
}
