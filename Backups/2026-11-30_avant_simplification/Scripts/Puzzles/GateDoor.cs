using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.Puzzles
{
    public enum GateStyle
    {
        SlidingDoor,
        LaserBarrier
    }

    /// <summary>
    /// Porte ou pare-feu bloquant un passage. Pilotée par un SignalGate.
    /// Porte : glisse vers le haut et se dissout. Laser : grésille puis s'éteint.
    /// </summary>
    public sealed class GateDoor : MonoBehaviour
    {
        [SerializeField] private GateStyle style = GateStyle.SlidingDoor;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Collider2D blocker;
        [SerializeField] private Light2D glow;
        [SerializeField, Min(0.05f)] private float openDuration = 0.9f;
        [SerializeField, Min(0f)] private float slideHeight = 0.7f;
        [SerializeField, Range(0f, 1f)] private float laserOffAlpha = 0.12f;

        private Vector3 closedLocalPosition;
        private float closedLightIntensity;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            closedLocalPosition = visual.transform.localPosition;
            closedLightIntensity = glow != null ? glow.intensity : 0f;
        }

        public void SetOpen(bool open, bool instant)
        {
            if (IsOpen == open)
            {
                return;
            }

            IsOpen = open;
            blocker.enabled = !open;
            StopAllCoroutines();
            if (instant)
            {
                ApplyState(open ? 1f : 0f);
            }
            else
            {
                StartCoroutine(Animate(open));
            }
        }

        private IEnumerator Animate(bool open)
        {
            for (float t = 0f; t < openDuration; t += Time.deltaTime)
            {
                float k = t / openDuration;
                ApplyState(open ? k : 1f - k);
                yield return null;
            }

            ApplyState(open ? 1f : 0f);
        }

        // amount : 0 = fermé, 1 = ouvert.
        private void ApplyState(float amount)
        {
            Color color = visual.color;
            if (style == GateStyle.SlidingDoor)
            {
                visual.transform.localPosition = closedLocalPosition + Vector3.up * (slideHeight * amount);
                color.a = 1f - amount;
            }
            else
            {
                bool flicker = amount > 0f && amount < 1f && (int)(Time.time * 18f) % 2 == 0;
                color.a = flicker ? 1f : Mathf.Lerp(1f, laserOffAlpha, amount);
            }

            visual.color = color;
            if (glow != null)
            {
                glow.intensity = closedLightIntensity * (1f - amount);
            }
        }
    }
}
