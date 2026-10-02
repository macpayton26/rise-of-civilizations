using UnityEngine;

public class StartupManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private GridPlacement gridPlacement;
    [SerializeField] private BuildingManager buildingManager;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gridGenerator.InitializeGrid();
        gridPlacement.PlaceInitialUnits();
        buildingManager.SpawnBuilding(buildingManager.buildingPrefab, new Vector3Int(6, 6, 0));
    }
}
