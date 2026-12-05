using UnityEngine;

public class PlayerFeet : MonoBehaviour
{
    public PlayerMovement player;

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Void") && IsOnGround() == false)
        {
            player.Die("Chute dans le vide : restauration...");
        }
    }

    bool IsOnGround()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.08f);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Ground"))
                return true;
        }

        return false;
    }
}
