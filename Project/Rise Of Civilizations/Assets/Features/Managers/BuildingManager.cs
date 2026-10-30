using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] public GameObject buildingPrefab;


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
}