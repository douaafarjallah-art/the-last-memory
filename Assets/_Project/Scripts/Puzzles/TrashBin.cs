using UnityEngine;

// Corbeille : un bloc poussé dedans retourne à sa place de départ.
public class TrashBin : MonoBehaviour
{
    public GameHUD hud;
    public string message = "Bloc supprimé puis restauré";   // Level 3 : texte de la corbeille de purge

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Block"))
        {
            other.GetComponent<PushableBlock>().ResetPosition();
            hud.ShowMessage(message);
        }
    }
}
