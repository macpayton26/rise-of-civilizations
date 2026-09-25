using UnityEngine;

public enum TerrainType
{
    Grass,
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
    public bool hasUnit; // Tracks if a unit, building, or POI is present
    public GameObject occupyingUnit; // Tracks what unit or building is here
    public GameObject POI; // Tracks if a Point of Intrest is On tile Ex: Reasources, Forrest, Cave/Mine

    // Constructor
    public GridNode(int x, int y, Vector3 worldPosition, TerrainType terrainType)
    {
        this.X = x;
        this.Y = y;
        this.WorldPosition = worldPosition;
        
        this.terrainType = terrainType.ToString();

        switch(this.terrainType)
        {
            case "Grass":
                this.isWalkable = true;
                this.movementCost = 1;
                break;
            case "Water":
                this.isWalkable = true;
                this.movementCost = 100;
                break;
            case "Desert":
                this.isWalkable = true;
                this.movementCost = 2;
                break;
            case "Mountain":
                this.isWalkable = false;
                this.movementCost = -1;
                break;    
            default:
                break;
        }
    }

    // Getter and Setters
    public string getTerrainType() {return terrainType;}

    public void setWalkable(bool walk) {this.isWalkable = walk;}
    public bool getWalkable() {return this.isWalkable;}

    public void setHasUnit(bool unit) {this.hasUnit = unit;}
    public bool getHasUnit() {return this.hasUnit;}

    public void setOccupyingUnit(GameObject Unit) {this.occupyingUnit = Unit;}
    public GameObject getOccupyingUnit() {return this.occupyingUnit;}

    public void setPOI(GameObject poi) {this.POI = poi;}
    public GameObject getPOI() {return this.POI;}

}
