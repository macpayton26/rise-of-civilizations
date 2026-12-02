using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FenceTests{
   // fence is an object that can be used to block attacks from units
   // it will appear on the gridnode closest to the weakest unit of the player
   // a fence can take up to five hits before it is destroyed
   // a fence can be made by either 10 wood units or 10 rock units
   // a player can refund a fence for 5 wood or 5 rock
   // a fence can be controlled by clicking on it once
   // and moved with the arrow keys

    private Player playerTest01 = null;
    private GridNode testNode = null;

    [SetUp]
    // creating a player class object 
    public void CreatePlayer()
    {
        playerTest01 = new Player(4, "Test Player", Color.white);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
    
    }



    // helper function for visual spawning for a fence that calls in the fence manager to spawn the fence prefab and update the sprite 
    public void SpwanVisual(){}

    // Creating a Wood Fence
    public void Wood_Fence_Spawning(){
        //create a player with enough resources to buy a fence and units
        // damage a unit to make it the weakest unit
        // request buy a wood fence
        // check if the fence is near the weakest unit
            // compare coordinates of the fence to the coordinates of the weak ubnit
            // if eitehr |x-x| or |y-y| is greater than 1, then the fence is not near the unit
    }

    public void Wood_Fence_Spawning_Multiple_Units_Priority(){
        // create a player with enough resources to buy a fence and 1 archer and 2 cavalry
        // damage the first cavalry to make it the weakest unit
        // damage the archer to make it the second weakest unit
        // request to buy a wood fence
        // check if the fence is near the weakest unit
        // request to buy a second wood fence
        // check if the fence is near the second weakest unit
        // request to buy a third wood fence
        // check if the fence is near the third weakest unit
    }

    public void Wood_Fence_Spawning_Multiple_Units_Same_Health(){
        // create a player with enough resources to buy a fence and 1 archer and 2 cavalry
        // damage the swords to 1
        // damage the archer to 1
        // request to buy a wood fence
        // check if the fence is near the swordsman unit
        // compare coordinates of the fence to the coordinates of the swordsmna
        // request to buy a second wood fence
           // check if the 
        
    }

    public void Wood_Fence_Despawnig(){
        // give the player enough resources to buy a fence and an archer unit
        // request to buy an archer unit
        // request to buy a wood fence 
        // request for the fence to be despawned
        // check if the gridnode is empty 
        // and removed from the player
        
    }
    public void Wood_Fence_Decreased_Health(){
        // create two players
        // give both players enough resources to buy an archer unit
        // give one player enough to buy a fence too
        // request to buy a fence
        // let the other's player attack the fence 1 time
        // check if health is 4
        // let the other's player attack the fence 1 time
        // check if health is 3
        // let the other's player attack the fence 3 time
        // check if health is 0
        // and removed from the map
            //gridnode is empty
    }
  






}
