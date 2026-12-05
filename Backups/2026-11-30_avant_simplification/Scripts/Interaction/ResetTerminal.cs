using TheLastMemory.Player;
using TheLastMemory.Puzzles;
using UnityEngine;
using UnityEngine.Events;

namespace TheLastMemory.Interaction
{
    /// <summary>Bouton de réinitialisation : renvoie tous les blocs liés à leur position d'origine.</summary>
    public sealed class ResetTerminal : Interactable
    {
        [SerializeField] private PushBlock[] blocks = new PushBlock[0];
        [SerializeField] private UnityEvent onReset = new UnityEvent();

        public override void Interact(PlayerInteractor interactor)
        {
            foreach (PushBlock block in blocks)
            {
                block.ResetToStart();
            }

            onReset.Invoke();
        }
    }
}
