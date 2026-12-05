using TheLastMemory.Interaction;
using TheLastMemory.Player;
using UnityEngine;

namespace TheLastMemory.Level
{
    /// <summary>Le fragment de mémoire posé sur son socle. Le récupérer déclenche la fin du niveau.</summary>
    public sealed class MemoryFragmentPickup : Interactable
    {
        [SerializeField] private LevelEndSequence ending;
        [SerializeField] private GameObject fragmentVisual;

        private bool collected;

        public override bool CanInteract => base.CanInteract && !collected;

        public override void Interact(PlayerInteractor interactor)
        {
            collected = true;
            fragmentVisual.SetActive(false);
            ending.Play();
        }
    }
}
