using UnityEngine;

public class StartupManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private UnitPlacement unitPlacement;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private PlayerPanel panel;

    [Header("Building Spawn Settings")]
    public Vector3Int player1BuildingSpawn = new Vector3Int(6, 6, 0);
    //public Vector3Int player2BuildingSpawn = new Vector3Int(13, 15, 0);
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player player1 = new Player(1, "PLAYER ONE", Color.blue);
        panel.SetTargetPlayer(1);
        //Player player2 = new Player(2, "PlayerTwo", Color.red);
        gridGenerator.InitializeGrid();
        buildingManager.SpawnBuilding(buildingManager.buildingPrefab, player1BuildingSpawn, player1.getplayerID());
        //buildingManager.SpawnBuilding(buildingManager.buildingPrefab, player2BuildingSpawn, player2.getplayerID());
        //Hard Coded starting point for premade map (need to change spawning method)
        //unitPlacement.PlaceInitialUnit();
        cameraController.SetMapBounds(gridGenerator.width,gridGenerator.height,gridGenerator.terrainTilemap);
        cameraController.CenterOnWorldPosition(player1BuildingSpawn);
    }
}
