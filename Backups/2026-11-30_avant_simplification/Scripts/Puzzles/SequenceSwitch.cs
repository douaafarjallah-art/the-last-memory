using TheLastMemory.Effects;
using TheLastMemory.Interaction;
using TheLastMemory.Player;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.Puzzles
{
    public enum SwitchState
    {
        Idle,
        Correct,
        Wrong
    }

    /// <summary>Terminal d'une séquence : bon ordre = cyan, erreur = rouge.</summary>
    public sealed class SequenceSwitch : Interactable
    {
        [SerializeField] private SwitchSequence sequence;
        [SerializeField] private string label = "A";
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Light2D glow;
        [SerializeField] private PulseEffect idlePulse;
        [SerializeField] private TMP_Text labelText;
        [SerializeField] private Color idleColor = new Color(0.8f, 0.8f, 1f, 1f);
        [SerializeField] private Color correctColor = new Color(0.4f, 1f, 1f, 1f);
        [SerializeField] private Color wrongColor = new Color(1f, 0.3f, 0.35f, 1f);

        private SwitchState state = SwitchState.Idle;
        private string prompt;

        public string Label => label;
        public override string Prompt => prompt;
        public override bool CanInteract => base.CanInteract && state == SwitchState.Idle && !sequence.IsSolved;

        private void Awake()
        {
            prompt = "Activer le terminal " + label;
            if (labelText != null)
            {
                labelText.text = label;
            }

            SetState(SwitchState.Idle);
        }

        public override void Interact(PlayerInteractor interactor)
        {
            sequence.Press(this);
        }

        public void SetState(SwitchState newState)
        {
            state = newState;
            Color color = newState == SwitchState.Correct ? correctColor : newState == SwitchState.Wrong ? wrongColor : idleColor;
            visual.color = color;
            if (labelText != null)
            {
                labelText.color = color;
            }

            if (glow != null)
            {
                glow.color = color;
            }

            // Au repos, le terminal clignote doucement pour attirer l'attention.
            if (idlePulse != null)
            {
                idlePulse.enabled = newState == SwitchState.Idle;
                if (!idlePulse.enabled && glow != null)
                {
                    glow.intensity = 1.2f;
                }
            }
        }
    }
}
