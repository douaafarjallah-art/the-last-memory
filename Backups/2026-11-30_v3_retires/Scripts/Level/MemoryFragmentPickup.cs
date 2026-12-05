using UnityEngine;

// Le fragment de mémoire sur son socle. Le récupérer (E) lance la fin du niveau.
public class MemoryFragmentPickup : Interactable
{
    public LevelEndSequence ending;     // la séquence de fin
    public GameObject fragmentVisual;   // le cristal (caché une fois récupéré)

    bool collected;

    public override bool CanInteract()
    {
        return !collected;
    }

    public override void Interact()
    {
        collected = true;
        fragmentVisual.SetActive(false);
        ending.Play();
    }
}
