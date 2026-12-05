using TheLastMemory.Dialogue;
using TheLastMemory.Effects;
using TheLastMemory.Level;
using TheLastMemory.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.Interaction
{
    /// <summary>
    /// Fichier mémoire flottant : sa lecture affiche un log et enregistre un indice dans le journal.
    /// Il reste relisible ; une fois lu, il s'atténue.
    /// </summary>
    public sealed class MemoryDocument : Interactable
    {
        [SerializeField, Min(0)] private int clueId;
        [SerializeField] private DialogueData log;
        [SerializeField] private DialogueController dialogue;
        [SerializeField] private ClueJournal journal;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private GlitchEffect glitch;
        [SerializeField] private Light2D glow;
        [SerializeField] private Color readColor = new Color(0.65f, 0.7f, 0.95f, 0.75f);

        public override string Prompt => journal.Has(clueId) ? "Relire le fichier" : "Lire le fichier corrompu";

        private void OnEnable()
        {
            journal.Changed += RefreshVisual;
            RefreshVisual();
        }

        private void OnDisable()
        {
            journal.Changed -= RefreshVisual;
        }

        public override void Interact(PlayerInteractor interactor)
        {
            dialogue.Play(log, () => journal.Add(clueId));
        }

        private void RefreshVisual()
        {
            bool read = journal.Has(clueId);
            Color color = read ? readColor : Color.white;
            if (glitch != null)
            {
                glitch.SetBaseColor(color);
            }
            else
            {
                visual.color = color;
            }

            if (glow != null)
            {
                glow.intensity = read ? 0.3f : 0.9f;
            }
        }
    }
}
