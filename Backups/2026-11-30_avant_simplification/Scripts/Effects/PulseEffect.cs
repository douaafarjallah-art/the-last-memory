using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.Effects
{
    /// <summary>Pulsation douce d'échelle et/ou d'intensité lumineuse (fragment, interrupteurs, checkpoints).</summary>
    public sealed class PulseEffect : MonoBehaviour
    {
        [SerializeField] private Transform scaleTarget;
        [SerializeField, Min(0f)] private float scaleAmount = 0.04f;
        [SerializeField] private Light2D lightTarget;
        [SerializeField] private Vector2 lightIntensityRange = new Vector2(0.6f, 1.1f);
        [SerializeField, Min(0.01f)] private float speed = 2f;

        private Vector3 baseScale;
        private float phase;

        /// <summary>Multiplicateur global (0 = éteint), piloté par l'état de l'objet.</summary>
        public float Strength { get; set; } = 1f;

        private void Awake()
        {
            if (scaleTarget != null)
            {
                baseScale = scaleTarget.localScale;
            }

            phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            float wave = (Mathf.Sin(Time.time * speed + phase) + 1f) * 0.5f;
            if (scaleTarget != null)
            {
                scaleTarget.localScale = baseScale * (1f + scaleAmount * wave * Strength);
            }

            if (lightTarget != null)
            {
                lightTarget.intensity = Mathf.Lerp(lightIntensityRange.x, lightIntensityRange.y, wave) * Strength;
            }
        }
    }
}
