using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastMemory
{
    /// <summary>
    /// Service persistant entre les scènes : fragments de mémoire, niveau courant, checkpoint, indices.
    /// Créé à la demande (GetOrCreate) pour qu'un niveau puisse être lancé seul dans l'éditeur.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public const int TotalFragments = 3;

        private ProgressData progress;

        public static GameManager Instance { get; private set; }

        /// <summary>Nombre de fragments possédés (déclenché à chaque changement).</summary>
        public event Action<int> FragmentsChanged;

        public int Fragments => progress.fragments;
        public LevelId CurrentLevel => (LevelId)progress.level;
        public string CheckpointId => progress.checkpointId;
        public IReadOnlyList<int> Clues => progress.clues;

        public static GameManager GetOrCreate()
        {
            if (Instance == null)
            {
                new GameObject(nameof(GameManager)).AddComponent<GameManager>();
            }

            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            progress = SaveSystem.Load();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Prépare la progression pour un niveau. Si on arrive d'un autre niveau (ou si on rejoue un
        /// niveau terminé), on repart de son état initial : fragments des niveaux précédents, sans
        /// checkpoint ni indice. Sinon la partie en cours est reprise.
        /// </summary>
        public void BeginLevel(LevelId level, int fragmentsOwnedBefore)
        {
            if (progress.level != (int)level)
            {
                progress.level = (int)level;
                progress.checkpointId = string.Empty;
                progress.clues.Clear();
                progress.fragments = fragmentsOwnedBefore;
            }

            progress.fragments = Mathf.Clamp(Mathf.Max(progress.fragments, fragmentsOwnedBefore), 0, TotalFragments);
            Save();
            FragmentsChanged?.Invoke(progress.fragments);
        }

        public void SetCheckpoint(string checkpointId)
        {
            progress.checkpointId = checkpointId ?? string.Empty;
            Save();
        }

        public void AddClue(int clueId)
        {
            if (progress.clues.Contains(clueId))
            {
                return;
            }

            progress.clues.Add(clueId);
            Save();
        }

        public void CollectFragment()
        {
            progress.fragments = Mathf.Min(TotalFragments, progress.fragments + 1);
            Save();
            FragmentsChanged?.Invoke(progress.fragments);
        }

        /// <summary>Le niveau est terminé : la sauvegarde pointe vers le suivant.</summary>
        public void CompleteLevel(LevelId nextLevel)
        {
            progress.level = (int)nextLevel;
            progress.checkpointId = string.Empty;
            progress.clues.Clear();
            Save();
        }

        private void Save()
        {
            SaveSystem.Save(progress);
        }
    }
}
