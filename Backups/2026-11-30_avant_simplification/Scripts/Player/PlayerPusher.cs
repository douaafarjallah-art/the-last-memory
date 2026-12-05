using TheLastMemory.Puzzles;
using UnityEngine;

namespace TheLastMemory.Player
{
    /// <summary>
    /// Pousse un PushBlock d'une case quand Nova marche contre lui pendant un court instant
    /// (évite les poussées accidentelles en frôlant un bloc).
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerPusher : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float pushDelay = 0.18f;
        [SerializeField, Min(0.1f)] private float probeDistance = 0.5f;
        [SerializeField] private Vector2 feetOffset = new Vector2(0f, 0.14f);
        [SerializeField] private LayerMask pushableMask = 1 << PhysicsLayers.Pushable;

        private PlayerController controller;
        private PushBlock candidate;
        private float pushTimer;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
        }

        private void FixedUpdate()
        {
            if (!controller.IsMoving)
            {
                ResetPush();
                return;
            }

            Vector2 direction = controller.MoveInput;
            Vector2 origin = (Vector2)transform.position + feetOffset;
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, probeDistance, pushableMask);
            if (!hit || !hit.collider.TryGetComponent(out PushBlock block))
            {
                ResetPush();
                return;
            }

            if (block != candidate)
            {
                candidate = block;
                pushTimer = 0f;
            }

            pushTimer += Time.fixedDeltaTime;
            if (pushTimer >= pushDelay)
            {
                block.TryPush(Vector2Int.RoundToInt(direction));
                pushTimer = 0f;
            }
        }

        private void ResetPush()
        {
            candidate = null;
            pushTimer = 0f;
        }
    }
}
