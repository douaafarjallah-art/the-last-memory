using System;
using TheLastMemory.Characters;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastMemory.Player
{
    /// <summary>
    /// Déplacement top-down de Nova à partir de l'Input System. Ne gère ni l'animation ni l'interaction.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        private const float DeadZone = 0.15f;

        [SerializeField] private InputActionReference moveAction;
        [SerializeField, Min(0.1f)] private float moveSpeed = 3.5f;
        [Tooltip("Déplacement sur 4 directions (cohérent avec les blocs poussés sur la grille).")]
        [SerializeField] private bool fourDirections = true;

        private Rigidbody2D body;
        private Vector2 moveInput;
        private Facing facing = Facing.Down;
        private int inputLocks;

        /// <summary>Déclenché après un téléport (respawn, checkpoint).</summary>
        public event Action<Vector2> Teleported;

        public Vector2 MoveInput => moveInput;
        public bool IsMoving => moveInput != Vector2.zero;
        public Facing Facing => facing;
        public bool InputEnabled => inputLocks == 0;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            if (moveAction != null)
            {
                moveAction.action.Enable();
            }
        }

        private void Update()
        {
            Vector2 raw = InputEnabled && moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
            moveInput = Filter(raw);
            facing = FacingExtensions.FromDirection(moveInput, facing);
        }

        private void FixedUpdate()
        {
            body.linearVelocity = moveInput * moveSpeed;
        }

        /// <summary>
        /// Verrouille les contrôles (dialogue, cinématique). Les verrous s'empilent :
        /// chaque appel à false doit être compensé par un appel à true.
        /// </summary>
        public void SetInputEnabled(bool enabled)
        {
            inputLocks = Mathf.Max(0, inputLocks + (enabled ? -1 : 1));
            if (!InputEnabled)
            {
                moveInput = Vector2.zero;
                body.linearVelocity = Vector2.zero;
            }
        }

        public void TeleportTo(Vector2 position)
        {
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            moveInput = Vector2.zero;
            Teleported?.Invoke(position);
        }

        public void FaceTowards(Facing newFacing)
        {
            facing = newFacing;
        }

        private Vector2 Filter(Vector2 raw)
        {
            if (raw.sqrMagnitude < DeadZone * DeadZone)
            {
                return Vector2.zero;
            }

            if (!fourDirections)
            {
                return Vector2.ClampMagnitude(raw, 1f);
            }

            return Mathf.Abs(raw.x) > Mathf.Abs(raw.y)
                ? new Vector2(Mathf.Sign(raw.x), 0f)
                : new Vector2(0f, Mathf.Sign(raw.y));
        }
    }
}
