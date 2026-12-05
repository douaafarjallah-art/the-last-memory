using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Les 3 états possibles d'un terminal
public enum SwitchState
{
    Idle,     // au repos
    Correct,  // activé dans le bon ordre (cyan)
    Wrong     // erreur (rouge)
}

// Un terminal (A, B, C ou D) de la séquence de la zone C.
// Il hérite d'Interactable : Nova l'active avec la touche E.
public class SequenceSwitch : Interactable
{
    public SwitchSequence sequence;   // le script qui vérifie l'ordre
    public string label = "A";        // lettre du terminal
    public SpriteRenderer visual;     // l'image du terminal
    public Light2D glow;              // sa lumière
    public PulseEffect idlePulse;     // clignotement doux au repos
    public TMP_Text labelText;        // la lettre affichée au-dessus
    public Color idleColor = new Color(0.8f, 0.8f, 1f, 1f);
    public Color correctColor = new Color(0.4f, 1f, 1f, 1f);
    public Color wrongColor = new Color(1f, 0.3f, 0.35f, 1f);

    SwitchState state = SwitchState.Idle;

    void Start()
    {
        prompt = "Activer le terminal " + label;
        labelText.text = label;
        SetState(SwitchState.Idle);
    }

    // On peut l'utiliser seulement s'il est au repos et si la séquence n'est pas déjà réussie
    public override bool CanInteract()
    {
        return state == SwitchState.Idle && !sequence.isActive;
    }

    public override void Interact()
    {
        sequence.Press(this);
    }

    // Change la couleur du terminal selon son état
    public void SetState(SwitchState newState)
    {
        state = newState;

        Color color;
        if (newState == SwitchState.Correct)
        {
            color = correctColor;
        }
        else if (newState == SwitchState.Wrong)
        {
            color = wrongColor;
        }
        else
        {
            color = idleColor;
        }

        visual.color = color;
        labelText.color = color;
        glow.color = color;

        // Au repos, la lumière pulse ; sinon elle reste allumée fort
        idlePulse.enabled = newState == SwitchState.Idle;
        if (newState != SwitchState.Idle)
        {
            glow.intensity = 1.2f;
        }
    }
}
