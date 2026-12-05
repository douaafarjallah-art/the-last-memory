using UnityEngine;
using UnityEngine.InputSystem;

// ÉPREUVE 2 : COMPRENDRE — « La nuit où Nova a oublié ».
// Terminal "Restaurer" : avec E, on vérifie la frise.
// Choix des socles : 0 = [EFFACÉ], 1 = A, 2 = B, 3 = C, 4 = D, 5 = E, 6 = F.
// Bonne frise : A, D, B, E, C  et  F sur le socle SOUVENIR IMPLANTÉ.
public class TimelinePuzzle : MonoBehaviour
{
    public ChoiceTerminal[] slots;                  // 5 socles de la frise + le socle IMPLANTÉ (le dernier)
    public int[] solution = { 1, 4, 2, 5, 3, 6 };   // A, D, B, E, C, puis F

    public ControlNode node;                        // GEN-2
    public GameHUD hud;
    public PlayerMovement player;
    public DialogueBox dialogueBox;
    public CameraFollow cameraFollow;
    public string[] wrongLines;                     // ECHO, quand l'histoire est fausse

    private bool playerNear = false;
    private bool solved = false;
    private int errors = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && solved == false)
        {
            playerNear = true;
            hud.ShowPrompt("Restaurer cette version de mon histoire");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
            hud.HidePrompt();
        }
    }

    void Update()
    {
        if (playerNear && solved == false && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Check();
        }
    }

    void Check()
    {
        // 1) Un socle vide ?
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].value == 0)
            {
                hud.ShowMessage("Il reste des souvenirs effacés : remplis tous les socles");
                return;
            }
        }

        // 2) Le même souvenir à deux endroits ?
        for (int i = 0; i < slots.Length; i++)
        {
            for (int j = i + 1; j < slots.Length; j++)
            {
                if (slots[i].value == slots[j].value)
                {
                    hud.ShowMessage("Un souvenir ne peut pas exister deux fois");
                    return;
                }
            }
        }

        // 3) Combien de souvenirs sont à leur place ?
        int good = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].value == solution[i])
                good = good + 1;
        }

        if (good == slots.Length)
        {
            solved = true;
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].locked = true;
                slots[i].valueText.color = new Color(1f, 0.85f, 0.5f);   // souvenirs vrais : chauds
            }
            // Le faux souvenir se brise
            ChoiceTerminal fake = slots[slots.Length - 1];
            fake.valueText.text = "F\nSUPPRIMÉ";
            fake.valueText.color = Color.red;
            hud.HidePrompt();
            node.SwitchOff();
            return;
        }

        // 4) Erreur : ECHO se moque, puis (à partir de la 2e erreur) on donne le nombre de bonnes places
        errors = errors + 1;
        cameraFollow.Shake();
        if (errors == 1)
        {
            hud.ShowMessage("Incohérence détectée");
            dialogueBox.Show(wrongLines);
        }
        else
        {
            hud.ShowMessage("Analyse : " + good + " souvenir(s) sur 6 à leur place");
        }
    }
}
