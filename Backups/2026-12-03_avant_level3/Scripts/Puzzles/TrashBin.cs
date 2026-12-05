using UnityEngine;

// Corbeille : un bloc poussé dedans retourne à sa place de départ.
public class TrashBin : MonoBehaviour
{
    public GameHUD hud;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Block"))
        {
            other.GetComponent<PushableBlock>().ResetPosition();
            hud.ShowMessage("Bloc supprimé puis restauré");
        }
    }
}
