using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace TheLastMemory.Puzzles
{
    /// <summary>
    /// Terminaux à activer dans un ordre précis. Une erreur allume tout en rouge et remet la séquence à zéro.
    /// Actif une fois la séquence complète.
    /// </summary>
    public sealed class SwitchSequence : ActivationSignal
    {
        [Tooltip("Ordre correct ; chaque terminal de la séquence doit y figurer une seule fois.")]
        [SerializeField] private SequenceSwitch[] correctOrder = new SequenceSwitch[0];
        [SerializeField, Min(0.1f)] private float errorDisplayTime = 0.8f;
        [SerializeField] private UnityEvent onProgress = new UnityEvent();
        [SerializeField] private UnityEvent onError = new UnityEvent();

        private int progress;
        private bool showingError;

        public bool IsSolved => IsActive;

        public void Press(SequenceSwitch pressed)
        {
            if (IsSolved || showingError)
            {
                return;
            }

            if (correctOrder[progress] != pressed)
            {
                StartCoroutine(ShowError());
                return;
            }

            pressed.SetState(SwitchState.Correct);
            progress++;
            onProgress.Invoke();
            if (progress == correctOrder.Length)
            {
                SetSignal(true);
            }
        }

        private IEnumerator ShowError()
        {
            showingError = true;
            onError.Invoke();
            SetAll(SwitchState.Wrong);
            yield return new WaitForSeconds(errorDisplayTime);
            SetAll(SwitchState.Idle);
            progress = 0;
            showingError = false;
        }

        private void SetAll(SwitchState state)
        {
            foreach (SequenceSwitch sequenceSwitch in correctOrder)
            {
                sequenceSwitch.SetState(state);
            }
        }
    }
}
