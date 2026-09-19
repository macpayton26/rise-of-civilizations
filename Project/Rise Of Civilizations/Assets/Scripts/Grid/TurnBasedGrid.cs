using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;



[System.Serializable]
public struct TerrainVisualData
{
    public TerrainType type;
    public TileBase baseTile;
}

public class TurnBasedGrid : MonoBehaviour
{
    [SerializeField] private Transform cam;

    [Header("Grid Architecture")]
    public int width = 20;
    public int height = 20;

    [Header("Visual Elements")]
    public Tilemap terrainTilemap; 
    public List<TerrainVisualData> terrainVisuals;

    private GridNode[,] gridMatrix;

    void Start()
    {
        InitializeStrategyGrid();
    }

    void InitializeStrategyGrid()
    {
        // Initialize the memory matrix matching width and height variables
        gridMatrix = new GridNode[width, height];
        
        GameObject mapContainer = new GameObject("WorldMapContainer");
        mapContainer.transform.parent = this.transform;

        // Loop through columns (X) and rows (Y)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPos = terrainTilemap.CellToWorld(new Vector3Int(x, y, 0)) + new Vector3(0.5f, 0.5f, 0);

                TerrainType assignedType = TerrainType.Grassland;

                gridMatrix[x, y] = new GridNode(x, y, worldPos, assignedType);

                TileBase selectedTile = GetTileForTerrain(assignedType);
                if (selectedTile != null)
                {
                    // Sets the tile at the integer coordinate (x, y)
                    terrainTilemap.SetTile(new Vector3Int(x, y, 0), selectedTile);
                }
            }
        }
        
        Debug.Log($"Strategy Map Generated successfully with {width * height} cells.");
    }

    // Convert world mouse click positions into your 2D Array coordinates
    public GridNode GetNodeFromWorldPosition(Vector3 worldPosition)
    {
        Vector3Int cellPos = terrainTilemap.WorldToCell(worldPosition);

        if (cellPos.x >= 0 && cellPos.x < width && cellPos.y >= 0 && cellPos.y < height)
        {
            return gridMatrix[cellPos.x, cellPos.y];
        }
        return null;
    }

    private TileBase GetTileForTerrain(TerrainType type)
    {
        foreach (var visualData in terrainVisuals)
        {
            if (visualData.type == type)
            {
                return visualData.baseTile;
            }
        }
        Debug.LogWarning($"Missing Tile Asset assignment config for terrain type: {type}");
        return null;
    }
}
