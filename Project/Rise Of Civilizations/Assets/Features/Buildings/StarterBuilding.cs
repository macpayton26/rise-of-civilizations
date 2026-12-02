using UnityEngine;

public class StarterBuilding : BuildingBase
{
    // [Header("Building Stats")]
    // public int maxLevel = 3;
    // public int currentLevel = 1;
    // public int PlayerID;

    [Header("Starter House Settings")]
    public int advProductionPerTurn = 1;
    
    [Header("Player Building Visuals")]
    [SerializeField] private Sprite blueBarracks;
    [SerializeField] private Sprite redBarracks;

    [Header("Upgrade Visuals")]
    [Tooltip("Assign sprites for Player 1 for Level 1, Level 2, Level 3, etc.")]
    [SerializeField] private Sprite[] blueLevelSprites;
    [Tooltip("Assign sprites for Player 2 for Level 1, Level 2, Level 3, etc.")]
    [SerializeField] private Sprite[] redLevelSprites;

    
    public override void InitializeBuilding(GridNode node, int PlayerID)
    {
        this.PlayerID = PlayerID;
        base.InitializeBuilding(node, PlayerID);
        UpdateVisuals();

    }

    // Triggers when the building GameObject is clicked (requires a Collider2D on the building)
    private void OnMouseDown()
    {
        /*
        if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OpenPanel(this);
        }
        else
        {
            Debug.Log("UnitCatalogUI instance not found in scene!");
        */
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
        Sprite selectedSprite = PlayerID switch
        {
            1 => blueBarracks,
            2 => redBarracks,
            _ => null
        };

        Sprite[] ownerLevelSprites = PlayerID switch
        {
            1 => blueLevelSprites,
            2 => redLevelSprites,
            _ => null
        };

        int spriteIndex = currentLevel - 1;

        if (ownerLevelSprites != null &&
            spriteIndex >= 0 &&
            spriteIndex < ownerLevelSprites.Length &&
            ownerLevelSprites[spriteIndex] != null
        )
        {
            selectedSprite = ownerLevelSprites[spriteIndex];
        }

        if (selectedSprite == null)
        {
            Debug.LogWarning(
                $"No barracks sprite assigned for player ID {PlayerID}, level {currentLevel}",
                this
            );
            return;
        }

        spriteRenderer.sprite = selectedSprite;
        spriteRenderer.color = Color.white;
    }
}