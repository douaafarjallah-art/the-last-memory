using TheLastMemory.Player;
using UnityEngine;

namespace TheLastMemory
{
    /// <summary>Reconnaît Nova dans les callbacks physiques, sans tag ni recherche globale.</summary>
    public static class PlayerDetection
    {
        public static bool IsPlayer(Collider2D other, out PlayerController player)
        {
            player = null;
            Rigidbody2D body = other.attachedRigidbody;
            return body != null && body.TryGetComponent(out player);
        }

        public static bool IsPlayer(Collider2D other)
        {
            return IsPlayer(other, out _);
        }
    }
}
