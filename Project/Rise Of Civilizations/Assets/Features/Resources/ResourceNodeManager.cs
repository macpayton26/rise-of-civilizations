using System.Collections.Generic;
using UnityEngine;

public class ResourceNodeManager : MonoBehaviour
{
    // Singleton for easy access from GridGenerator and TurnManager
    public static ResourceNodeManager Instance { get; private set; }

    [Header("Resource Node Prefabs")]
    public GameObject forestPrefab;
    public GameObject rockPrefab;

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
}