// Stephanie Beltran
// Game Manager updates data of a singular game object and handles world spawning
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Settings")]
    public int startingWood = 20;
    public int startingRocks = 20;

    [Header("Unit Prefabs (Visuals)")]
    public GameObject swordsmanPrefab;
    public GameObject archerPrefab;
    public GameObject cavalryPrefab;

    private Game currentGame;
    private Player activePlayer;
    private bool play = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        CreateAndInitializeGame();
    }

    void Update()
    {
        if (play && currentGame != null)
        {
            currentGame.UpdateTime(Time.deltaTime);
        }
    }

    public void CreateAndInitializeGame()
    {
        int generatedID = Random.Range(100000000, 999999999);
        currentGame = new Game(generatedID, 1, "MapGridScene");
        play = true;

        activePlayer = new Player(4, "TestPlayer", Color.blue);
        activePlayer.AddResource(ResourceType.Wood, startingWood);
        activePlayer.AddResource(ResourceType.Rocks, startingRocks);

        Debug.Log($"Game Initialized! ID: {generatedID}. Player '{activePlayer.getUsername()}' created with starting resources.");
    }

    public GameObject SpawnUnitVisual(Unit unit, GridNode targetNode)
    {
        GameObject prefabToSpawn = GetPrefabForUnitType(unit.getUnitType());
        if (prefabToSpawn == null)
        {
            Debug.LogWarning($"No visual prefab assigned for unit type: {unit.getUnitTypeString()}");
            return null;
        }

        GameObject unitObj = Instantiate(prefabToSpawn, targetNode.WorldPosition, Quaternion.identity);
        
        SpriteRenderer sr = unitObj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {

            sr.color = activePlayer.GetPlayerColor();
        }

        Debug.Log($"Spawned visual {unit.getUnitTypeString()} at Grid ({targetNode.X}, {targetNode.Y})");
        return unitObj;
    }

    private GameObject GetPrefabForUnitType(Unit.UnitTypeEnum type)
    {
        switch (type)
        {
            case Unit.UnitTypeEnum.Swordsman: return swordsmanPrefab;
            case Unit.UnitTypeEnum.Archer: return archerPrefab;
            case Unit.UnitTypeEnum.Cavalry: return cavalryPrefab;
            default: return null;
        }
    }

    public Player GetActivePlayer() => activePlayer;
}