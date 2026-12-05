using UnityEngine;
using UnityEngine.Events;

// Écran de scan : avec E, il fait apparaître les ponts invisibles pendant quelques secondes.
public class Scanner : Interactable
{
    public HiddenBridge[] bridges;      // les ponts à révéler
    public float revealDuration = 8f;   // durée pendant laquelle les ponts sont visibles
    public UnityEvent onScanned;        // actions réglées dans l'Inspector (message)

    public override void Interact()
    {
        foreach (HiddenBridge bridge in bridges)
        {
            bridge.Reveal(revealDuration);
        }

        onScanned.Invoke();
    }
}
