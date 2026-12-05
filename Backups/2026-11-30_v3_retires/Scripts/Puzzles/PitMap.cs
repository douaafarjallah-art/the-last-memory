using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

// La grille (Tilemap) des cases de vide.
// Une case de vide est praticable seulement si une dalle instable ou un pont révélé la porte.
public class PitMap : MonoBehaviour
{
    // Les dalles et les ponts s'ajoutent eux-mêmes dans ces listes au démarrage (dans leur Start)
    List<UnstableTile> tiles = new List<UnstableTile>();
    List<HiddenBridge> bridges = new List<HiddenBridge>();

    Tilemap tilemap;

    void Awake()
    {
        tilemap = GetComponent<Tilemap>();
    }

    public void AddTile(UnstableTile tile)
    {
        tiles.Add(tile);
    }

    public void AddBridge(HiddenBridge bridge)
    {
        bridges.Add(bridge);
    }

    // Convertit une position du monde en case de la grille
    public Vector3Int WorldToCell(Vector3 position)
    {
        if (tilemap == null)
        {
            tilemap = GetComponent<Tilemap>();
        }

        return tilemap.WorldToCell(position);
    }

    // Est-ce qu'on peut marcher à cette position ?
    public bool IsWalkable(Vector3 position)
    {
        Vector3Int cell = WorldToCell(position);

        // Pas de vide sur cette case : on peut marcher
        if (!tilemap.HasTile(cell))
        {
            return true;
        }

        // Du vide : on regarde si une dalle solide est posée dessus
        foreach (UnstableTile tile in tiles)
        {
            if (tile.cell == cell && tile.IsSolid())
            {
                return true;
            }
        }

        // ... ou si un pont révélé passe par cette case
        foreach (HiddenBridge bridge in bridges)
        {
            if (bridge.IsSolidAt(cell))
            {
                return true;
            }
        }

        return false; // vide sans support : Nova tombe
    }
}
