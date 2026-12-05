using UnityEngine;

namespace TheLastMemory.Effects
{
    /// <summary>Lévitation verticale douce (documents, fragment, drones).</summary>
    public sealed class FloatEffect : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float amplitude = 0.08f;
        [SerializeField, Min(0.01f)] private float speed = 2f;

        private Vector3 baseLocalPosition;
        private float phase;

        private void Awake()
        {
            baseLocalPosition = transform.localPosition;
            phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            transform.localPosition = baseLocalPosition + Vector3.up * (Mathf.Sin(Time.time * speed + phase) * amplitude);
        }
    }
}
