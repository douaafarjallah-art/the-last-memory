using UnityEngine;

// Petit cercle sous les pieds de Nova.
// Il compte les dalles et les ponts sous ses pieds, et détecte le vide.
public class PlayerFeet : MonoBehaviour
{
    public PlayerMovement player;
    private int groundCount = 0;   // nombre de dalles (tag "Ground") sous les pieds

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
            groundCount = groundCount + 1;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
            groundCount = groundCount - 1;
    }

    // Appelée tant que les pieds touchent une zone
    void OnTriggerStay2D(Collider2D other)
    {
        // Au-dessus du vide (tag "Void") sans dalle sous les pieds : Nova tombe
        if (other.CompareTag("Void") && groundCount <= 0)
            player.Die("Chute dans le vide : restauration...");
    }
}
