using UnityEngine;

public class Dalle : MonoBehaviour
{
    public Generateur generateur;   
    public bool bonneReponse;       

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            generateur.Repondre(bonneReponse);
        }
    }
}
