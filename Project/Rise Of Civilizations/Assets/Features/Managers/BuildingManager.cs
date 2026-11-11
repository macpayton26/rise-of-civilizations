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

    // Unnecessary method for spawning units visually, as unit placement is handled by UnitPlacement
    // public void SpawnUnitVisual(Unit unit, GridNode targetNode, Color playerColor)
    // {
    //     GameObject prefabToSpawn = GetPrefabForUnitType(unit.getUnitType());
    //     if (prefabToSpawn == null) return;

    //     GameObject unitObj = Instantiate(prefabToSpawn, targetNode.WorldPosition, Quaternion.identity);
        
    //     // Apply the player's color to the unit's SpriteRenderer
    //     SpriteRenderer sr = unitObj.GetComponent<SpriteRenderer>();
    //     if (sr != null)
    //     {
    //         sr.color = playerColor;
    //     }

    //     // Also apply to any child owner indicator if your prefabs use one
    //     UnitOwnerIndicator indicator = unitObj.GetComponentInChildren<UnitOwnerIndicator>(true);
    //     if (indicator != null)
    //     {
    //         SpriteRenderer indicatorSr = indicator.GetComponent<SpriteRenderer>();
    //         if (indicatorSr != null)
    //         {
    //             indicatorSr.color = playerColor;
    //         }
    //     }
    // }

    private GameObject GetPrefabForUnitType(Unit.UnitTypeEnum type){
        switch (type){
            case Unit.UnitTypeEnum.Swordsman: return swordsmanPrefab;
            case Unit.UnitTypeEnum.Archer: return archerPrefab;
            case Unit.UnitTypeEnum.Cavalry: return cavalryPrefab;
            default: return null;
        }
    }
}