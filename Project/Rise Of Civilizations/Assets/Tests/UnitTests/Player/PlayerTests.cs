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
        playerTest01 = new Player(4, "Test Player", Color.white);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
    
    }


    // check if the initialized data fields are correct
    // id / status / totalwood / totalrocks / total units
    [Test]
    public void initializingPlayers(){
        Assert.That(playerTest01.getplayerID(), Is.EqualTo(4));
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
        Assert.That(playerTest01.GetResource(ResourceType.Rocks), Is.EqualTo(20)); 
    }

    [Test]
    public void AddingWood() {
        playerTest01.AddResource(ResourceType.Wood, 15);
        Assert.That(playerTest01.GetResource(ResourceType.Wood), Is.EqualTo(15));
    }


    // Testing adding units to a players account
    [Test]
    public void buyingSwordsmenUnit(){
        //adding sufficient resources
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);
        //request to buy a new swordsman unit
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(1));   
        Assert.That(playerTest01.GetUnits()[0].getUnitType(), Is.EqualTo(Unit.UnitTypeEnum.Swordsman));
    }

    [Test]
    public void buyingArcherUnit(){
        //adding sufficient resources
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);
        //request to buy a new archer unit
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(1));
        Assert.That(playerTest01.GetUnits()[0].getUnitType(), Is.EqualTo(Unit.UnitTypeEnum.Archer));
    }

    [Test]
    public void buyingCalvaryUnit(){
        playerTest01.AddResource(ResourceType.Wood, 10);
        playerTest01.AddResource(ResourceType.Rocks, 10);
        //request to buy a new calvary unit
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode);
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(1));
        Assert.That(playerTest01.GetUnits()[0].getUnitType(), Is.EqualTo(Unit.UnitTypeEnum.Cavalry));
    }
    
    //Testing adding units with insufficient resources
    [Test]
    public void buyingSwordsmenUniFail(){
        //adding sufficient resources
        playerTest01.AddResource(ResourceType.Wood, 1);
        playerTest01.AddResource(ResourceType.Rocks, 1);
        //request to buy a new swordsman unit
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(0)); // Unit count shouldn't increase
    }

    [Test]
    public void buyingArcherUnitFail(){
        // Add insufficient resources (only 1 of each)
        playerTest01.AddResource(ResourceType.Wood, 1);
        playerTest01.AddResource(ResourceType.Rocks, 1);
        // Request to buy a new archer unit should fail
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(0));
    }

    [Test]
    public void buyingCalvaryUnitFail(){
        playerTest01.AddResource(ResourceType.Wood, 1);
        playerTest01.AddResource(ResourceType.Rocks, 1);
        //request to buy a new calvary unit
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode);
        Assert.That(playerTest01.getTotalUnits(), Is.EqualTo(0));
    }

    // testing finding the weakest unit in a players account
    [Test]
    public void findingWeakestUnit(){
        // create a player with enough resources to buy 2 units
        // create an archer unit, swordsman unit
        playerTest01.AddResource(ResourceType.Wood, 30);
        playerTest01.AddResource(ResourceType.Rocks, 30);
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);

        // Set healths to 3, 2, and 1 across Archers
        playerTest01.GetUnits()[1].decreaseCurrentHealth(1); // health = 2
        playerTest01.GetUnits()[2].decreaseCurrentHealth(2); // health = 1 (weakest)

        Unit weakest = playerTest01.weakestunit(Unit.UnitTypeEnum.Archer);
        Assert.IsNotNull(weakest);
        Assert.AreEqual(Unit.UnitTypeEnum.Archer, weakest.getUnitType());
        Assert.AreEqual(1, weakest.getCurrentHealth());
    }
    public void findingWeakestUnit_multiple_types(){
       playerTest01.AddResource(ResourceType.Wood, 80);
        playerTest01.AddResource(ResourceType.Rocks, 80);
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);    // index 0
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);    // index 1
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode); // index 2
        playerTest01.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode);   // index 3

        // Make Swordsman have lower health than both Archers, while Archer[1] is weakest among Archers
        playerTest01.GetUnits()[0].decreaseCurrentHealth(1); // Archer 0: health = 2
        playerTest01.GetUnits()[1].decreaseCurrentHealth(2); // Archer 1: health = 1 (weakest Archer)
        playerTest01.GetUnits()[2].decreaseCurrentHealth(2); // Swordsman: health = 1 (lower than Archer 0, ignored when filtering by Archer)

        Unit weakestArcher = playerTest01.weakestunit(Unit.UnitTypeEnum.Archer);
        Assert.IsNotNull(weakestArcher);
        Assert.AreSame(playerTest01.GetUnits()[1], weakestArcher);
        Assert.AreEqual(Unit.UnitTypeEnum.Archer, weakestArcher.getUnitType());
        Assert.AreEqual(1, weakestArcher.getCurrentHealth());
    }


    public void findingWeakestUnit_EmptyArray(){
        // create a player with no units
        // check if the weakest unit is null
        Assert.That(playerTest01.weakestunit(Unit.UnitTypeEnum.Archer), Is.EqualTo(null));
        Assert.IsFalse(playerTest01.remove_weakest_unit(Unit.UnitTypeEnum.Archer));
    }

    // testing adding fences to a player
    public void buyingWoodFence(){
        playerTest01.AddResource(ResourceType.Wood, 10);
        //request to buy a wood fence
            // send in fenceID : array size +1
            // send in the playerID
            // send in the type of fence 
        // check if a fence was added to the player, array increased in size by 1
        // check if the fence added to the array is type wood

    }

    public void buyingWoodFence_insufficient_funds(){
        playerTest01.AddResource(ResourceType.Wood, 5);
        //request to buy a wood fence
        // check if a fence array belonging the player remained 0
        // if there is one then it failed

    }

    public void buyingStoneFence(){
        playerTest01.AddResource(ResourceType.Wood, 10);
        //request to buy a stone fence
        // check if a fence was added to the player, array increased in size by 1
        // check if the fence added to the array is type stone

    }
    public void buyingStoneFence_insufficient_funds(){
        playerTest01.AddResource(ResourceType.Wood, 5);
        //request to buy a stone fence
        // check if a fence array belonging  to the player remained 0
        // if there is one then it failed

    }

    // testing removing fences to player

    public void refundingWoodFence(){
        playerTest01.AddResource(ResourceType.Wood, 10);
        // add a wood fence to the player
        // remove the wood fence
        // check array size is 0
        // check resources amount is 5

    }

    public void refundingWoodFence_with_no_fence(){
      // try removing a  non-existing fence
      // should get 0 in buyFence()
      // fence array is 0

    }

    public void refundingStoneFence(){
        playerTest01.AddResource(ResourceType.Wood, 10);
        // add a stone fence to the player
        // remove the stone fence
        // check array size is 0
        // check resources amount is 5
        
    }



}
