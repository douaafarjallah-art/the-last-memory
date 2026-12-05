using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace TheLastMemory.Puzzles
{
    /// <summary>Quelque chose qui peut porter Nova au-dessus du vide (dalle instable, passage révélé).</summary>
    public interface IGroundSupport
    {
        bool Supports(Vector3Int cell);
    }

    /// <summary>
    /// Tilemap des cases de vide. Une case de vide est praticable seulement si un IGroundSupport la porte.
    /// </summary>
    [RequireComponent(typeof(Tilemap))]
    public sealed class PitMap : MonoBehaviour
    {
        private readonly List<IGroundSupport> supports = new List<IGroundSupport>();
        private Tilemap tilemap;

        private void Awake()
        {
            tilemap = GetComponent<Tilemap>();
        }

        public void Register(IGroundSupport support)
        {
            if (!supports.Contains(support))
            {
                supports.Add(support);
            }
        }

        public void Unregister(IGroundSupport support)
        {
            supports.Remove(support);
        }

        public Vector3Int WorldToCell(Vector3 position) => Map.WorldToCell(position);

        public Vector3 CellCenter(Vector3Int cell) => Map.GetCellCenterWorld(cell);

        public bool IsPit(Vector3Int cell) => Map.HasTile(cell);

        public bool IsWalkable(Vector3Int cell)
        {
            if (!IsPit(cell))
            {
                return true;
            }

            for (int i = 0; i < supports.Count; i++)
            {
                if (supports[i].Supports(cell))
                {
                    return true;
                }
            }

            return false;
        }

        // Accessible même avant Awake (enregistrement des dalles dans OnEnable).
        private Tilemap Map => tilemap != null ? tilemap : tilemap = GetComponent<Tilemap>();
    }
}
