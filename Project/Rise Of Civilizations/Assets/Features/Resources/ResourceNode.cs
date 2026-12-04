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
    [Header("Ownership Visuals")]
    private SpriteRenderer spriteRenderer;
    [SerializeField] private SpriteRenderer workerRenderer;
    [SerializeField] private Sprite blueWorkerSprite;
    [SerializeField] private RuntimeAnimatorController blueWorkerController;
    [SerializeField] private Sprite redWorkerSprite;
    [SerializeField] private RuntimeAnimatorController redWorkerController;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateOwnershipVisuals();
    }

    // Called when a unit steps on this node's tile
    public void CaptureNode(int newOwnerID)
    {
        Player player = PlayerManager.GetPlayerByID(newOwnerID);

        if (player == null)
        {
            return;
        }

        if (ownerPlayerID == newOwnerID)
        {
            return;
        }

        ownerPlayerID = newOwnerID;

        player.AddResource(resourceType, 5); //grant 5 resources immediately upon capture
        UpdateOwnershipVisuals();

        // Optional: Tint the sprite so the player knows they own it
        //spriteRenderer.color = PlayerManager.GetPlayerByID(ownerPlayerID).GetPlayerColor(); 
        
        Debug.Log($"Node at {gridCoordinates} captured by {player.getUsername()} (ID: {ownerPlayerID})");
    }

    private void UpdateOwnershipVisuals()
    {
        spriteRenderer.color = Color.white;

        if (workerRenderer == null)
        {
            Debug.LogWarning(
                "Resource node has no worker renderer assigned.",
                this
            );
            return;
        }

        Sprite workerSprite = ownerPlayerID switch
        {
            1 => blueWorkerSprite,
            2 => redWorkerSprite,
            _ => null
        };

        if (workerSprite == null)
        {
            workerRenderer.gameObject.SetActive(false);
            return;
        }

        workerRenderer.sprite = workerSprite;
        workerRenderer.color = Color.white;

        Animator workerAnimator = workerRenderer.GetComponent<Animator>();

        if (workerAnimator != null)
        {
            workerAnimator.runtimeAnimatorController = ownerPlayerID switch
            {
                1 => blueWorkerController,
                2 => redWorkerController,
                _ => null
            };
        }

        workerRenderer.gameObject.SetActive(true);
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