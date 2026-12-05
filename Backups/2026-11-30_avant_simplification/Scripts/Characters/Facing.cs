using UnityEngine;

namespace TheLastMemory.Characters
{
    /// <summary>Orientation d'un personnage en vue top-down (4 directions).</summary>
    public enum Facing
    {
        Down,
        Up,
        Left,
        Right
    }

    public static class FacingExtensions
    {
        /// <summary>Direction dominante d'un vecteur ; conserve l'orientation actuelle si le vecteur est nul.</summary>
        public static Facing FromDirection(Vector2 direction, Facing current)
        {
            if (direction.sqrMagnitude < 0.0001f)
            {
                return current;
            }

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                return direction.x < 0f ? Facing.Left : Facing.Right;
            }

            return direction.y > 0f ? Facing.Up : Facing.Down;
        }

        public static Vector2Int ToVector(this Facing facing)
        {
            switch (facing)
            {
                case Facing.Up: return Vector2Int.up;
                case Facing.Left: return Vector2Int.left;
                case Facing.Right: return Vector2Int.right;
                default: return Vector2Int.down;
            }
        }
    }
}
