using UnityEngine;
using UnityEngine.UI;

public class UnitCatalogUI : MonoBehaviour
{
    public static UnitCatalogUI Instance { get; private set; }

    [Header("Panel Reference")]
    public GameObject unitCatalogPanel;

    [Header("Active Unit Count Texts")]
    public Text total_active_archer_text;
    public Text total_active_swordman_text;
    public Text total_active_cavalry_text;

    public bool IsOpen => unitCatalogPanel != null && unitCatalogPanel.activeSelf;

    private StarterBuilding currentBuilding;
    private Player currentPlayer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (unitCatalogPanel != null)
        {
            unitCatalogPanel.SetActive(false);
        }
    }

    public void OpenPanel(StarterBuilding building)
    {
        currentBuilding = building;
        currentPlayer = PlayerManager.GetPlayerByID(building.PlayerID);

        if (unitCatalogPanel != null)
        {
            unitCatalogPanel.SetActive(true);
        }
        RefreshUI();
    }

    public void ClosePanel()
    {
        if (unitCatalogPanel != null)
        {
            unitCatalogPanel.SetActive(false);
        }
        currentBuilding = null;
        currentPlayer = null;
    }

    // --- Public Button Click Handlers (Linked to ButtonBehavior) ---

    public void OnClickAddArcher()   { RequestSpawnUnit(Unit.UnitTypeEnum.Archer); }
    public void OnClickRemoveArcher() { RequestRemoveUnit(Unit.UnitTypeEnum.Archer); }

    public void OnClickAddSwordsman()   { RequestSpawnUnit(Unit.UnitTypeEnum.Swordsman); }
    public void OnClickRemoveSwordsman() { RequestRemoveUnit(Unit.UnitTypeEnum.Swordsman); }

    public void OnClickAddCavalry()   { RequestSpawnUnit(Unit.UnitTypeEnum.Cavalry); }
    public void OnClickRemoveCavalry() { RequestRemoveUnit(Unit.UnitTypeEnum.Cavalry); }

    // --- Core Spawning & Removal Logic Utilizing Player Methods ---

    private void RequestSpawnUnit(Unit.UnitTypeEnum unitType)
    {
        if (currentPlayer == null || currentBuilding == null) return;

        // 1. Find a valid, walkable, empty adjacent spawn node around the building
        GridNode spawnNode = FindValidAdjacentSpawnNode();
        if (spawnNode == null)
        {
            Debug.LogWarning("Cannot spawn unit: No valid walkable and empty adjacent node found.");
            return;
        }

        // 2. Use Player's built-in method (handles resource checks, cost deduction, data tracking, and visual building manager spawn)
        bool success = currentPlayer.create_and_add_Unit(unitType, spawnNode);
        if (success)
        {
            Debug.Log($"{unitType} successfully created and added for Player {currentPlayer.getplayerID()} at ({spawnNode.X}, {spawnNode.Y})");
            RefreshUI();
        }
        else
        {
            Debug.Log("Failed to spawn unit: Insufficient resources or placement error.");
        }
    }

    private void RequestRemoveUnit(Unit.UnitTypeEnum unitType)
    {
        if (currentPlayer == null) return;

        // Use Player's built-in removal method (handles lowest-health priority, resource refunds, and UnitPlacement cleanup)
        bool success = currentPlayer.remove_and_delete_Unit(unitType);
        if (success)
        {
            Debug.Log($"{unitType} successfully removed and refunded.");
            RefreshUI();
        }
        else
        {
            Debug.Log("Failed to remove unit: No units of this type available.");
        }
    }

    // --- Helper: Find walkable, empty adjacent node (avoids spawning on top of the starter building) ---
    private GridNode FindValidAdjacentSpawnNode()
    {
        GridNode buildingNode = currentBuilding.getCurrentNode();
        if (buildingNode == null) return null;

        GridGenerator gridGen = FindAnyObjectByType<GridGenerator>();
        if (gridGen == null) return null;

        Vector3Int[] directions = new Vector3Int[]
        {
            new Vector3Int(0, 1, 0),   // Up
            new Vector3Int(1, 0, 0),   // Right
            new Vector3Int(0, -1, 0),  // Down
            new Vector3Int(-1, 0, 0)   // Left
        };

        foreach (var dir in directions)
        {
            Vector3Int neighborPos = new Vector3Int(buildingNode.X + dir.x, buildingNode.Y + dir.y, 0);
            GridNode node = gridGen.GetNodeFromPosition(neighborPos);

            // Verify node is walkable and empty
            if (node != null && node.isWalkable && !node.isUnitPresent)
            {
                return node;
            }
        }

        return null;
    }

    public void RefreshUI()
    {
        if (currentPlayer == null) return;

        int archerCount = 0;
        int swordsmanCount = 0;
        int cavalryCount = 0;

        foreach (var unit in currentPlayer.GetUnits())
        {
            if (unit == null) continue;
            switch (unit.getUnitType())
            {
                case Unit.UnitTypeEnum.Archer: archerCount++; break;
                case Unit.UnitTypeEnum.Swordsman: swordsmanCount++; break;
                case Unit.UnitTypeEnum.Cavalry: cavalryCount++; break;
            }
        }

        if (total_active_archer_text) total_active_archer_text.text = $"Active : {archerCount}";
        if (total_active_swordman_text) total_active_swordman_text.text = $"Active : {swordsmanCount}";
        if (total_active_cavalry_text) total_active_cavalry_text.text = $"Active : {cavalryCount}";

        PlayerStatusPanel statusPanel = FindAnyObjectByType<PlayerStatusPanel>();
        if (statusPanel != null)
        {
            statusPanel.UpdatePanel(currentPlayer);
        }
    }
}