using UnityEngine;
using UnityEngine.SceneManagement;

public class EcranFin : MonoBehaviour
{
    public GameObject ecranNoir;    
    public GameObject ecranFin;     
    public PlayerMovement joueur;

    void Start()
    {
        ecranNoir.SetActive(false);
        ecranFin.SetActive(false);
    }

    
    public void Afficher()
    {
        joueur.canMove = false;
        ecranNoir.SetActive(true);
        ecranFin.SetActive(true);
    }

    public void Rejouer()
    {
        SceneManager.LoadScene("menu");
    }

   
    public void Quitter()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
