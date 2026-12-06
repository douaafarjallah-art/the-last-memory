using UnityEngine;
using UnityEngine.SceneManagement;
public class menu : MonoBehaviour
{
   public void Jouer()
    {
        SceneManager.LoadScene("Level2_LostWorld");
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
