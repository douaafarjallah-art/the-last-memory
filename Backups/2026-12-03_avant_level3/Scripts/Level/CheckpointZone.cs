using UnityEngine;

public class CheckpointZone : MonoBehaviour
{
    public PlayerMovement player;
    public Transform spawnPoint;      
    public SpriteRenderer hologram;   
    public GameHUD hud;
    public bool activated = false;    

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && activated == false)
        {
            activated = true;
            player.respawnPoint = spawnPoint;                    
            hologram.color = new Color(0.75f, 1f, 1f, 0.95f);    
            hud.ShowMessage("Point de restauration synchronisé");
        }
    }
}
