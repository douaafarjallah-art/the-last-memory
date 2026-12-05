using TheLastMemory.Effects;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace TheLastMemory.Level
{
    /// <summary>
    /// Point de restauration : un hologramme de Nova qui s'illumine quand elle passe dessus.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class Checkpoint : MonoBehaviour
    {
        [SerializeField] private string id = "checkpoint";
        [SerializeField] private LevelController level;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private SpriteRenderer hologram;
        [SerializeField] private Light2D glow;
        [SerializeField] private PulseEffect pulse;
        [SerializeField] private Color dormantColor = new Color(0.6f, 0.75f, 1f, 0.35f);
        [SerializeField] private Color activeColor = new Color(0.75f, 1f, 1f, 0.95f);

        public string Id => id;
        public Vector3 SpawnPosition => spawnPoint != null ? spawnPoint.position : transform.position;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (PlayerDetection.IsPlayer(other))
            {
                level.ActivateCheckpoint(this);
            }
        }

        public void SetActivated(bool activated)
        {
            hologram.color = activated ? activeColor : dormantColor;
            if (pulse != null)
            {
                pulse.Strength = activated ? 1f : 0.25f;
            }
            else if (glow != null)
            {
                glow.intensity = activated ? 1f : 0.2f;
            }
        }
    }
}
