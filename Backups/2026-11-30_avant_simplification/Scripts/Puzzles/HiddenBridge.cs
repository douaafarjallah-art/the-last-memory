using System.Collections.Generic;
using UnityEngine;

namespace TheLastMemory.Puzzles
{
    /// <summary>
    /// Passage invisible au-dessus du vide : il ne se matérialise (et ne porte Nova) que pendant
    /// quelques secondes après un scan. Il clignote avant de disparaître.
    /// </summary>
    public sealed class HiddenBridge : MonoBehaviour, IGroundSupport
    {
        [SerializeField] private PitMap pitMap;
        [SerializeField] private SpriteRenderer[] segments = new SpriteRenderer[0];
        [SerializeField] private Color revealedColor = new Color(0.45f, 1f, 1f, 0.9f);
        [SerializeField, Min(0.1f)] private float fadeInDuration = 0.4f;
        [SerializeField, Min(0.1f)] private float warningDuration = 1.6f;

        private readonly HashSet<Vector3Int> cells = new HashSet<Vector3Int>();
        private float revealStart = float.MinValue;
        private float hideTime = float.MinValue;
        private float lastAlpha = -1f;

        public bool IsRevealed => Time.time < hideTime;

        private void OnEnable()
        {
            cells.Clear();
            foreach (SpriteRenderer segment in segments)
            {
                cells.Add(pitMap.WorldToCell(segment.transform.position));
            }

            pitMap.Register(this);
            ApplyAlpha(0f);
        }

        private void OnDisable()
        {
            pitMap.Unregister(this);
        }

        public bool Supports(Vector3Int cell) => IsRevealed && cells.Contains(cell);

        public void Reveal(float duration)
        {
            if (!IsRevealed)
            {
                revealStart = Time.time;
            }

            hideTime = Time.time + duration;
        }

        private void Update()
        {
            float now = Time.time;
            float alpha;
            if (now >= hideTime)
            {
                alpha = 0f;
            }
            else if (hideTime - now < warningDuration)
            {
                // Avertissement : le passage va se dématérialiser.
                alpha = (int)(now * 10f) % 2 == 0 ? 1f : 0.25f;
            }
            else
            {
                alpha = Mathf.Clamp01((now - revealStart) / fadeInDuration);
            }

            ApplyAlpha(alpha);
        }

        private void ApplyAlpha(float alpha)
        {
            if (Mathf.Approximately(alpha, lastAlpha))
            {
                return;
            }

            lastAlpha = alpha;
            Color color = revealedColor;
            color.a *= alpha;
            foreach (SpriteRenderer segment in segments)
            {
                segment.color = color;
            }
        }
    }
}
