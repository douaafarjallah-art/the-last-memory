using TheLastMemory.Player;
using UnityEngine;

namespace TheLastMemory.Interaction
{
    /// <summary>
    /// Objet activable avec E. Nécessite un Collider2D sur le layer « Interactable » pour être détecté.
    /// </summary>
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] private string prompt = "Interagir";

        /// <summary>Texte affiché après « [E] » quand Nova est à portée.</summary>
        public virtual string Prompt => prompt;

        public virtual bool CanInteract => isActiveAndEnabled;

        public abstract void Interact(PlayerInteractor interactor);
    }
}
