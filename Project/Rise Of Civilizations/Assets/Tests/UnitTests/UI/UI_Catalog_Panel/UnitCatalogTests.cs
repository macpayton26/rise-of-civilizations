using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class UnitCatalogTests
{
    private Player player;
    private GridNode testNode;

    private GameObject catalogPanelObj;
    private UnitCatalogUI catalogUI;

    private GameObject statusPanelObj;
    private PlayerStatusPanel statusPanel;

    private Text archerCountText;
    private Text swordmanCountText;
    private Text cavalryCountText;

    private Text usernameText;
    private Text rankText;
    private Text woodText;
    private Text rockText;

    [SetUp]
    public void SetUp()
    {
        player = new Player(1, "GeneralTestPlayer", Color.red);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);

        catalogPanelObj = new GameObject("UnitCatalogPanel");
        catalogUI = catalogPanelObj.AddComponent<UnitCatalogUI>();

        archerCountText = CreateUITextChild(catalogPanelObj, "total_active_archer_text");
        swordmanCountText = CreateUITextChild(catalogPanelObj, "total_active_swordman_text");
        cavalryCountText = CreateUITextChild(catalogPanelObj, "total_active_cavalry_text");

        SetField(catalogUI, "total_active_archer_text", archerCountText);
        SetField(catalogUI, "total_active_swordman_text", swordmanCountText);
        SetField(catalogUI, "total_active_cavalry_text", cavalryCountText);

        statusPanelObj = new GameObject("PlayerStatusPanel");
        statusPanel = statusPanelObj.AddComponent<PlayerStatusPanel>();

        usernameText = CreateUITextChild(statusPanelObj, "username_text");
        rankText = CreateUITextChild(statusPanelObj, "rank_text");
        woodText = CreateUITextChild(statusPanelObj, "wood_amount_text");
        rockText = CreateUITextChild(statusPanelObj, "rocks_amount_text");

        SetField(statusPanel, "username_text", usernameText);
        SetField(statusPanel, "rank_text", rankText);
        SetField(statusPanel, "wood_amount_text", woodText);
        SetField(statusPanel, "rocks_amount_text", rockText);
    }

    [TearDown]
    public void TearDown()
    {
        if (catalogPanelObj != null) Object.DestroyImmediate(catalogPanelObj);
        if (statusPanelObj != null) Object.DestroyImmediate(statusPanelObj);
    }

    [UnityTest]
    public IEnumerator InitialState_ZeroResourcesAndZeroUnits()
    {
        statusPanel.UpdatePanel(player);
        catalogUI.RefreshUI();
        yield return null;

        Assert.AreEqual(0, player.getTotalUnits());
        Assert.AreEqual("0", woodText.text);
        Assert.AreEqual("0", rockText.text);
        Assert.AreEqual("Active : 0", swordmanCountText.text);
    }

    [UnityTest]
    public IEnumerator AddUnit_WithSufficientResources_SpawnsSuccessfullyAndUpdatesUI()
    {
        player.AddResource(ResourceType.Wood, 10);
        player.AddResource(ResourceType.Rocks, 10);

        bool success = player.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        
        SetField(catalogUI, "currentPlayer", player);
        catalogUI.RefreshUI();
        statusPanel.UpdatePanel(player);

        yield return null;

        Assert.IsTrue(success);
        Assert.AreEqual(1, player.getTotalUnits());
        Assert.AreEqual("7", woodText.text);
        Assert.AreEqual("7", rockText.text);
        Assert.AreEqual("Active : 1", swordmanCountText.text);
    }

    [UnityTest]
    public IEnumerator AddUnit_OnOccupiedNode_Fails()
    {
        player.AddResource(ResourceType.Wood, 20);
        player.AddResource(ResourceType.Rocks, 20);

        bool firstSpawn = player.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        Assert.IsTrue(firstSpawn);

        bool secondSpawn = player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        yield return null;

        Assert.IsFalse(secondSpawn, "Unit should not spawn on a node that is already occupied.");
    }

    [UnityTest]
    public IEnumerator RemoveUnit_RemovesArmyAndRefundsResources()
    {
        player.AddResource(ResourceType.Wood, 20);
        player.AddResource(ResourceType.Rocks, 20);
        
        player.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode);
        Assert.AreEqual(1, player.getTotalUnits());

        bool removed = player.remove_and_delete_Unit(Unit.UnitTypeEnum.Cavalry);

        SetField(catalogUI, "currentPlayer", player);
        catalogUI.RefreshUI();
        statusPanel.UpdatePanel(player);
        yield return null;

        Assert.IsTrue(removed);
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.AreEqual("20", woodText.text);
        Assert.AreEqual("20", rockText.text);
        Assert.AreEqual("Active : 0", cavalryCountText.text);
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