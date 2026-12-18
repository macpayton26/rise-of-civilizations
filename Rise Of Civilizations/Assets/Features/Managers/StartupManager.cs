using UnityEngine;

public class StartupManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private UnitPlacement unitPlacement;
    [SerializeField] private BuildingManager buildingManager;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private PlayerPanel panel;
    [SerializeField] private TurnManager turnManager;

    [Header("Building Spawn Settings")]
    public Vector3Int player1BuildingSpawn = new Vector3Int(6, 6, 0);
    public Vector3Int player2BuildingSpawn = new Vector3Int(13, 15, 0);

    void Start()
    {
        PlayerManager.ClearAllPlayers();

        Player player1 = new Player(1, "PLAYER ONE", Color.blue);
        Player player2 = new Player(2, "PLAYER TWO", Color.red);

        gridGenerator.InitializeGrid();
        buildingManager.SpawnBuilding(buildingManager.buildingPrefab, player1BuildingSpawn, player1.getplayerID());
        buildingManager.SpawnBuilding(buildingManager.buildingPrefab, player2BuildingSpawn, player2.getplayerID());

        // Hard Coded starting point for premade map (need to change spawning method)
        unitPlacement.PlaceInitialUnits();

        cameraController.SetMapBounds(gridGenerator.width, gridGenerator.height, gridGenerator.terrainTilemap);
        cameraController.CenterOnWorldPosition(player1BuildingSpawn);

        if (turnManager == null)
            turnManager = FindAnyObjectByType<TurnManager>();

        if (turnManager != null)
        {
            turnManager.StartMatch(player1.getplayerID());
        }
        else
        {
            Debug.LogError("StartupManager: No TurnManager found in scene! Falling back to PlayerPanel only.");
            if (panel != null) panel.SetTargetPlayer(player1.getplayerID());
        }
    }
}