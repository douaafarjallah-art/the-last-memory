using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheLastMemory.Puzzles
{
    /// <summary>
    /// Bloc de données poussé case par case. Refuse d'entrer dans un mur, un autre objet ou le vide.
    /// Poussé dans une corbeille (RecycleBin), il est supprimé puis restauré à sa position d'origine.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class PushBlock : MonoBehaviour
    {
        [SerializeField] private PitMap pitMap;
        [SerializeField] private Transform visual;
        [SerializeField, Min(0.05f)] private float moveDuration = 0.16f;
        [SerializeField] private LayerMask blockingMask = (1 << PhysicsLayers.Walls) | (1 << PhysicsLayers.Pushable) |
                                                           (1 << PhysicsLayers.Interactable) | (1 << PhysicsLayers.Player) | 1;
        [SerializeField, Min(0.1f)] private float probeSize = 0.6f;

        private readonly List<Collider2D> hits = new List<Collider2D>(4);
        private Rigidbody2D body;
        private BoxCollider2D box;
        private ContactFilter2D filter;
        private Vector2 startPosition;
        private Vector2 moveFrom;
        private Vector2 moveTo;
        private float moveProgress = 1f;
        private RecycleBin pendingBin;
        private bool busy;

        public bool IsMoving => moveProgress < 1f || busy;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            box = GetComponent<BoxCollider2D>();
            startPosition = body.position;
            filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(blockingMask);
        }

        public bool TryPush(Vector2Int direction)
        {
            if (IsMoving || direction == Vector2Int.zero)
            {
                return false;
            }

            Vector2 target = body.position + (Vector2)direction;
            if (!pitMap.IsWalkable(pitMap.WorldToCell(target)))
            {
                return false;
            }

            RecycleBin bin = null;
            int count = Physics2D.OverlapBox(target, Vector2.one * probeSize, 0f, filter, hits);
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = hits[i];
                if (hit == box)
                {
                    continue;
                }

                if (hit.TryGetComponent(out RecycleBin candidateBin))
                {
                    bin = candidateBin;
                    continue;
                }

                return false;
            }

            moveFrom = body.position;
            moveTo = target;
            moveProgress = 0f;
            pendingBin = bin;
            return true;
        }

        private void FixedUpdate()
        {
            if (moveProgress >= 1f)
            {
                return;
            }

            moveProgress = Mathf.Min(1f, moveProgress + Time.fixedDeltaTime / moveDuration);
            body.MovePosition(Vector2.Lerp(moveFrom, moveTo, Mathf.SmoothStep(0f, 1f, moveProgress)));
            if (moveProgress >= 1f && pendingBin != null)
            {
                RecycleBin bin = pendingBin;
                pendingBin = null;
                bin.Consume(this);
            }
        }

        /// <summary>Remet le bloc à sa position d'origine (corbeille, terminal de réinitialisation).</summary>
        public void ResetToStart()
        {
            if (!busy && (body.position - startPosition).sqrMagnitude > 0.01f)
            {
                StartCoroutine(Restore());
            }
        }

        private IEnumerator Restore()
        {
            busy = true;
            moveProgress = 1f;
            pendingBin = null;
            box.enabled = false;

            // Effacement : le bloc se compresse comme un fichier supprimé.
            for (float t = 0f; t < 0.3f; t += Time.deltaTime)
            {
                visual.localScale = Vector3.one * Mathf.Lerp(1f, 0f, t / 0.3f);
                yield return null;
            }

            body.position = startPosition;
            transform.position = startPosition;
            for (float t = 0f; t < 0.3f; t += Time.deltaTime)
            {
                visual.localScale = Vector3.one * Mathf.Lerp(0f, 1f, t / 0.3f);
                yield return null;
            }

            visual.localScale = Vector3.one;
            box.enabled = true;
            busy = false;
        }
    }
}
