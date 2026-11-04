using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] public GameObject buildingPrefab;

    [Header("Unit Visual Prefabs")]
    public GameObject swordsmanPrefab;
    public GameObject archerPrefab;
    public GameObject cavalryPrefab;


    // Spawns a building prefab at specific grid coordinates
    public BuildingBase SpawnBuilding(GameObject buildingPrefab, Vector3Int cellPos, int PlayerID)
    {
        GridNode node = gridGenerator.GetNodeFromPosition(cellPos);

        if (node == null)
        {
            Debug.LogError("Target position is out of grid bounds!");
            return null;
        }

        if (node.isOccupied || node.isUnitPresent)
        {
            Debug.LogWarning("Node is occupied!");
            return null;
        }

        // Optional: Block building on water
        if (node.getTerrainTypeEnum() == TerrainType.Water)
        {
            Debug.LogWarning("Cannot construct buildings on water!");
            return null;
        }

        // Instantiate building prefab
        GameObject spawnedObj = Instantiate(buildingPrefab, transform);
        BuildingBase building = spawnedObj.GetComponent<BuildingBase>();

        if (building != null)
        {
            building.InitializeBuilding(node, PlayerID);
            node.setPlacedBuilding(building);
            Debug.Log($"Successfully constructed {building.buildingName} at ({cellPos.x}, {cellPos.y})");
            return building;
        }

        return null;
    }

    // Upgrades an existing building at grid coordinates
    public void UpgradeBuildingAt(Vector3Int cellPos)
    {
        GridNode node = gridGenerator.GetNodeFromPosition(cellPos);

        if (node != null && node.isOccupied)
        {
            node.placedBuilding.Upgrade();
        }
        else
        {
            Debug.LogWarning("No building exists at this location to upgrade!");
        }
    }

    // Call this to visually instantiate a unit onto the grid scene
    public GameObject SpawnUnitVisual(Unit unit, GridNode targetNode, Color playerColor){
        GameObject prefabToSpawn = GetPrefabForUnitType(unit.getUnitType());
        if (prefabToSpawn == null){
            Debug.LogWarning($"No visual prefab assigned for unit type: {unit.getUnitTypeString()}");
            return null;
        }

        // Instantiate at the node's world position
        GameObject unitObj = Instantiate(prefabToSpawn, targetNode.WorldPosition, Quaternion.identity);
        
        // Tint the sprite to match the player's color
        SpriteRenderer sr = unitObj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = playerColor;
        }

        Debug.Log($"Spawned visual {unit.getUnitTypeString()} at Grid ({targetNode.X}, {targetNode.Y})");
        return unitObj;
    }

    private GameObject GetPrefabForUnitType(Unit.UnitTypeEnum type){
        switch (type){
            case Unit.UnitTypeEnum.Swordsman: return swordsmanPrefab;
            case Unit.UnitTypeEnum.Archer: return archerPrefab;
            case Unit.UnitTypeEnum.Cavalry: return cavalryPrefab;
            default: return null;
        }
    }
}