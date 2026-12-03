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

    public void Wood_Fence_Despawning(){
        // give the player enough resources to buy a fence and an archer unit
        // request to buy an archer unit
        // request to buy a wood fence 
        // request for the fence to be despawned
        // check if the gridnode is empty 
        // and removed from the player
        // check that the player got 5 wood units
        
    }

    // tests to see if the wood defence mechanism work
        // units owned by the user near the fence don't get attacked
            // wood fence health decreases by the attacking unit's strength

    public void Wood_Fence_Swordsman_Attack(){
        // create two players
        // give both players enough resources to buy an swordsman unit
        // give player one enough to buy a fence too
        // player one buys a wood fence
        // player 2 attacks player's 1 swordsman unit
            // swordsman unit strength is 1
        // player 1's swordsman unit health is not damaged
        // player 1's wood fence is reduced to 4
        // player 2 attacks player's 1 swordsman unit
        // player 1's swordsman unit health is not damaged
        // player 1's wood fence is reduced to 3
        // player 2's swordsman unit attacks player 1's swordsman unit
        // player 1's swordsman unit health is not damaged
        // playee 1's wood fence health is reduced to 2
        // player 2 attacks player's 1 swordsman unit
        // player 1's swordsman unit health is not damaged
        // player 1's wood fence is reduced to 1
        // player 2 attacks player's 1 swordsman unit
        // player 1's swordsman unit health is not damaged
            // player's 1 swordsman unit health is 5
        // player 1's wood fence is destroyed
            // check that the wood fence is removed at the gridnode
            // check that the player's fence unit is removed
    }

    public void Wood_Fence_Arhcer_Attack(){
        // create two players
        // give both players enough resources to buy an archer unit
        // give player one enough to buy a fence too
        // player one buys a wood fence
        // player 2 attacks player's 1 archer unit
            // archer unit strength is 2
        // player 1's archer unit health is not damaged
        // player 1's wood fence is reduced to 3
        // player 2 attacks player's 1 archer unit
        // player 1's archer unit health is not damaged
        // player 1's wood fence is reduced to 1
        // player 2's archer unit attacks player 1's archer unit
        // player 1's archer unit health is reduced by 1
            // player's 1 archer unit is 2
        // player 1's wood fence is destroyed
            // check that the wood fence is removed at the gridnode
            // check that the player's fence unit is removed
    }


    public void Wood_Fence_Cavalry_Attack(){
        // create two players
        // give both players enough resources to buy a cavalry unit
        // give player one enough to buy a fence too
        // player one buys a wood fence
        // player 2 attacks player's 1 cavalry unit
            // cavalry unit strength is 3
        // player 1's cavalry unit health is not damaged
        // player 1's wood fence is reduced to 2
        // player 2 attacks player's 1 cavalry unit
        // player 1's cavalry unit health reduced to by 1
            // player 1's cavalry unit health is 6
        // player 1's wood fence is destroyed
            // check that the wood fence has despawned from the node
            // check that the wood fence is not in the player's data
    }





}
