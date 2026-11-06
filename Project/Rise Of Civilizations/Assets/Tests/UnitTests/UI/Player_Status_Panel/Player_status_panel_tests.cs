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
    
    private Text usernameText;
    private Text rankText;
    private Text woodText;
    private Text rockText;

    [SetUp]
    public void SetUp()
    {
        playerTest01 = new Player(4, "TestPlayer", Color.white);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);

        // build a runtime gameobject matching Player Status Panel structure
        panelGameObject = new GameObject("PlayerStatusPanel");
        statusPanel = panelGameObject.AddComponent<PlayerStatusPanel>();

        // create child UI texts corresponding to your exact hierarchy
        usernameText = CreateUITextChild(panelGameObject, "username_text");
        rankText = CreateUITextChild(panelGameObject, "rank_text");
        woodText = CreateUITextChild(panelGameObject, "wood_amount_text");
        rockText = CreateUITextChild(panelGameObject, "rocks_amount_text");

        // bind them via reflection to the private fields in PlayerStatusPanel
        SetPrivateField(statusPanel, "username_text", usernameText);
        SetPrivateField(statusPanel, "rank_text", rankText);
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

    [UnityTest]
    public IEnumerator UpdatePanel_ReflectsCustomPlayerValues01()
    {
        playerTest01.setRank("Veteran");
        playerTest01.AddResource(ResourceType.Wood, 150);
        playerTest01.AddResource(ResourceType.Rocks, 75);

        statusPanel.UpdatePanel(playerTest01);
        yield return null; 

        Assert.AreEqual("TestPlayer", usernameText.text);
        Assert.AreEqual("Veteran", rankText.text);
        Assert.AreEqual("150", woodText.text);
        Assert.AreEqual("75", rockText.text);
    }

    [UnityTest]
    public IEnumerator UpdatePanel_ReflectsCustomPlayerValues02()
    {
        playerTest01.setRank("Noob");
        playerTest01.AddResource(ResourceType.Wood, 30);
        playerTest01.AddResource(ResourceType.Rocks, 40);

        statusPanel.UpdatePanel(playerTest01);
        yield return null; 

        Assert.AreEqual("TestPlayer", usernameText.text);
        Assert.AreEqual("Noob", rankText.text);
        Assert.AreEqual("30", woodText.text);
        Assert.AreEqual("40", rockText.text);
    }

    [UnityTest]
    public IEnumerator UpdatePanel_AfterBuildingUnit_UpdatesResourcesOnPanel()
    {
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);

        // Spend resources directly for unit testing purposes
        bool resourcesSpent = playerTest01.TrySpendResources(Player.SwordsmanCost);
        statusPanel.UpdatePanel(playerTest01);
        yield return null;

        Assert.IsTrue(resourcesSpent, "Resources should be successfully spent.");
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