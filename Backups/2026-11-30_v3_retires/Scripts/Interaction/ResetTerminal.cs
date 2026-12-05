using UnityEngine;
using UnityEngine.Events;

// Bouton rouge : avec E, tous les blocs retournent à leur position de départ.
public class ResetTerminal : Interactable
{
    public PushBlock[] blocks;   // les blocs à remettre en place
    public UnityEvent onReset;   // actions réglées dans l'Inspector (message)

    public override void Interact()
    {
        foreach (PushBlock block in blocks)
        {
            block.ResetToStart();
        }

        onReset.Invoke();
    }
}
