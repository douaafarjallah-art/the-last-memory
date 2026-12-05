using System;
using System.Collections.Generic;
using TheLastMemory.Characters;
using TheLastMemory.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastMemory.Player
{
    /// <summary>
    /// Repère l'objet interactif le plus proche et l'active avec E.
    /// Joue la pose « Interact » et affiche le panneau holographique au-dessus de Nova.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private InputActionReference interactAction;
        [SerializeField, Min(0.2f)] private float radius = 1.15f;
        [SerializeField] private LayerMask interactableMask = 1 << PhysicsLayers.Interactable;
        [SerializeField] private CharacterSpriteAnimator spriteAnimator;
        [SerializeField] private SpriteRenderer interactionPanel;
        [SerializeField, Min(0.1f)] private float panelDuration = 0.7f;

        private readonly List<Collider2D> hits = new List<Collider2D>(8);
        private ContactFilter2D filter;
        private PlayerController controller;
        private Interactable focused;
        private float panelHideTime;

        /// <summary>Nouvel objet ciblé (null = rien à portée).</summary>
        public event Action<Interactable> FocusChanged;

        /// <summary>Bloque les interactions (dialogue ouvert, cinématique).</summary>
        public bool Blocked { get; set; }

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(interactableMask);
            if (interactionPanel != null)
            {
                interactionPanel.enabled = false;
            }
        }

        private void OnEnable()
        {
            if (interactAction != null)
            {
                interactAction.action.Enable();
            }
        }

        private void Update()
        {
            Interactable best = Blocked || !controller.InputEnabled ? null : FindNearest();
            if (best != focused)
            {
                focused = best;
                FocusChanged?.Invoke(focused);
            }

            if (focused != null && interactAction != null && interactAction.action.WasPressedThisFrame())
            {
                Interact(focused);
            }

            if (interactionPanel != null && interactionPanel.enabled && Time.time >= panelHideTime)
            {
                interactionPanel.enabled = false;
            }
        }

        /// <summary>Force la mise à jour de l'invite (ex. le texte de l'objet a changé).</summary>
        public void RefreshFocus()
        {
            FocusChanged?.Invoke(focused);
        }

        private void Interact(Interactable target)
        {
            Vector2 toTarget = target.transform.position - transform.position;
            controller.FaceTowards(FacingExtensions.FromDirection(toTarget, controller.Facing));
            if (spriteAnimator != null)
            {
                spriteAnimator.PlayInteract();
            }

            if (interactionPanel != null)
            {
                interactionPanel.enabled = true;
                panelHideTime = Time.time + panelDuration;
            }

            target.Interact(this);
            RefreshFocus();
        }

        private Interactable FindNearest()
        {
            int count = Physics2D.OverlapCircle(transform.position, radius, filter, hits);
            Interactable best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (!hits[i].TryGetComponent(out Interactable candidate) || !candidate.CanInteract)
                {
                    continue;
                }

                float distance = ((Vector2)candidate.transform.position - (Vector2)transform.position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            return best;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
#endif
    }
}
