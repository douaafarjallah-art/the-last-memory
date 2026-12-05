using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Vérifie que les terminaux sont activés dans le bon ordre (C, A, D, B).
// En cas d'erreur, tout devient rouge et on recommence depuis le début.
// Quand la séquence est complète, isActive passe à true (le SignalGate ouvre le pare-feu).
public class SwitchSequence : ActivationSignal
{
    public SequenceSwitch[] correctOrder;  // les terminaux dans le bon ordre
    public float errorDisplayTime = 0.8f;  // durée du rouge après une erreur
    public UnityEvent onProgress;          // actions quand un terminal est bon
    public UnityEvent onError;             // actions en cas d'erreur (message + tremblement)

    int progress;        // nombre de terminaux déjà activés correctement
    bool showingError;   // true pendant l'affichage de l'erreur

    // Appelé par un terminal quand Nova l'active
    public void Press(SequenceSwitch pressed)
    {
        if (isActive || showingError)
        {
            return;
        }

        if (pressed == correctOrder[progress])
        {
            // Bon terminal
            pressed.SetState(SwitchState.Correct);
            progress = progress + 1;
            onProgress.Invoke();

            if (progress == correctOrder.Length)
            {
                isActive = true; // séquence réussie
            }
        }
        else
        {
            // Mauvais terminal
            StartCoroutine(ShowError());
        }
    }

    IEnumerator ShowError()
    {
        showingError = true;
        onError.Invoke();

        // Tous les terminaux en rouge...
        foreach (SequenceSwitch terminal in correctOrder)
        {
            terminal.SetState(SwitchState.Wrong);
        }

        yield return new WaitForSeconds(errorDisplayTime);

        // ... puis retour au repos et on recommence
        foreach (SequenceSwitch terminal in correctOrder)
        {
            terminal.SetState(SwitchState.Idle);
        }

        progress = 0;
        showingError = false;
    }
}
