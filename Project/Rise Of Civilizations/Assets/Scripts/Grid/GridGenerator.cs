using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public enum GenerationMode
{
    Grasslands,
    Tutorial,
    Procedural
}

[System.Serializable]
public struct TerrainVisualData
{
    public TerrainType type;
    public TileBase baseTile;
}

public class GridGenerator : MonoBehaviour
{
    [SerializeField] private Transform cam;

    [Header("Grid Architecture")]
    public int width = 20;
    public int height = 20;
    public GenerationMode generationMode = GenerationMode.Grasslands;

    [Header("Visual Elements")]
    public Tilemap terrainTilemap; 
    public List<TerrainVisualData> terrainVisuals;

    [Header("Premade Generation")]
    [Tooltip("Texture height/width must match Grid width/height. Pixel color mapped to terrain types.")]
    public Texture2D premadeMapTexture;
    public List<ColorToTerrainMap> colorMappings;

    private GridNode[,] gridMatrix;

    [System.Serializable]
    public struct ColorToTerrainMap
    {
        public Color color;
        public TerrainType type;
    }

    void Start()
    {
        InitializeGrid();
    }

    void InitializeGrid()
    {
        terrainTilemap.ClearAllTiles(); // Clear any existing tiles in the tilemap
        // Initialize the memory matrix matching width and height variables
        gridMatrix = new GridNode[width, height];
        
        // GameObject mapContainer = new GameObject("WorldMapContainer");
        // mapContainer.transform.parent = this.transform;

        // Loop through columns (X) and rows (Y)
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPos = terrainTilemap.CellToWorld(new Vector3Int(x, y, 0)) + new Vector3(0.5f, 0.5f, 0);

                TerrainType assignedType = DetermineTerrainType(x, y);

                gridMatrix[x, y] = new GridNode(x, y, worldPos, assignedType);

                TileBase selectedTile = GetTileForTerrain(assignedType);
                if (selectedTile != null)
                {
                    // Sets the tile at the integer coordinate (x, y)
                    terrainTilemap.SetTile(new Vector3Int(x, y, 0), selectedTile);
                }
            }
        }
        
        Debug.Log($"Map Generated successfully with {width * height} cells.");
    }

    private TerrainType DetermineTerrainType(int x, int y)
    {
        // Placeholder logic for terrain type assignment
        // You can implement more complex logic based on your game's needs
        switch (generationMode)
        {
            case GenerationMode.Grasslands:
                return TerrainType.Grass;
            case GenerationMode.Tutorial:
                // Implement tutorial-specific terrain logic here
                return GetTerrainFromTexture(x, y);
            case GenerationMode.Procedural:
                // Implement procedural generation logic here
                // For now, we'll just return grass for simplicity
                return TerrainType.Grass;
            default:
                return TerrainType.Grass;
        }
    }

    private TerrainType GetTerrainFromTexture(int x, int y)
    {
        if (premadeMapTexture == null)
        {
            Debug.LogError("Premade Map Texture not assigned! Defaulting to Grass.");
            return TerrainType.Grass;
        }

        // Get pixel color at corresponding (x, y) coordinates
        Color pixelColor = premadeMapTexture.GetPixel(x, y);

        foreach (var mapping in colorMappings)
        {
            // Approximate color match check
            if (ColorsAreEqual(mapping.color, pixelColor))
            {
                return mapping.type;
            }
        }

        return TerrainType.Grass;
    }

    private bool ColorsAreEqual(Color a, Color b, float tolerance = 0.1f)
    {
        return Mathf.Abs(a.r - b.r) < tolerance &&
               Mathf.Abs(a.g - b.g) < tolerance &&
               Mathf.Abs(a.b - b.b) < tolerance;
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

    // Convert world mouse click positions into your 2D Array coordinates
    public GridNode GetNodeFromPosition(Vector3Int cellPos)
    {
        if (cellPos.x >= 0 && cellPos.x < width && cellPos.y >= 0 && cellPos.y < height)
        {
            return gridMatrix[cellPos.x, cellPos.y];
        }
        return null;
    }

}
