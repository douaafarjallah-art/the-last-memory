using TheLastMemory.Player;
using TheLastMemory.Puzzles;
using UnityEngine;
using UnityEngine.Events;

namespace TheLastMemory.Interaction
{
    /// <summary>Console / écran de scan : révèle temporairement les passages invisibles liés.</summary>
    public sealed class Scanner : Interactable
    {
        [SerializeField] private HiddenBridge[] bridges = new HiddenBridge[0];
        [SerializeField, Min(1f)] private float revealDuration = 8f;
        [SerializeField] private UnityEvent onScanned = new UnityEvent();

        public override void Interact(PlayerInteractor interactor)
        {
            foreach (HiddenBridge bridge in bridges)
            {
                bridge.Reveal(revealDuration);
            }

            onScanned.Invoke();
        }
    }
}
