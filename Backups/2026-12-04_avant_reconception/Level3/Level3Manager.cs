using UnityEngine;

// Chef d'orchestre du Level 3 :
// - compte les générateurs éteints (0 → 3),
// - ouvre la zone suivante après chaque générateur,
// - affiche le titre de zone, l'objectif et la réaction d'ECHO,
// - compte combien de fois Nova a obéi à ECHO sans vérifier (blindTrust).
public class Level3Manager : MonoBehaviour
{
    public GameHUD hud;
    public DialogueBox dialogueBox;
    public CameraFollow cameraFollow;

    public GameObject eastLaser;      // disparaît après GEN-1 (ouvre la salle des souvenirs)
    public GameObject choiceZone;     // apparaît après GEN-2 (pad ECHO, drones, GEN-3)
    public GameObject coreShield;     // disparaît après GEN-3 (accès à ECHO)
    public GameObject garden;         // jardin parfait d'ECHO : disparaît après GEN-3 (c'était un hologramme)
    public GameObject eliasMessage;   // message du Dr Nour : apparaît après GEN-3

    // Un titre, un sous-titre et un objectif pour chaque étape (index = nombre de générateurs éteints)
    public string[] titles;
    public string[] subtitles;
    public string[] objectives;

    // Ce que dit ECHO quand un générateur s'éteint
    public string[] echoAfterNode1;
    public string[] echoAfterNode2;
    public string[] echoAfterNode3;

    public int nodesOff = 0;          // nombre de générateurs éteints
    public int blindTrust = 0;        // nombre de fois où Nova a suivi ECHO sans vérifier

    void Start()
    {
        choiceZone.SetActive(false);
        eliasMessage.SetActive(false);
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
            eastLaser.SetActive(false);
            dialogueBox.Show(echoAfterNode1);
        }
        else if (nodesOff == 2)
        {
            choiceZone.SetActive(true);
            dialogueBox.Show(echoAfterNode2);
        }
        else if (nodesOff == 3)
        {
            coreShield.SetActive(false);
            garden.SetActive(false);
            eliasMessage.SetActive(true);
            dialogueBox.Show(echoAfterNode3);
        }

        ShowStep();
    }

    // Affiche le titre et l'objectif de l'étape actuelle
    void ShowStep()
    {
        hud.ShowZone(titles[nodesOff], subtitles[nodesOff], objectives[nodesOff]);
    }
}
