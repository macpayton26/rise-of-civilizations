using UnityEngine;

public class StartupManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private GridPlacement gridPlacement;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private CameraController cameraController;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3Int startBuildCords = new Vector3Int(6, 6, 0);
        gridGenerator.InitializeGrid();
        gridPlacement.PlaceInitialUnits();
        buildingManager.SpawnBuilding(buildingManager.buildingPrefab, startBuildCords); 
        //Hard Coded starting point for premade map (need to change spawning method)
        cameraController.SetMapBounds(gridGenerator.width,gridGenerator.height,gridGenerator.terrainTilemap);
        cameraController.CenterOnWorldPosition(startBuildCords);
    }
}
