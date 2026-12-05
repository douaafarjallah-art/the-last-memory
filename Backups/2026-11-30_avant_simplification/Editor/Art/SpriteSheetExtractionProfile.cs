using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastMemory.EditorTools
{
    /// <summary>Position du pivot d'un sprite extrait.</summary>
    public enum SpritePivotMode
    {
        Center,
        BottomCenter
    }

    /// <summary>
    /// Configuration de découpe d'une planche : suppression du fond uni,
    /// détection des composants connexes puis export d'un PNG par sprite.
    /// </summary>
    [CreateAssetMenu(fileName = "SpriteSheetExtractionProfile", menuName = "The Last Memory/Editor/Sprite Sheet Extraction Profile")]
    public sealed class SpriteSheetExtractionProfile : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private string name;
            [SerializeField] private SpritePivotMode pivot = SpritePivotMode.BottomCenter;

            public Entry(string name, SpritePivotMode pivot)
            {
                this.name = name;
                this.pivot = pivot;
            }

            public string Name => name;
            public SpritePivotMode Pivot => pivot;
        }

        [Header("Source")]
        [SerializeField] private Texture2D sourceTexture;

        [Header("Sortie")]
        [SerializeField] private string outputFolder = "Assets/_Project/Art/Sprites";
        [SerializeField] private string filePrefix = string.Empty;

        [Header("Suppression du fond")]
        [Tooltip("Écart max (par canal, 0-255) avec la couleur du coin pour être considéré comme fond.")]
        [SerializeField, Range(0, 128)] private int backgroundTolerance = 40;
        [Tooltip("Écart max pour retirer le liseré clair autour des objets (anti-aliasing JPEG).")]
        [SerializeField, Range(0, 160)] private int fringeTolerance = 70;
        [SerializeField, Range(0, 4)] private int fringePasses = 1;
        [Tooltip("Zones de fond enfermées dans un objet retirées si leur aire (px) dépasse ce seuil. 0 = désactivé.")]
        [SerializeField, Min(0)] private int minHoleArea = 600;
        [Tooltip("Tolérance stricte pour les zones enfermées : seul le blanc quasi pur est retiré (préserve les reflets clairs).")]
        [SerializeField, Range(0, 64)] private int holeTolerance = 8;

        [Header("Regroupement")]
        [Tooltip("Distance (px) sous laquelle deux morceaux appartiennent au même objet (particules, ombre...).")]
        [SerializeField, Min(0)] private int mergeGap = 24;
        [Tooltip("Hauteur minimale d'un objet ; plus petit = étiquette de texte ou bruit, ignoré.")]
        [SerializeField, Min(1)] private int minGroupHeight = 20;
        [SerializeField, Min(1)] private int minGroupPixels = 40;
        [Tooltip("Morceaux plus petits ignorés avant regroupement (poussières de compression).")]
        [SerializeField, Min(1)] private int minComponentPixels = 12;
        [Tooltip("Écart vertical (px) entre centres pour changer de rangée.")]
        [SerializeField, Min(1)] private int rowTolerance = 80;
        [SerializeField, Min(0)] private int padding = 2;
        [Tooltip("Toutes les images ont la même taille (animations sans tremblement), pieds alignés en bas.")]
        [SerializeField] private bool uniformCellSize;

        [Header("Noms, dans l'ordre de lecture (gauche → droite, haut → bas)")]
        [SerializeField] private List<Entry> entries = new List<Entry>();

        public Texture2D SourceTexture => sourceTexture;
        public string OutputFolder => outputFolder;
        public string FilePrefix => filePrefix;
        public int BackgroundTolerance => backgroundTolerance;
        public int FringeTolerance => fringeTolerance;
        public int FringePasses => fringePasses;
        public int MinHoleArea => minHoleArea;
        public int HoleTolerance => holeTolerance;
        public int MergeGap => mergeGap;
        public int MinGroupHeight => minGroupHeight;
        public int MinGroupPixels => minGroupPixels;
        public int MinComponentPixels => minComponentPixels;
        public int RowTolerance => rowTolerance;
        public int Padding => padding;
        public bool UniformCellSize => uniformCellSize;
        public IReadOnlyList<Entry> Entries => entries;

        /// <summary>Initialise un profil créé par code (outil de setup).</summary>
        public void Configure(Texture2D source, string folder, string prefix, int mergeDistance,
            int minHeight, bool uniformCells, IEnumerable<Entry> orderedEntries)
        {
            sourceTexture = source;
            outputFolder = folder;
            filePrefix = prefix;
            mergeGap = mergeDistance;
            minGroupHeight = minHeight;
            uniformCellSize = uniformCells;
            entries = new List<Entry>(orderedEntries);
        }
    }
}
