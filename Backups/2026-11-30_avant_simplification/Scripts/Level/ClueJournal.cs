using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastMemory.Level
{
    /// <summary>Indices (fichiers mémoire) déjà lus dans le niveau ; persistés via le GameManager.</summary>
    public sealed class ClueJournal : MonoBehaviour
    {
        [SerializeField, Min(1)] private int totalClues = 3;

        private readonly HashSet<int> clues = new HashSet<int>();

        public event Action Changed;

        public int Count => clues.Count;
        public int Total => totalClues;

        public bool Has(int clueId) => clues.Contains(clueId);

        /// <summary>Retourne true si l'indice est nouveau.</summary>
        public bool Add(int clueId)
        {
            if (!clues.Add(clueId))
            {
                return false;
            }

            GameManager.GetOrCreate().AddClue(clueId);
            Changed?.Invoke();
            return true;
        }

        public void Restore(IEnumerable<int> savedClues)
        {
            foreach (int clueId in savedClues)
            {
                clues.Add(clueId);
            }

            Changed?.Invoke();
        }
    }
}
