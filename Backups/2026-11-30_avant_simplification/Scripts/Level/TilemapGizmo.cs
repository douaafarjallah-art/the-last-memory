using UnityEngine;
using UnityEngine.Tilemaps;

namespace TheLastMemory.Level
{
    /// <summary>
    /// Affiche dans la vue Scène les cases d'une Tilemap sans sprite (murs de collision invisibles).
    /// Aucun effet en jeu.
    /// </summary>
    [RequireComponent(typeof(Tilemap))]
    public sealed class TilemapGizmo : MonoBehaviour
    {
        [SerializeField] private Color color = new Color(1f, 0.25f, 0.35f, 0.35f);

#if UNITY_EDITOR
        private Tilemap tilemap;

        private void OnDrawGizmos()
        {
            if (tilemap == null)
            {
                tilemap = GetComponent<Tilemap>();
            }

            Gizmos.color = color;
            foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
            {
                if (tilemap.HasTile(cell))
                {
                    Gizmos.DrawCube(tilemap.GetCellCenterWorld(cell), tilemap.cellSize);
                }
            }
        }
#endif
    }
}
