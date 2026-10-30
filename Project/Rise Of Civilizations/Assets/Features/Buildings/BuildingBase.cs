using UnityEngine;
using System;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class BuildingBase : MonoBehaviour
{
    [Header("Base Info")]
    public string buildingName = "Base Building";
    public int currentLevel = 1;
    public int maxLevel = 3;
    public int PlayerID; // ID of the player who owns this building

    [Header("Placement Data")]
    public Vector3Int gridCoordinates;
    private GridNode gridNode;

    [Header("Health & Combat")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Costs & Refunds")]
    public int baseMaterialsCost = 5;
    public int upgradeMaterialsCost = 10;
    [Range(0f, 1f)] public float deconstructRefundPercent = 0.5f; // 50% refund

    protected SpriteRenderer spriteRenderer; // Sprite for 2D graphics

    // Event fired when destroyed (notifies BuildingManager)
    public event Action<BuildingBase, bool> OnBuildingDestroyed; // bool = isDeconstructedByPlayer

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 5; // 2D graphics layering
    }

    public virtual void InitializeBuilding(GridNode node, int PlayerID)
    {
        this.gridNode = node;
        this.PlayerID = PlayerID;
        gridCoordinates = new Vector3Int(node.X, node.Y, 0);
        transform.position = node.WorldPosition;
        currentHealth = maxHealth;
        spriteRenderer.color = PlayerManager.GetPlayerByID(PlayerID).GetPlayerColor();
    }

    // Called when an enemy attacks this building
    public virtual void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log($"{buildingName} took {damageAmount} damage! Current HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            DestroyBuilding(isDeconstructedByPlayer: false);
        }
    }

    // Called when player voluntarily clicks "Deconstruct / Demolish"
    public virtual void Deconstruct()
    {
        int refundAmount = Mathf.RoundToInt(baseMaterialsCost * deconstructRefundPercent);
        Debug.Log($"Deconstructed {buildingName}! Refunded {refundAmount} materials.");
        
        // TODO: Add refundAmount to Player's Resource Manager here

        DestroyBuilding(isDeconstructedByPlayer: true);
    }

    // Master destruction method
    protected virtual void DestroyBuilding(bool isDeconstructedByPlayer)
    {
        // 1. Notify BuildingManager to free up the grid cell
        OnBuildingDestroyed?.Invoke(this, isDeconstructedByPlayer);

        // 2. Play destruction effect or spawn rubble/ruins
        if (isDeconstructedByPlayer)
        {
            // Spawn clean dismantle particles / audio
        }
        else
        {
            // Spawn explosion / fire particles / rubble sprite
        }

        // 3. Destroy GameObject
        Destroy(gameObject);
    }

    public abstract void OnTurn();
    public abstract void Upgrade();
}