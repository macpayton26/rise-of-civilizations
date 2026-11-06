using UnityEngine;

public class StarterBuilding : BuildingBase
{
    // [Header("Building Stats")]
    // public int maxLevel = 3;
    // public int currentLevel = 1;
    // public int PlayerID;

    [Header("Starter House Settings")]
    public int advProductionPerTurn = 1;
    
    [Header("Upgrade Visuals")]
    [Tooltip("Assign sprites for Level 1, Level 2, Level 3, etc.")]
    public Sprite[] levelSprites;
    
    public override void InitializeBuilding(GridNode node, int PlayerID)
    {
        this.PlayerID = PlayerID;
        base.InitializeBuilding(node, PlayerID);
        UpdateVisuals();

    }

    // Triggers when the building GameObject is clicked (requires a Collider2D on the building)
    private void OnMouseDown()
    {
        if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OpenPanel(this);
        }
        else
        {
            Debug.Log("UnitCatalogUI instance not found in scene!");
        }
    }
    
    public override void OnTurn()
    {
        int totalAdvProduced = advProductionPerTurn * currentLevel;
        Debug.Log($"{buildingName} (Lvl {currentLevel}) produced {totalAdvProduced} Advancement Points!");
        // Add to player advancement points here
    }

    public override void Upgrade()
    {
        if (currentLevel >= maxLevel)
        {
            Debug.LogWarning($"{buildingName} is already at max level!");
            return;
        }

        currentLevel++;
        advProductionPerTurn += 1; // Scaling stat increase
        UpdateVisuals();

        Debug.Log($"{buildingName} upgraded to Level {currentLevel}!");
    }

    private void UpdateVisuals()
    {
        int spriteIndex = currentLevel - 1;
        if (levelSprites != null && spriteIndex < levelSprites.Length && levelSprites[spriteIndex] != null)
        {
            spriteRenderer.sprite = levelSprites[spriteIndex];
        }
    }
}