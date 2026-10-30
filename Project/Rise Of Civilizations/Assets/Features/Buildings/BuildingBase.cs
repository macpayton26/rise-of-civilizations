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
    public event Action<int, int> HealthChanged;
    [SerializeField] private UnitHealthBar healthBar;

    protected virtual void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 5; // 2D graphics layering
    }

    public virtual void InitializeBuilding(GridNode node, int PlayerID)
    {
        this.gridNode = node;
        this.PlayerID = PlayerID;
        node.setPlacedBuilding(this);
        gridCoordinates = new Vector3Int(node.X, node.Y, 0);
        transform.position = node.WorldPosition;
        currentHealth = maxHealth;
        spriteRenderer.color = PlayerManager.GetPlayerByID(PlayerID).GetPlayerColor();
        if (healthBar != null)
        {
            healthBar.UpdateHealth(currentHealth, maxHealth);
            HealthChanged += healthBar.UpdateHealth;
        }

    }

    // Called when an enemy attacks this building
    public virtual void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        HealthChanged?.Invoke(currentHealth, maxHealth);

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

        if (gridNode != null)
        {
            if (gridNode.placedBuilding == this)
            {
                gridNode.setPlacedBuilding(null);
            }
            gridNode = null;
        }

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

    internal GridNode getCurrentNode()
    {
        return this.gridNode;
    }

    internal int getCurrentHealth()
    {
        return this.currentHealth;
    }

    public abstract void OnTurn();
    public abstract void Upgrade();
    public virtual void OnDestroy()
    {
        if (healthBar != null)
        {
            HealthChanged -= healthBar.UpdateHealth;
        }
    }
}