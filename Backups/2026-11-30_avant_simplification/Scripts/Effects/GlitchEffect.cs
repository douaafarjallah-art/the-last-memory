using UnityEngine;

namespace TheLastMemory.Effects
{
    /// <summary>
    /// Effet « glitch » numérique : à intervalles aléatoires, le sprite saute de quelques pixels
    /// et alterne des teintes cyan / magenta pendant une courte rafale.
    /// </summary>
    public sealed class GlitchEffect : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer target;
        [SerializeField] private Vector2 intervalRange = new Vector2(1.5f, 4f);
        [SerializeField, Min(0.02f)] private float burstDuration = 0.18f;
        [SerializeField, Min(0f)] private float jitter = 0.06f;
        [SerializeField] private Color tintA = new Color(0.4f, 1f, 1f, 1f);
        [SerializeField] private Color tintB = new Color(1f, 0.35f, 0.85f, 1f);

        private Vector3 baseLocalPosition;
        private Color baseColor;
        private float nextBurstTime;
        private float burstEndTime;
        private bool bursting;

        private void Awake()
        {
            if (target == null)
            {
                target = GetComponent<SpriteRenderer>();
            }

            baseLocalPosition = target.transform.localPosition;
            baseColor = target.color;
            ScheduleNext();
        }

        private void OnDisable()
        {
            if (target != null && bursting)
            {
                Restore();
            }
        }

        /// <summary>Couleur de référence (si un autre script change la teinte du sprite).</summary>
        public void SetBaseColor(Color color)
        {
            baseColor = color;
            if (!bursting)
            {
                target.color = color;
            }
        }

        /// <summary>Déclenche une rafale immédiatement (impact, erreur...).</summary>
        public void Burst()
        {
            nextBurstTime = Time.time;
        }

        private void Update()
        {
            float now = Time.time;
            if (!bursting && now >= nextBurstTime)
            {
                bursting = true;
                burstEndTime = now + burstDuration;
            }

            if (!bursting)
            {
                return;
            }

            if (now >= burstEndTime)
            {
                Restore();
                ScheduleNext();
                return;
            }

            Vector2 offset = Random.insideUnitCircle * jitter;
            target.transform.localPosition = baseLocalPosition + new Vector3(offset.x, offset.y * 0.3f, 0f);
            Color tint = Random.value > 0.5f ? tintA : tintB;
            target.color = new Color(baseColor.r * tint.r, baseColor.g * tint.g, baseColor.b * tint.b, baseColor.a);
        }

        private void Restore()
        {
            bursting = false;
            target.transform.localPosition = baseLocalPosition;
            target.color = baseColor;
        }

        private void ScheduleNext()
        {
            nextBurstTime = Time.time + Random.Range(intervalRange.x, intervalRange.y);
        }
    }
}
