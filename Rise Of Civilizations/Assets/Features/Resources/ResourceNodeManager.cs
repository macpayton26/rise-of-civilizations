using System.Collections.Generic;
using UnityEngine;

public class ResourceNodeManager : MonoBehaviour
{
    // Singleton for easy access from GridGenerator and TurnManager
    public static ResourceNodeManager Instance { get; private set; }

    [Header("Resource Node Prefabs")]
    public GameObject forestPrefab;
    public GameObject rockPrefab;

    [Header("Turn Settings")]
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private bool grantYieldsOnFirstTurn = false;

    [Header("Static POI Placements")]
    public List<Vector2Int> forestLocations;
    public List<Vector2Int> rockLocations;

    // The master list of tracked resource nodes for calculating income
    private List<ResourceNode> activeResourceNodes = new List<ResourceNode>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Called by the GridGenerator after the grid is fully initialized
    public void SpawnAllResources(GridGenerator gridGenerator)
    {
        SpawnPOIList(forestPrefab, forestLocations, gridGenerator);
        SpawnPOIList(rockPrefab, rockLocations, gridGenerator);
    }

    private void SpawnPOIList(GameObject prefab, List<Vector2Int> locations, GridGenerator gridGen)
    {
        if (prefab == null) return;

        foreach (Vector2Int coord in locations)
        {
            // Query the grid matrix for the specific node
            GridNode node = gridGen.GetNodeFromPosition(new Vector3Int(coord.x, coord.y, 0));

            // Verify the node exists, is walkable, and doesn't already have a POI[cite: 2]
            if (node != null && node.getWalkable() && !node.isOccupied)
            {
                // Instantiate exactly at the node's pre-calculated world position[cite: 2]
                GameObject spawnedPOI = Instantiate(prefab, node.WorldPosition, Quaternion.identity, this.transform);
                
                // Update the GridNode to hold this new GameObject[cite: 2]
                node.setPOI(spawnedPOI);

                // Register the node in the manager's tracking list for turn-based income
                ResourceNode resourceData = spawnedPOI.GetComponent<ResourceNode>();
                if (resourceData != null)
                {
                    resourceData.gridCoordinates = coord;
                    activeResourceNodes.Add(resourceData);
                }
            }
            else
            {
                Debug.LogWarning($"Skipped resource spawn at {coord}. Cell unwalkable or occupied.");
            }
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
        if (Instance == this)
            Instance = null;
    }

    private void HandleTurnStarted(int activePlayerId, int turnNumber)
    {
        if (turnNumber <= 1 && !grantYieldsOnFirstTurn)
            return;

        CollectYieldsForPlayer(activePlayerId);
    }

    public void CollectYieldsForPlayer(int playerId)
    {
        Player player = PlayerManager.GetPlayerByID(playerId);
        if (player == null)
            return;

        foreach (ResourceNode node in activeResourceNodes)
        {
            if (node == null || node.ownerPlayerID != playerId)
                continue;

            foreach (KeyValuePair<ResourceType, int> yield in node.GetYields())
            {
                player.AddResource(yield.Key, yield.Value);
            }
        }
    }
}