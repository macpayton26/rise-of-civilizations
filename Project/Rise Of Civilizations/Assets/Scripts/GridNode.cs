using UnityEngine;

public enum TerrainType
{
    Grassland,
    Desert,
    Water,
    Mountain
}

public class GridNode 
{
        public int X { get; private set; }
    public int Y { get; private set; }
    public Vector3 WorldPosition { get; private set; }

    // Strategy-specific attributes
    public string terrainType; //"Grassland", "Desert", "Water"
    public int movementCost;   //1 for Gassland, 2 for Water, 100 water (need boat)
    public bool isWalkable;
    public GameObject occupyingUnit; // Tracks if a unit or building is here

    // Constructor
    public GridNode(int x, int y, Vector3 worldPosition, TerrainType terrainType)
    {
        this.X = x;
        this.Y = y;
        this.WorldPosition = worldPosition;
        // this.isWalkable = isWalkable;
        // this.movementCost = movementCost;
        this.terrainType = terrainType.ToString();
    }
}
