using System;
using UnityEngine;

namespace TheLastMemory
{
    /// <summary>
    /// Source d'un état actif/inactif (pad occupé, séquence résolue, indice lu...).
    /// Les SignalGate écoutent ces signaux pour ouvrir portes et passages.
    /// </summary>
    public abstract class ActivationSignal : MonoBehaviour
    {
        public event Action<ActivationSignal> Changed;

        public bool IsActive { get; private set; }

        protected void SetSignal(bool active)
        {
            if (IsActive == active)
            {
                return;
            }

            IsActive = active;
            OnSignalChanged(active);
            Changed?.Invoke(this);
        }

        /// <summary>Retour visuel ou sonore propre à chaque signal.</summary>
        protected virtual void OnSignalChanged(bool active)
        {
        }
    }
}
