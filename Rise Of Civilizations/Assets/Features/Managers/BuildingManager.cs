using UnityEngine;
using System.Collections.Generic;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] public GameObject buildingPrefab;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private bool grantBuildingYieldsOnFirstTurn = false;

    private readonly List<BuildingBase> activeBuildings = new List<BuildingBase>();
    public IReadOnlyList<BuildingBase> ActiveBuildings => activeBuildings;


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
            RegisterBuilding(building);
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

    private void OnEnable()
    {
        if (turnManager == null)
            turnManager = FindAnyObjectByType<TurnManager>();

        if (turnManager != null)
            turnManager.OnTurnStarted += HandleTurnStarted;
    }

    private void OnDisable()
    {
        if (turnManager != null)
            turnManager.OnTurnStarted -= HandleTurnStarted;
    }

    private void OnDestroy()
    {
        foreach (BuildingBase building in activeBuildings)
        {
            if (building != null)
                building.OnBuildingDestroyed -= HandleBuildingDestroyed;
        }
        activeBuildings.Clear();
    }

    private void HandleTurnStarted(int activePlayerId, int turnNumber)
    {
        if (turnNumber <= 1 && !grantBuildingYieldsOnFirstTurn)
            return;

        // Snapshot list in case a building's OnTurn() ever adds/removes buildings
        for (int i = activeBuildings.Count - 1; i >= 0; i--)
        {
            BuildingBase building = activeBuildings[i];
            if (building == null)
            {
                activeBuildings.RemoveAt(i);
                continue;
            }

            if (building.PlayerID == activePlayerId)
            {
                building.OnTurn();
            }
        }
    }

    private void RegisterBuilding(BuildingBase building)
    {
        if (building == null || activeBuildings.Contains(building))
            return;

        activeBuildings.Add(building);
        building.OnBuildingDestroyed += HandleBuildingDestroyed;
    }

    private void HandleBuildingDestroyed(BuildingBase building, bool isDeconstructedByPlayer)
    {
        if (building == null) return;

        building.OnBuildingDestroyed -= HandleBuildingDestroyed;
        activeBuildings.Remove(building);

        if (!isDeconstructedByPlayer && building is StarterBuilding)
        {
            int defeatedPlayerId = building.PlayerID;
            bool hasAnotherStarter = false;

            foreach (BuildingBase remaining in activeBuildings)
            {
                if (remaining is StarterBuilding && remaining.PlayerID == defeatedPlayerId)
                {
                    hasAnotherStarter = true;
                    break;
                }
            }

            if (!hasAnotherStarter)
            {
                TurnManager manager = turnManager != null ? turnManager : TurnManager.Instance;
                manager?.EliminatePlayer(defeatedPlayerId);
            }
        }
    }
}