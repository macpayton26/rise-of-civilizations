using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ResourceNode : MonoBehaviour
{
    [Header("Yield Settings")]
    public ResourceType resourceType;
    public int amountPerTurn = 5;

    [Header("Grid Position")]
    public Vector2Int gridCoordinates;

    // -1 represents uncaptured/neutral
    public int ownerPlayerID { get; private set; } = -1; 

    // Visual feedback for capturing
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Called when a unit steps on this node's tile
    public void CaptureNode(int newOwnerID, Color playerColor)
    {
        ownerPlayerID = newOwnerID;
        
        // Optional: Tint the sprite so the player knows they own it
        spriteRenderer.color = playerColor; 
        
        Debug.Log($"Node at {gridCoordinates} captured by Player {newOwnerID}");
    }

    // Returns the yield, but ONLY if a player owns it
    public IEnumerable<KeyValuePair<ResourceType, int>> GetYields()
    {
        if (ownerPlayerID != -1)
        {
            yield return new KeyValuePair<ResourceType, int>(resourceType, amountPerTurn);
        }
    }
}