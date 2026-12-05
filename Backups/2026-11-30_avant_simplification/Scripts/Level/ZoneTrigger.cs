using TheLastMemory.UI;
using UnityEngine;

namespace TheLastMemory.Level
{
    /// <summary>Affiche le titre et l'objectif d'une zone quand Nova y entre.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ZoneTrigger : MonoBehaviour
    {
        [SerializeField] private ZoneData zone;
        [SerializeField] private HudController hud;

        private static ZoneData currentZone;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (zone == currentZone || !PlayerDetection.IsPlayer(other))
            {
                return;
            }

            currentZone = zone;
            hud.ShowZone(zone);
        }

        private void OnDestroy()
        {
            if (currentZone == zone)
            {
                currentZone = null;
            }
        }
    }
}
