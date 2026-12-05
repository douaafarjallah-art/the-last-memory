using UnityEngine;

// Point de sauvegarde : quand Nova passe dessus, elle réapparaîtra ici après une mort.
public class CheckpointZone : MonoBehaviour
{
    public PlayerMovement player;
    public Transform spawnPoint;      // endroit où Nova réapparaît
    public SpriteRenderer hologram;   // hologramme de Nova (s'allume quand activé)
    public GameHUD hud;
    public bool activated = false;    // déjà activé ?

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && activated == false)
        {
            activated = true;
            player.respawnPoint = spawnPoint;                    // nouveau point de retour
            hologram.color = new Color(0.75f, 1f, 1f, 0.95f);    // l'hologramme s'allume
            hud.ShowMessage("Point de restauration synchronisé");
        }
    }
}
