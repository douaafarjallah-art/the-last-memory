using UnityEngine;

// Zone invisible qui couvre une salle : quand Nova y entre, on affiche le titre et l'objectif.
public class ZoneTrigger : MonoBehaviour
{
    public ZoneData zone;       // les textes de la zone
    public HudController hud;   // l'interface

    void OnTriggerEnter2D(Collider2D other)
    {
        // On affiche le titre seulement si c'est Nova et si on change de zone
        if (other.GetComponent<PlayerController>() != null && hud.currentZone != zone)
        {
            hud.ShowZone(zone);
        }
    }
}
