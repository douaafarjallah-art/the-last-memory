using System.Collections.Generic;
using UnityEngine;

// La liste des indices (fichiers mémoire) déjà lus dans le niveau.
public class ClueJournal : MonoBehaviour
{
    public int totalClues = 3;                  // nombre d'indices dans le niveau
    public List<int> clues = new List<int>();   // numéros des indices lus

    public bool Has(int clueId)
    {
        return clues.Contains(clueId);
    }

    // Ajoute un indice (s'il n'est pas déjà dans la liste) et le sauvegarde
    public void Add(int clueId)
    {
        if (!clues.Contains(clueId))
        {
            clues.Add(clueId);
            GameManager.Instance.AddClue(clueId);
        }
    }

    // Recharge les indices de la sauvegarde au début du niveau
    public void Restore(List<int> savedClues)
    {
        foreach (int clueId in savedClues)
        {
            if (!clues.Contains(clueId))
            {
                clues.Add(clueId);
            }
        }
    }
}
