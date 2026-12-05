using UnityEngine;

namespace TheLastMemory.Cameras
{
    /// <summary>
    /// Caméra orthographique qui suit une cible en douceur sans sortir d'une zone rectangulaire.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 offset = new Vector2(0f, 0.5f);
        [SerializeField, Min(0f)] private float smoothTime = 0.15f;
        [Tooltip("Zone visible maximale, en coordonnées monde.")]
        [SerializeField] private Rect bounds = new Rect(0f, 0f, 20f, 13f);

        private Camera cam;
        private Vector3 velocity;
        private Vector3 shakeOffset;

        public Rect Bounds => bounds;

        private void Awake()
        {
            cam = GetComponent<Camera>();
        }

        private void Start()
        {
            SnapToTarget();
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void SetBounds(Rect newBounds)
        {
            bounds = newBounds;
        }

        /// <summary>Décalage additionnel (screen shake), remis à zéro par l'appelant.</summary>
        public void SetShakeOffset(Vector2 shake)
        {
            shakeOffset = shake;
        }

        /// <summary>Place la caméra sur la cible sans lissage (début de niveau, respawn).</summary>
        public void SnapToTarget()
        {
            if (target == null)
            {
                return;
            }

            Vector3 position = ClampToBounds((Vector2)target.position + offset);
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            velocity = Vector3.zero;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = ClampToBounds((Vector2)target.position + offset);
            desired.z = transform.position.z;
            Vector3 smoothed = Vector3.SmoothDamp(transform.position - shakeOffset, desired, ref velocity, smoothTime);
            transform.position = smoothed + shakeOffset;
        }

        private Vector3 ClampToBounds(Vector2 position)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            return new Vector3(ClampAxis(position.x, bounds.xMin, bounds.xMax, halfWidth),
                ClampAxis(position.y, bounds.yMin, bounds.yMax, halfHeight), 0f);
        }

        // Si la zone est plus petite que la vue, on centre au lieu de bloquer.
        private static float ClampAxis(float value, float min, float max, float halfExtent)
        {
            return max - min <= halfExtent * 2f ? (min + max) * 0.5f : Mathf.Clamp(value, min + halfExtent, max - halfExtent);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
#endif
    }
}
