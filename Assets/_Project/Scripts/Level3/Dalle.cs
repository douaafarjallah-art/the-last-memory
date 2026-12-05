using UnityEngine;

// Une dalle-réponse devant un générateur
public class Dalle : MonoBehaviour
{
    public Generateur generateur;   // le générateur de cette dalle
    public bool bonneReponse;       // coché = c'est la bonne réponse

    // si le joueur marche sur la dalle
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            generateur.Repondre(bonneReponse);
        }
    }
}
