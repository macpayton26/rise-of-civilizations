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

        if (total_active_archer_text == null) total_active_archer_text = FindChildText("total_active_archer_text");
        if (total_active_swordman_text == null) total_active_swordman_text = FindChildText("total_active_swordman_text");
        if (total_active_cavalry_text == null) total_active_cavalry_text = FindChildText("total_active_cavalry_text");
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

    // --- Button Click Handlers for Archer ---
    public void OnClickAddArcher()
    {
        SpawnUnit(Unit.UnitTypeEnum.Archer);
    }

    public void OnClickRemoveArcher()
    {
        RemoveUnit(Unit.UnitTypeEnum.Archer);
    }

    // --- Button Click Handlers for Swordsman ---
    public void OnClickAddSwordsman()
    {
        SpawnUnit(Unit.UnitTypeEnum.Swordsman);
    }

    public void OnClickRemoveSwordsman()
    {
        RemoveUnit(Unit.UnitTypeEnum.Swordsman);
    }

    // --- Button Click Handlers for Cavalry ---
    public void OnClickAddCavalry()
    {
        SpawnUnit(Unit.UnitTypeEnum.Cavalry);
    }

    public void OnClickRemoveCavalry()
    {
        RemoveUnit(Unit.UnitTypeEnum.Cavalry);
    }

    // --- Core Spawning & Removal Logic via UnitPlacement ---

    private void SpawnUnit(Unit.UnitTypeEnum unitType)
    {
        if (currentPlayer == null || currentBuilding == null) return;

        GridNode spawnNode = FindValidSpawnNode();
        if (spawnNode == null) return;

        UnitPlacement unitPlacement = FindFirstObjectByType<UnitPlacement>();
        if (unitPlacement != null)
        {
            // Use UnitPlacement to validate, check resources, and place the unit visually
            bool success = unitPlacement.PlaceUnit(unitType, spawnNode, currentPlayer.getplayerID());
            if (success)
            {
                // Ensure player data tracks the unit and deducts resources
                currentPlayer.create_and_add_Unit(unitType, spawnNode);
                RefreshUI();
            }
        }
    }

    private void RemoveUnit(Unit.UnitTypeEnum unitType)
    {
        if (currentPlayer == null) return;

        bool success = currentPlayer.remove_and_delete_Unit(unitType);
        if (success)
        {
            RefreshUI();
        }
    }

    private GridNode FindValidSpawnNode()
    {
        if (currentBuilding == null) return null;
        GridNode buildingNode = currentBuilding.getCurrentNode();
        if (buildingNode == null) return null;

        if (buildingNode.isWalkable && !buildingNode.isUnitPresent)
        {
            return buildingNode;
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

        PlayerStatusPanel statusPanel = FindFirstObjectByType<PlayerStatusPanel>();
        if (statusPanel != null)
        {
            statusPanel.UpdatePanel(currentPlayer);
        }
    }

    private Text FindChildText(string childName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name == childName)
            {
                return t.GetComponent<Text>();
            }
        }
        return null;
    }


}