using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class Player_status_panel_tests
{
    
    private Player playerTest01;
    private GridNode testNode;

    private GameObject panelGameObject;
    private PlayerStatusPanel statusPanel;
    
    private Text usernameRankText;
    private Text woodText;
    private Text rockText;

   [SetUp]
    public void SetUp()
    {
        playerTest01 = new Player(4,"TestPlayer", Color.white);
        testNode = new GridNode(0,0, Vector3.zero, TerrainType.Grass);

        // build a runtime gameobject matching PLayer Status Panel structure
        panelGameObject = new GameObject("PlayerStatusPanel");
        statusPanel = panelGameObject.AddComponent<PlayerStatusPanel>();

        // create child UI texts correspoding to text boxex in the player status panel
        usernameRankText = CreateUITextChild(panelGameObject, "username_and_rank");
        woodText = CreateUITextChild(panelGameObject, "wood_amount");
        rockText = CreateUITextChild(panelGameObject, "rocks_amount");

        // bind them
        SetPrivateField(statusPanel, "username_and_rank_text", usernameRankText);
        SetPrivateField(statusPanel, "wood_amount_text", woodText);
        SetPrivateField(statusPanel, "rocks_amount_text", rockText);

    
    }

    [TearDown]
    public void TearDown()
    {
        if (panelGameObject != null)
        {
            Object.DestroyImmediate(panelGameObject);
        }
    }

    // adding values to player test and check panel
    [UnityTest]
    public IEnumerator UpdatePanel_ReflectsCustomPlayerValues01()
    {
        playerTest01.setRank("Veteran");
        playerTest01.AddResource(ResourceType.Wood, 150);
        playerTest01.AddResource(ResourceType.Rocks, 75);

        statusPanel.UpdatePanel(playerTest01);
        yield return null; 

        Assert.AreEqual("TestPlayer \n<size=35%>Veteran</size>", usernameRankText.text);
        Assert.AreEqual("150", woodText.text);
        Assert.AreEqual("75", rockText.text);
    }

    public IEnumerator UpdatePanel_ReflectsCustomPlayerValues02()
    {
        playerTest01.setRank("Noob");
        playerTest01.AddResource(ResourceType.Wood, 30);
        playerTest01.AddResource(ResourceType.Rocks, 40);

        statusPanel.UpdatePanel(playerTest01);
        yield return null; 

        Assert.AreEqual("TestPlayer \n<size=35%>Noob</size>", usernameRankText.text);
        Assert.AreEqual("30", woodText.text);
        Assert.AreEqual("40", rockText.text);
    }

    [UnityTest]
    public IEnumerator UpdatePanel_AfterBuildingUnit_UpdatesResourcesOnPanel()
    {
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);

        // Act: Create unit using your testNode and update panel
        bool unitCreated = playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        statusPanel.UpdatePanel(playerTest01);
        yield return null;

        Assert.IsTrue(unitCreated, "Unit should be successfully created.");
        Assert.AreEqual("7", woodText.text, "Wood should drop from 10 to 7.");
        Assert.AreEqual("7", rockText.text, "Rocks should drop from 10 to 7.");
    }

    [Test]
    public void UpdatePanel_NullPlayer_DoesNotCrash()
    {
        Assert.DoesNotThrow(() => statusPanel.UpdatePanel(null));
    }

    // --- Helper Methods ---

    private Text CreateUITextChild(GameObject parent, string childName)
    {
        GameObject child = new GameObject(childName);
        child.transform.SetParent(parent.transform);
        return child.AddComponent<Text>();
    }

    private void SetPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(target, value);
        }
        else
        {
            Debug.LogError($"Could not find private field '{fieldName}' on '{target.GetType().Name}'. Check your spelling or field names!");
        }
    }
    
}
