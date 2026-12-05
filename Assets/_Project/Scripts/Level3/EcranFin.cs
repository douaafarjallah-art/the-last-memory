using UnityEngine;
using UnityEngine.SceneManagement;

// L'écran de fin avec les boutons Rejouer et Quitter
public class EcranFin : MonoBehaviour
{
    public GameObject ecranNoir;    // l'image noire
    public GameObject ecranFin;     // le titre, le message et les boutons
    public PlayerMovement joueur;

    void Start()
    {
        ecranNoir.SetActive(false);
        ecranFin.SetActive(false);
    }

    // appelée par le bouclier à la fin du dialogue
    public void Afficher()
    {
        joueur.canMove = false;
        ecranNoir.SetActive(true);
        ecranFin.SetActive(true);
    }

    // bouton REJOUER
    public void Rejouer()
    {
        SceneManager.LoadScene("Level3_FinalTruth");
    }

    // bouton QUITTER
    public void Quitter()
    {
        Application.Quit();
    }
}
