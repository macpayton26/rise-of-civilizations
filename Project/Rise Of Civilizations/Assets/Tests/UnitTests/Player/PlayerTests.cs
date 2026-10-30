// Stephanie Beltran
// This file testing the functionality of a player class and it's methods

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PlayerTests 
{
    private Player playerTest01 = null;
    private GridNode testNode = null;


    [SetUp]
    // creating a player class object 
    public void CreatePlayer()
    {
        playerTest01 = new Player(4, "TestPlayer", Color.white);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
    }

    // check if the initialized data fields are correct
    // id / status / totalwood / totalrocks / total units
    [Test]
    public void initializingPlayers(){
        Assert.That(playerTest01.getplayerID(), Is.EqualTo(4));
        // Assert.AreEqual(4, playerTest01.getPlayerId)
        Assert.That(playerTest01.getisActive(), Is.EqualTo(false));
        Assert.That(playerTest01.GetResource(ResourceType.Wood), Is.EqualTo(0));
        Assert.That(playerTest01.GetResource(ResourceType.Rocks), Is.EqualTo(0));
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(0));
        //Assert.That(playerTest01.getUnits(), Is.EqualTo(null));
      
    }
    
    // adding resources
    [Test]
    public void AddingRocks() {
        playerTest01.AddResource(ResourceType.Rocks, 20);
        Assert.That(playerTest01.GetResource(ResourceType.Rocks), Is.EqualTo(20)); // Fixed expected value from 10 to 20
    }

    [Test]
    public void AddingWood() {
        playerTest01.AddResource(ResourceType.Wood, 15);
        Assert.That(playerTest01.GetResource(ResourceType.Wood), Is.EqualTo(15));
    }

    // Deprecated: resources are only subtracted when player spends them to buy units or buildings, so this test is no longer relevant
    
    // Testing resource removal (calling removeResource instead of addResource)
    // [Test]
    // public void RemovingRocks() {
    //     playerTest01.add_or_sub_resources('+', 'r', 20);
    //     Assert.That(playerTest01.add_or_sub_resources('-', 'r', 5), Is.EqualTo(true));
    //     Assert.That(playerTest01.GetResource(ResourceType.Rocks), Is.EqualTo(15));
    // }

    // [Test]
    // public void RemovingWoodNegativeBalance() {
    //     playerTest01.add_or_sub_resources('+', 'w', 5);
        
    //     // Testing subtraction via add_or_sub_resources (or removeResource if you kept it)
    //     Assert.That(playerTest01.add_or_sub_resources('-', 'w', 10), Is.EqualTo(false));
    //     Assert.That(playerTest01.GetResource(ResourceType.Wood), Is.EqualTo(5)); // Should remain unchanged
    // }

    // Testing adding units to a players account
    [Test]
    public void buyingSwordsmenUnit(){
        //adding sufficient resources
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);
        //request to buy a new swordsman unit
        Assert.That(playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode), Is.EqualTo(true));
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(1));
    }

    [Test]
    public void buyingArcherUnit(){
        //adding sufficient resources
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);
        //request to buy a new archer unit
        Assert.That(playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode), Is.EqualTo(true));
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(1));
    }

    [Test]
    public void buyingCalvaryUnit(){
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);
        //request to buy a new calvary unit
        Assert.That(playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode), Is.EqualTo(true));
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(1));
    }
    
    //Testing adding units with insufficient resources
    [Test]
    public void buyingSwordsmenUniFail(){
        //adding sufficient resources
        playerTest01.AddResource(ResourceType.Wood, 1);
        playerTest01.AddResource(ResourceType.Rocks, 1);
        //request to buy a new swordsman unit
        Assert.That(playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode), Is.EqualTo(false));
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(0)); // Unit count shouldn't increase
    }

    [Test]
    public void buyingArcherUnitFail(){
        //adding sufficient resources
        playerTest01.AddResource(ResourceType.Wood, 1);
        playerTest01.AddResource(ResourceType.Rocks, 1);
        //request to buy a new archer unit
        Assert.That(playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode), Is.EqualTo(false));
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(0));
    }

    [Test]
    public void buyingCalvaryUnitFail(){
        playerTest01.AddResource(ResourceType.Wood, 1);
        playerTest01.AddResource(ResourceType.Rocks, 1);
        //request to buy a new calvary unit
        Assert.That(playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode), Is.EqualTo(false));
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(0));
    }
}
