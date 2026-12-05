using UnityEngine;

// Chef d'orchestre du Level 3 :
// - compte les générateurs éteints (0 → 3),
// - ouvre la salle suivante après chaque générateur (un laser disparaît),
// - fait tomber le bouclier du noyau après le 3e générateur,
// - affiche le titre de l'étape et la courte réaction d'ECHO.
public class Level3Manager : MonoBehaviour
{
    public GameHUD hud;
    public DialogueBox dialogueBox;
    public CameraFollow cameraFollow;

    public GameObject laserRoom2;     // disparaît après GEN-1 (salle COMPRENDRE, à l'est)
    public GameObject laserRoom3;     // disparaît après GEN-2 (salle CHOISIR, en haut à gauche)
    public GameObject coreShield;     // disparaît après GEN-3 (accès au noyau)

    // Un titre, un sous-titre et un objectif pour chaque étape (index = nombre de générateurs éteints)
    public string[] titles;
    public string[] subtitles;
    public string[] objectives;

    // Ce qui est dit quand un générateur s'éteint
    public string[] afterNode1;
    public string[] afterNode2;
    public string[] afterNode3;

    public int nodesOff = 0;          // nombre de générateurs éteints

    void Start()
    {
        Invoke("ShowStep", 0.5f);
    }

    // Appelée par un générateur (ControlNode) quand il s'éteint
    public void NodeOff()
    {
        nodesOff = nodesOff + 1;
        hud.AddClue();
        cameraFollow.Shake();

        if (nodesOff == 1)
        {
            laserRoom2.SetActive(false);
            dialogueBox.Show(afterNode1);
        }
        else if (nodesOff == 2)
        {
            laserRoom3.SetActive(false);
            dialogueBox.Show(afterNode2);
        }
        else if (nodesOff == 3)
        {
            coreShield.SetActive(false);
            dialogueBox.Show(afterNode3);
        }

        ShowStep();
    }

    // Affiche le titre et l'objectif de l'étape actuelle
    void ShowStep()
    {
        hud.ShowZone(titles[nodesOff], subtitles[nodesOff], objectives[nodesOff]);
    }
}
