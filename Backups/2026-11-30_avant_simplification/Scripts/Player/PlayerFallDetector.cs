using TheLastMemory.Level;
using TheLastMemory.Puzzles;
using UnityEngine;

namespace TheLastMemory.Player
{
    /// <summary>Fait « tomber » Nova si ses pieds se trouvent au-dessus du vide sans dalle pour la porter.</summary>
    public sealed class PlayerFallDetector : MonoBehaviour
    {
        [SerializeField] private PitMap pitMap;
        [SerializeField] private LevelController level;
        [SerializeField] private Vector2 feetOffset = new Vector2(0f, 0.12f);
        [Tooltip("Tolérance (s) pour ne pas punir un pixel de débordement.")]
        [SerializeField, Min(0f)] private float grace = 0.06f;

        private float timer;

        private void FixedUpdate()
        {
            if (pitMap == null || level == null || level.IsRespawning)
            {
                timer = 0f;
                return;
            }

            Vector3Int cell = pitMap.WorldToCell((Vector2)transform.position + feetOffset);
            if (pitMap.IsWalkable(cell))
            {
                timer = 0f;
                return;
            }

            timer += Time.fixedDeltaTime;
            if (timer >= grace)
            {
                timer = 0f;
                level.KillPlayer(DeathCause.Fall);
            }
        }
    }
}
