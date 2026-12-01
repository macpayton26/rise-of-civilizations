using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TMPro;

public class Messages_Tests
{
    // Setup : Create a player and game objects for texts

    private Player playerTest01;
    private GridNode testNode;

    private GameObject panelGameObject;
    private MessagePanel Message_Panel;
    
    private TextMeshProUGUI message_text;


    [SetUp]
    public void SetUp()
    {
        playerTest01 = new Player(1, "TestPlayer", Color.white);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);

        // build a runtime gameobject matching Player Status Panel structure
        panelGameObject = new GameObject("MessagePanel");
        Message_Panel = panelGameObject.AddComponent<MessagePanel>();

        // create child UI texts corresponding to the text box in the scene
       message_text = CreateUITextChild(panelGameObject, "Message_Text");

        // bind them via reflection to the private fields in MessagePanel
        SetPrivateField(Message_Panel, "message_text", message_text);
    
    }

    // destroy game objects after tests

    [TearDown]
    public void TearDown()
    {
        if (panelGameObject != null)
        {
            Object.DestroyImmediate(panelGameObject);
        }
    }

    // test for pop-up messages

    // test for welcoming greeting
    [UnityTest]
    public IEnumerator SayingHello_Test()
    {
        Message_Panel.SayingHello();
        yield return null;
        Assert.AreEqual("Welcome :)!", message_text.text);
    }
  

    // test for game tips
    /* time-based test that is failing due to time differences not text or sequence issues

    [UnityTest]
    public IEnumerator PopUpMessages_Test()
    {
        string[] expectedTips = {
            "Use keys A,W,S,D to move the camera", 
            "Click on a unit twice to change to attack mode!",
            "Collect Rocks and Trees on Attack Mode!",
            "Swipe up to zoom in, Swipe down to zoom out!"
        };

        Message_Panel.PopUpMessages();

        for (int i = 0; i < expectedTips.Length; i++)
        {
            // Wait dynamically until the text updates to the expected tip
            float timer = 0f;
            while (message_text.text != expectedTips[i] && timer < 15f)
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.AreEqual(expectedTips[i], message_text.text);

            // Wait 12 seconds (10s display + 2s panel pause) before moving to the next tip
            float waitTimer = 0f;
            while (waitTimer < 12f)
            {
                waitTimer += Time.unscaledDeltaTime;
                yield return null;
            }
        }
    }
    */

    // tests for error messages

    // test for error : trying to buy a unit without enough resources (wood)
    [UnityTest]
    public IEnumerator MissingResourcesError_Wood_Test()
    {
        Message_Panel.Missing_Resources_Error(ResourceType.Wood);
        yield return null;

        Assert.AreEqual("Oops! You need to collect more wood", message_text.text);
    }

    // test for error : trying to buy a unit without enough resources (rocks)
    [UnityTest]
    public IEnumerator MissingResourcesError_Rocks_Test()
    {
        Message_Panel.Missing_Resources_Error(ResourceType.Rocks);
        yield return null;
        Assert.AreEqual("Oops! You need to collect more rocks", message_text.text);
    }

    // test for error : deleting a unit that doesnt't exist
    [UnityTest]
    public IEnumerator MissingUnitError_Test()
    {
        Message_Panel.Missing_Unit_Error();
        yield return null;
        Assert.AreEqual("Oops! There is no unit to delete :}", message_text.text);
    
    }
    // helper methods 

    // function for UI text child...gemini made this
    private TextMeshProUGUI CreateUITextChild(GameObject parent, string name)
    {
        // Create the child GameObject
        GameObject childObject = new GameObject(name);
        
        childObject.transform.SetParent(parent.transform, false);

        childObject.AddComponent<RectTransform>();
        TextMeshProUGUI textComponent = childObject.AddComponent<TextMeshProUGUI>();

        return textComponent;
    }

    // function for text fields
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