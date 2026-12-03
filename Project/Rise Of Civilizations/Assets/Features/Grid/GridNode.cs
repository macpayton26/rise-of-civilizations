using UnityEngine;

public enum TerrainType
{
    Grass,
    Water,
    Desert,
    Mountain
}

public class GridNode 
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public Vector3 WorldPosition { get; private set;}

    // Strategy-specific attributes
    public string terrainType; //"Grassland", "Desert", "Water"
    public int movementCost;   //1 for grass, 2 for desert, 100 water (need boat)
    public bool isWalkable;

    public Unit occupyingUnit; // what unit is here
    public GameObject POI; // what point of intrest is on tile Ex: Reasources, Forrest, Cave/Mine
    public BuildingBase placedBuilding; // what building is on tile
    public Fence placedFence;
    public bool isOccupied => placedBuilding != null || POI != null; // Tracks if a building, or POI is present
    public bool isUnitPresent => occupyingUnit != null; // Tracks if a unit is present
    public bool isFencePresent => placedFence != null;
    // Constructor
    public GridNode(int x, int y, Vector3 worldPosition, TerrainType terrainType)
    {
        this.X = x;
        this.Y = y;
        this.WorldPosition = worldPosition;
        this.occupyingUnit = null;
        this.POI = null;
        this.placedBuilding = null;
        this.placedFence = null;
        
        this.terrainType = terrainType.ToString();

        switch(this.terrainType)
        {
            case "Grass":
                this.isWalkable = true;
                this.movementCost = 1;
                break;
            case "Water":
                this.isWalkable = false;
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
    public TerrainType getTerrainTypeEnum() 
    {
        return (TerrainType)System.Enum.Parse(typeof(TerrainType), terrainType);
    }

    public void setWalkable(bool walk) {this.isWalkable = walk;}
    public bool getWalkable() {return this.isWalkable;}

    public void setOccupyingUnit(Unit Unit) {this.occupyingUnit = Unit;}
    public Unit getOccupyingUnit() {return this.occupyingUnit;}

    public void setPOI(GameObject poi) {this.POI = poi;}
    public GameObject getPOI() {return this.POI;}

    public void setPlacedBuilding(BuildingBase building) {this.placedBuilding = building;}
    public BuildingBase getPlacedBuilding() {return this.placedBuilding;}

    public void setPlacedFence(Fence fence){this.placedFence = fence;}
    public Fence getPlacedFence(){return this.placedFence;}

    public int getX(){return this.X;}
    public int getY(){return this.Y;}
    public void setX(int x){ this.X = x;}
    public void setY(int y){this.Y =y;}
}
