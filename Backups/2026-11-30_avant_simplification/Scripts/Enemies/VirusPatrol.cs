using TheLastMemory.Level;
using UnityEngine;

namespace TheLastMemory.Enemies
{
    public enum PatrolStyle
    {
        /// <summary>Virus classique : glisse lentement d'un point à l'autre.</summary>
        Smooth,

        /// <summary>Virus corrompu : avance par sauts saccadés, comme une image qui saute.</summary>
        Glitch
    }

    /// <summary>Virus qui patrouille entre des points (coordonnées monde). Au contact : retour au checkpoint.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class VirusPatrol : MonoBehaviour
    {
        [SerializeField] private LevelController level;
        [SerializeField] private Vector2[] waypoints = new Vector2[0];
        [SerializeField] private PatrolStyle style = PatrolStyle.Smooth;
        [SerializeField, Min(0.1f)] private float speed = 1.3f;
        [SerializeField, Min(0f)] private float waitTime = 0.5f;
        [SerializeField, Min(0.05f)] private float glitchStepInterval = 0.32f;
        [SerializeField] private Transform visual;
        [SerializeField, Min(0f)] private float bobAmplitude = 0.07f;

        private Rigidbody2D body;
        private int targetIndex;
        private float waitTimer;
        private float glitchTimer;
        private Vector3 visualBase;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            visualBase = visual.localPosition;
            if (waypoints.Length > 0)
            {
                body.position = waypoints[0];
                targetIndex = waypoints.Length > 1 ? 1 : 0;
            }
        }

        private void FixedUpdate()
        {
            if (waypoints.Length < 2)
            {
                return;
            }

            if (waitTimer > 0f)
            {
                waitTimer -= Time.fixedDeltaTime;
                return;
            }

            Vector2 target = waypoints[targetIndex];
            Vector2 next;
            if (style == PatrolStyle.Smooth)
            {
                next = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
            }
            else
            {
                glitchTimer -= Time.fixedDeltaTime;
                if (glitchTimer > 0f)
                {
                    return;
                }

                glitchTimer = glitchStepInterval;
                next = Vector2.MoveTowards(body.position, target, speed * glitchStepInterval);
            }

            body.MovePosition(next);
            if ((next - target).sqrMagnitude < 0.0001f)
            {
                targetIndex = (targetIndex + 1) % waypoints.Length;
                waitTimer = waitTime;
            }
        }

        private void Update()
        {
            // Flottement et respiration du sprite.
            float t = Time.time * 3f;
            visual.localPosition = visualBase + Vector3.up * (Mathf.Sin(t) * bobAmplitude);
            float squash = 1f + Mathf.Sin(t * 2f) * 0.04f;
            visual.localScale = new Vector3(squash, 2f - squash, 1f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (PlayerDetection.IsPlayer(other))
            {
                level.KillPlayer(DeathCause.Virus);
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            for (int i = 0; i < waypoints.Length; i++)
            {
                Gizmos.DrawWireSphere(waypoints[i], 0.15f);
                Gizmos.DrawLine(waypoints[i], waypoints[(i + 1) % waypoints.Length]);
            }
        }
#endif
    }
}
