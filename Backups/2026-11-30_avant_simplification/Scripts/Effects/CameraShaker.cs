using TheLastMemory.Cameras;
using UnityEngine;

namespace TheLastMemory.Effects
{
    /// <summary>Tremblement d'écran léger, appliqué par-dessus le suivi de la caméra.</summary>
    public sealed class CameraShaker : MonoBehaviour
    {
        [SerializeField] private CameraFollow2D follow;
        [SerializeField, Min(0f)] private float lightAmplitude = 0.08f;
        [SerializeField, Min(0f)] private float strongAmplitude = 0.22f;

        private float amplitude;
        private float duration;
        private float remaining;

        public void Shake(float shakeAmplitude, float shakeDuration)
        {
            // Un nouveau tremblement ne remplace jamais un tremblement plus fort en cours.
            if (remaining > 0f && shakeAmplitude * shakeDuration < amplitude * remaining)
            {
                return;
            }

            amplitude = shakeAmplitude;
            duration = Mathf.Max(0.01f, shakeDuration);
            remaining = duration;
        }

        /// <summary>Raccourcis sans paramètre, utilisables depuis des UnityEvent.</summary>
        public void ShakeLight() => Shake(lightAmplitude, 0.2f);

        public void ShakeStrong() => Shake(strongAmplitude, 0.45f);

        private void Update()
        {
            if (follow == null)
            {
                return;
            }

            if (remaining <= 0f)
            {
                follow.SetShakeOffset(Vector2.zero);
                return;
            }

            remaining -= Time.unscaledDeltaTime;
            float strength = amplitude * Mathf.Clamp01(remaining / duration);
            follow.SetShakeOffset(Random.insideUnitCircle * strength);
        }
    }
}
