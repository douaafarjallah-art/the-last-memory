using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// ÉPREUVE 3 : CHOISIR — « La nuit la plus froide ».
// 5 consoles règlent l'énergie (0 à 5) de 5 secteurs. Il n'y a que 10 unités.
// Terminal "Simuler la nuit" : avec E, on teste les règles dans l'ordre
// et on montre la conséquence humaine de la première règle non respectée.
// Seule bonne réponse : Calcul ECHO 0, Hôpital 3, Pompes 2, Serres 2, Habitations 3.
public class EnergyPuzzle : MonoBehaviour
{
    public ChoiceTerminal echoCompute;  // calcul d'ECHO
    public ChoiceTerminal hospital;
    public ChoiceTerminal pumps;
    public ChoiceTerminal greenhouses;
    public ChoiceTerminal homes;
    public int maxEnergy = 10;

    public TMP_Text screenText;         // grand écran : total et performance
    public ControlNode node;            // GEN-3
    public GameHUD hud;
    public PlayerMovement player;
    public DialogueBox dialogueBox;
    public CameraFollow cameraFollow;
    public string[] hintLines;          // indice, à partir du 2e échec

    private bool playerNear = false;
    private bool solved = false;
    private int errors = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && solved == false)
        {
            playerNear = true;
            hud.ShowPrompt("Simuler la nuit");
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
        int c = echoCompute.value;
        int h = hospital.value;
        int p = pumps.value;
        int s = greenhouses.value;
        int m = homes.value;

        // Le grand écran se met à jour en direct
        int total = c + h + p + s + m;
        int performance = 50 + c * 10;          // ECHO ne mesure que sa propre puissance de calcul
        screenText.text = "ÉNERGIE : " + total + " / " + maxEnergy + "\nPERFORMANCE ECHO : " + performance + " %";

        if (playerNear && solved == false && player.canMove && dialogueBox.JustClosed() == false
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Simulate(total, h, p, s, m);
        }
    }

    void Simulate(int total, int h, int p, int s, int m)
    {
        // On cherche la PREMIÈRE règle non respectée
        string problem = "";
        if (total > maxEnergy)
            problem = "SIMULATION : Surcharge. Il n'y a que " + maxEnergy + " unités cette nuit.";
        else if (h + p > 5)
            problem = "SIMULATION : 23h40. Le câble A saute. L'hôpital et les pompes sont dans le noir.";
        else if (s + m > 5)
            problem = "SIMULATION : 23h40. Le câble B saute. Les serres et les habitations sont dans le noir.";
        else if (h < 3)
            problem = "SIMULATION : 2h14. Les respirateurs s'arrêtent. 8 patients en danger.";
        else if (m < 3)
            problem = "SIMULATION : 4h00. Il fait -15 °C dans les habitations.";
        else if (s < 2)
            problem = "SIMULATION : 5h00. Les serres gèlent. La récolte est perdue.";
        else if (s + m > p * 3)
            problem = "SIMULATION : 3h30. Les pompes ne suivent plus. Serres et habitations sans eau.";

        if (problem == "")
        {
            // Toutes les règles humaines sont respectées
            solved = true;
            echoCompute.locked = true;
            hospital.locked = true;
            pumps.locked = true;
            greenhouses.locked = true;
            homes.locked = true;
            hud.HidePrompt();
            node.SwitchOff();
            return;
        }

        errors = errors + 1;
        cameraFollow.Shake();
        hud.ShowMessage("Simulation : échec");
        if (errors < 2)
        {
            dialogueBox.Show(new string[] { problem });
        }
        else
        {
            string[] lines = new string[1 + hintLines.Length];
            lines[0] = problem;
            for (int i = 0; i < hintLines.Length; i++)
                lines[i + 1] = hintLines[i];
            dialogueBox.Show(lines);
        }
    }
}
