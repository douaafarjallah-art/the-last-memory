using TheLastMemory.Level;
using UnityEngine;

namespace TheLastMemory.Puzzles
{
    /// <summary>Actif dès que l'indice donné a été lu.</summary>
    public sealed class ClueRequirement : ActivationSignal
    {
        [SerializeField] private ClueJournal journal;
        [SerializeField, Min(0)] private int clueId;

        private void OnEnable()
        {
            journal.Changed += Evaluate;
            Evaluate();
        }

        private void OnDisable()
        {
            journal.Changed -= Evaluate;
        }

        private void Evaluate()
        {
            SetSignal(journal.Has(clueId));
        }
    }
}
