using UnityEngine;
using UnityEngine.Tilemaps;

// Dessine en rouge, dans la vue Scène seulement, les murs invisibles de la Tilemap "Walls".
// Aucun effet pendant le jeu : c'est juste une aide pour voir les murs quand on construit le niveau.
public class TilemapGizmo : MonoBehaviour
{
    public Color color = new Color(1f, 0.25f, 0.35f, 0.35f);

    void OnDrawGizmos()
    {
        Tilemap tilemap = GetComponent<Tilemap>();
        Gizmos.color = color;

        // On parcourt toutes les cases et on dessine un carré là où il y a un mur
        foreach (Vector3Int cell in tilemap.cellBounds.allPositionsWithin)
        {
            if (tilemap.HasTile(cell))
            {
                Gizmos.DrawCube(tilemap.GetCellCenterWorld(cell), tilemap.cellSize);
            }
        }
    }
}
