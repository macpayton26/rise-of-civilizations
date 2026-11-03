using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UnitCatalogUI : MonoBehaviour
{
    public static UnitCatalogUI Instance;

    [Header("UI Panel Reference")]
    public GameObject catalogPanel;

    [Header("Archer Row UI")]
    public Text archerCountText;
    public Text archerLevelText;

    [Header("Swordsman Row UI")]
    public Text swordsmanCountText;
    public Text swordsmanLevelText;

    [Header("Cavalry Row UI")]
    public Text cavalryCountText;
    public Text cavalryLevelText;

    private StarterBuilding activeBuilding;
    private Player owningPlayer;

    private Dictionary<Unit.UnitTypeEnum, int> unitLevels = new Dictionary<Unit.UnitTypeEnum, int>()
    {
        { Unit.UnitTypeEnum.Archer, 1 },
        { Unit.UnitTypeEnum.Swordsman, 1 },
        { Unit.UnitTypeEnum.Cavalry, 1 }
    };

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (catalogPanel != null) catalogPanel.SetActive(false);
    }

    public void OpenPanel(StarterBuilding building)
    {
        activeBuilding = building;
        owningPlayer = PlayerManager.GetPlayerByID(building.PlayerID);
        
        if (catalogPanel != null) catalogPanel.SetActive(true);
        RefreshUI();
    }

    public void ClosePanel()
    {
        if (catalogPanel != null) catalogPanel.SetActive(false);
    }

    public void RefreshUI()
    {
        if (owningPlayer == null) return;

        int archerCount = GetUnitCountOfType(Unit.UnitTypeEnum.Archer);
        int swordsmanCount = GetUnitCountOfType(Unit.UnitTypeEnum.Swordsman);
        int cavalryCount = GetUnitCountOfType(Unit.UnitTypeEnum.Cavalry);

        if (archerCountText) archerCountText.text = $"In-Map: {archerCount}";
        if (archerLevelText) archerLevelText.text = $"Level: {unitLevels[Unit.UnitTypeEnum.Archer]}";

        if (swordsmanCountText) swordsmanCountText.text = $"In-Map: {swordsmanCount}";
        if (swordsmanLevelText) swordsmanLevelText.text = $"Level: {unitLevels[Unit.UnitTypeEnum.Swordsman]}";

        if (cavalryCountText) cavalryCountText.text = $"In-Map: {cavalryCount}";
        if (cavalryLevelText) cavalryLevelText.text = $"Level: {unitLevels[Unit.UnitTypeEnum.Cavalry]}";
    }

    public void OnClickAddUnit(string unitTypeStr)
    {
        Unit.UnitTypeEnum unitType = ParseUnitType(unitTypeStr);
        if (owningPlayer == null || activeBuilding == null) return;

        // Spawns on the building's current node (or you can use an adjacent neighbor finder)
        bool success = owningPlayer.create_and_add_Unit(unitType, activeBuilding.getCurrentNode());
        if (success)
        {
            Debug.Log($"Successfully bought and spawned {unitType}!");
            RefreshUI();
        }
        else
        {
            Debug.Log($"Failed to spawn {unitType}. Check your resources!");
        }
    }

    public void OnClickUpgradeUnit(string unitTypeStr)
    {
        Unit.UnitTypeEnum unitType = ParseUnitType(unitTypeStr);
        unitLevels[unitType]++;
        Debug.Log($"{unitType} upgraded to Level {unitLevels[unitType]}!");
        RefreshUI();
    }

    private int GetUnitCountOfType(Unit.UnitTypeEnum type)
    {
        int count = 0;
        foreach (var unit in owningPlayer.GetUnits())
        {
            if (unit != null && unit.getUnitType() == type) count++;
        }
        return count;
    }

    private Unit.UnitTypeEnum ParseUnitType(string typeStr)
    {
        switch (typeStr.ToLower())
        {
            case "archer": return Unit.UnitTypeEnum.Archer;
            case "cavalry": return Unit.UnitTypeEnum.Cavalry;
            default: return Unit.UnitTypeEnum.Swordsman;
        }
    }
}