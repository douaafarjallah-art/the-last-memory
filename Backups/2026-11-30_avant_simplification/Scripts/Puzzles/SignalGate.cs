using UnityEngine;
using UnityEngine.Events;

namespace TheLastMemory.Puzzles
{
    /// <summary>
    /// Ouvre ses portes quand TOUS ses signaux sont actifs. Pour créer un nouveau puzzle :
    /// une ou plusieurs sources ActivationSignal + un SignalGate + une GateDoor.
    /// </summary>
    public sealed class SignalGate : MonoBehaviour
    {
        [SerializeField] private ActivationSignal[] inputs = new ActivationSignal[0];
        [SerializeField] private GateDoor[] doors = new GateDoor[0];
        [Tooltip("Une fois ouvert, reste ouvert même si un signal retombe (ex. bloc retiré d'un pad).")]
        [SerializeField] private bool latch = true;
        [SerializeField] private UnityEvent onOpened = new UnityEvent();

        private bool open;
        private bool started;

        private void OnEnable()
        {
            foreach (ActivationSignal input in inputs)
            {
                input.Changed += OnInputChanged;
            }
        }

        private void OnDisable()
        {
            foreach (ActivationSignal input in inputs)
            {
                input.Changed -= OnInputChanged;
            }
        }

        // L'état initial (sauvegarde restaurée) s'applique sans animation ni message.
        private void Start()
        {
            started = true;
            Evaluate(true);
        }

        private void OnInputChanged(ActivationSignal _)
        {
            if (started)
            {
                Evaluate(false);
            }
        }

        private void Evaluate(bool instant)
        {
            bool allActive = inputs.Length > 0;
            foreach (ActivationSignal input in inputs)
            {
                allActive &= input.IsActive;
            }

            if (allActive == open || (latch && open))
            {
                return;
            }

            open = allActive;
            foreach (GateDoor door in doors)
            {
                door.SetOpen(open, instant);
            }

            if (open && !instant)
            {
                onOpened.Invoke();
            }
        }
    }
}
