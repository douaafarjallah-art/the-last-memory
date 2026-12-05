using UnityEngine;
using UnityEngine.Rendering.Universal;

// ÉPREUVE 1 : PENSER — « Le tableau de bord parfait ».
// 4 pads (A, B, C, D) au bout de 4 conduits. Nova pousse UN bloc isolant sur un pad.
// - Le bon conduit (B, le chaud) → GEN-1 s'éteint.
// - Le conduit conseillé par ECHO (C) → les lumières s'éteignent... et B brille dans le noir.
// - Les autres → rien ne change.
// Le bloc doit rester un petit moment sur le pad (holdTime) : passer dessus ne compte pas.
public class ConduitPuzzle : MonoBehaviour
{
    public Pad[] pads;                  // 0 = A, 1 = B, 2 = C, 3 = D
    public int goodPad = 1;             // B : le vrai conduit d'énergie
    public int echoPad = 2;             // C : celui qu'ECHO conseille
    public float holdTime = 0.7f;       // temps sur le pad avant que ça compte

    public ControlNode node;            // GEN-1
    public Level3Manager manager;
    public DialogueBox dialogueBox;
    public GameHUD hud;
    public CameraFollow cameraFollow;

    public Light2D globalLight;         // lumière générale
    public Light2D hotGlow;             // lumière orange du conduit B
    public GameObject dashboardLie;     // tableau de bord d'ECHO (faux)
    public GameObject dashboardTruth;   // ce qu'il cachait (caché au début)

    public string[] echoDarkLines;      // ECHO, quand Nova bloque C

    private bool solved = false;
    private bool lightsCut = false;
    private float normalLight;
    private int lastPad = -1;           // pad pressé à l'image précédente
    private float timer = 0f;
    private bool done = false;          // ce pad a déjà été traité

    void Start()
    {
        normalLight = globalLight.intensity;
        dashboardTruth.SetActive(false);
    }

    void Update()
    {
        if (solved)
            return;

        // 1) Quel pad est pressé ? (-1 = aucun)
        int pressed = -1;
        for (int i = 0; i < pads.Length; i++)
        {
            if (pads[i].isPressed)
                pressed = i;
        }

        // 2) Le même pad depuis un moment ?
        if (pressed != lastPad)
        {
            lastPad = pressed;
            timer = 0f;
            done = false;
        }
        if (pressed == -1 || done)
            return;

        timer = timer + Time.deltaTime;
        if (timer < holdTime)
            return;
        done = true;

        // 3) Résultat
        if (pressed == goodPad)
        {
            solved = true;
            globalLight.intensity = normalLight;     // la lumière revient
            hotGlow.intensity = 0f;
            dashboardLie.SetActive(false);           // le masque d'ECHO tombe
            dashboardTruth.SetActive(true);
            node.SwitchOff();
        }
        else if (pressed == echoPad)
        {
            hud.ShowMessage("Conduit C bloqué : c'était l'éclairage !");
            cameraFollow.Shake();
            if (lightsCut == false)
            {
                lightsCut = true;
                globalLight.intensity = 0.15f;       // noir
                hotGlow.intensity = 2.5f;            // le vrai conduit brille
                manager.blindTrust = manager.blindTrust + 1;
                dialogueBox.Show(echoDarkLines);
            }
        }
        else
        {
            hud.ShowMessage("Conduit vide : rien ne change");
        }
    }
}
