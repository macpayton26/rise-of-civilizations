using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class UnitCatalogTextTest
{
    private Player player;
    private GridNode testNode;

    private GameObject catalogPanelObj;
    private UnitCatalogUI catalogUI;

    private Text archerCountText;
    private Text swordmanCountText;
    private Text cavalryCountText;
    
    [SetUp]
    public void SetUp()
    {
        player = new Player(1, "TextTestPlayer", Color.blue);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);

        // Setup Unit Catalog Panel and UI text components
        catalogPanelObj = new GameObject("UnitCatalogPanel");
        catalogUI = catalogPanelObj.AddComponent<UnitCatalogUI>();

        archerCountText = CreateUITextChild(catalogPanelObj, "total_active_archer_text");
        swordmanCountText = CreateUITextChild(catalogPanelObj, "total_active_swordman_text");
        cavalryCountText = CreateUITextChild(catalogPanelObj, "total_active_cavalry_text");

        // Bind fields to UnitCatalogUI
        SetField(catalogUI, "total_active_archer_text", archerCountText);
        SetField(catalogUI, "total_active_swordman_text", swordmanCountText);
        SetField(catalogUI, "total_active_cavalry_text", cavalryCountText);

        // Inject player into UnitCatalogUI
        SetField(catalogUI, "currentPlayer", player);
    }

    [TearDown]
    public void TearDown()
    {
        if (catalogPanelObj != null)
        {
            Object.DestroyImmediate(catalogPanelObj);
        }
    }

    [UnityTest]
    public IEnumerator Test_AddArcher()
    {
        player.AddResource(ResourceType.Wood,6);
        player.AddResource(ResourceType.Rocks, 6);

        AddTestUnit(Unit.UnitTypeEnum.Archer);
        catalogUI.RefreshUI();
        yield return null;

        Assert.AreEqual("Active : 1", archerCountText.text);
        Assert.AreEqual(1, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_Remove_Archer()
    {
        player.AddResource(ResourceType.Wood, 6);
        player.AddResource(ResourceType.Rocks, 6);
        AddTestUnit(Unit.UnitTypeEnum.Archer);

        player.remove_and_delete_Unit(Unit.UnitTypeEnum.Archer);
        catalogUI.RefreshUI();
        yield return null;

        Assert.AreEqual("Active : 0", archerCountText.text);
        Assert.AreEqual(0, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_Swordsman()
    {
        player.AddResource(ResourceType.Wood, 6);
        player.AddResource(ResourceType.Rocks, 6);

        AddTestUnit(Unit.UnitTypeEnum.Swordsman);
        catalogUI.RefreshUI();
        yield return null;

        Assert.AreEqual("Active : 1", swordmanCountText.text);
        Assert.AreEqual(1, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_RemoveSwordsman()
    {
        player.AddResource(ResourceType.Wood, 6);
        player.AddResource(ResourceType.Rocks, 6);
        AddTestUnit(Unit.UnitTypeEnum.Swordsman);

        player.remove_and_delete_Unit(Unit.UnitTypeEnum.Swordsman);
        catalogUI.RefreshUI();
        yield return null;

        Assert.AreEqual("Active : 0", swordmanCountText.text);
        Assert.AreEqual(0, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_AddCavalry()
    {
        player.AddResource(ResourceType.Wood, 6);
        player.AddResource(ResourceType.Rocks, 6);

        AddTestUnit(Unit.UnitTypeEnum.Cavalry);
        catalogUI.RefreshUI();
        yield return null;

        Assert.AreEqual("Active : 1", cavalryCountText.text);
        Assert.AreEqual(1, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_RemoveCalvary()
    {
        player.AddResource(ResourceType.Wood, 6);
        player.AddResource(ResourceType.Rocks, 6);
        AddTestUnit(Unit.UnitTypeEnum.Cavalry);

        player.remove_and_delete_Unit(Unit.UnitTypeEnum.Cavalry);
        catalogUI.RefreshUI();
        yield return null;

        Assert.AreEqual("Active : 0", cavalryCountText.text);
        Assert.AreEqual(0, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_AddArcher_NotEnoughResources_NoChange()
    {
        // Ensure player has 0 resources for this test
        int currentWood = player.GetResource(ResourceType.Wood);
        int currentRocks = player.GetResource(ResourceType.Rocks);
        if (currentWood > 0) player.TrySpendResources(new System.Collections.Generic.Dictionary<ResourceType, int> { { ResourceType.Wood, currentWood } });
        if (currentRocks > 0) player.TrySpendResources(new System.Collections.Generic.Dictionary<ResourceType, int> { { ResourceType.Rocks, currentRocks } });

        bool success = player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        catalogUI.RefreshUI();
        yield return null;

        Assert.IsFalse(success);
        Assert.AreEqual("Active : 0", archerCountText.text);
        Assert.AreEqual(0, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_RemoveCavalry_InsufficientUnits_NoChange()
    {
        bool success = player.remove_and_delete_Unit(Unit.UnitTypeEnum.Cavalry);
        catalogUI.RefreshUI();
        yield return null;

        Assert.IsFalse(success);
        Assert.AreEqual("Active : 0", cavalryCountText.text);
        Assert.AreEqual(0, player.getTotalUnits());
    }

    // --- Helper Methods ---

    private void AddTestUnit(Unit.UnitTypeEnum unitType)
    {
        player.create_and_add_Unit(unitType, testNode);
        var units = player.GetUnits();
        if (units != null && units.Length > 0)
        {
            var unit = units[units.Length - 1];
            if (unit.getMoveUnit() == null)
            {
                GameObject unitObj = new GameObject("TestUnitObject");
                MoveUnit moveUnit = unitObj.AddComponent<MoveUnit>();
                moveUnit.setUnit(unit);
                unit.setMoveUnit(moveUnit);
                testNode.setOccupyingUnit(unit);
            }
        }
    }

    private Text CreateUITextChild(GameObject parent, string childName)
    {
        GameObject child = new GameObject(childName);
        child.transform.SetParent(parent.transform);
        return child.AddComponent<Text>();
    }

    private void SetField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(target, value);
        }
        else
        {
            Debug.LogError($"Could not find field '{fieldName}' on '{target.GetType().Name}'.");
        }
    }
}
