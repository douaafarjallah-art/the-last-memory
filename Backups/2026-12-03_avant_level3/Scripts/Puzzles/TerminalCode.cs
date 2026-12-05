using UnityEngine;

// Vérifie que les terminaux sont activés dans le bon ordre.
// Bon ordre complet : le pare-feu laser disparaît. Erreur : tout devient rouge et on recommence.
public class TerminalCode : MonoBehaviour
{
    public string correctCode = "CADB";   // le bon ordre (trouvé grâce aux 3 fichiers)
    public Terminal[] terminals;          // les 4 terminaux
    public GameObject laserGate;          // le pare-feu à désactiver
    public GameHUD hud;
    public CameraFollow cameraFollow;

    private string entered = "";          // lettres déjà tapées
    private bool solved = false;

    // Appelée par un terminal quand Nova appuie sur E
    public void Press(Terminal terminal)
    {
        if (solved)
            return;

        entered = entered + terminal.letter;

        if (correctCode.StartsWith(entered))
        {
            // Bon début de code
            terminal.SetColor(Color.cyan);

            if (entered == correctCode)
            {
                solved = true;
                laserGate.SetActive(false);
                hud.ShowMessage("Séquence validée : pare-feu désactivé");
                cameraFollow.Shake();
            }
        }
        else
        {
            // Erreur : tous les terminaux en rouge, puis on recommence
            for (int i = 0; i < terminals.Length; i++)
            {
                terminals[i].SetColor(Color.red);
            }

            entered = "";
            hud.ShowMessage("SÉQUENCE INVALIDE : réinitialisation");
            cameraFollow.Shake();
            Invoke("ResetColors", 0.8f);
        }
    }

    void ResetColors()
    {
        for (int i = 0; i < terminals.Length; i++)
        {
            terminals[i].SetColor(new Color(0.8f, 0.8f, 1f, 1f));
        }
    }
}
