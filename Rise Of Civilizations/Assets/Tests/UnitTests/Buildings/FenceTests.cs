using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FenceTests{
    // fence is a wall that can protect units from attacks
    // fence can be built using rocks or wood, not both
    // a wooden fence will require 10 wood blocks
    // a stone fence will require 10 rock unit
    // each fence can take up to 5 hits
    // each fence can be moved after spawning
        // horizontally or vertically
        // only up and down
    // each fence can be requested to despawn
        // user will get the resources used refunded


    private Player playerTest01 = null;
    private GridNode testNode = null;

    [SetUp]
    // creating a player class object 
    public void CreatePlayer()
    {
        playerTest01 = new Player(4, "Test Player", Color.white);
        testNode = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
    }

    // spawn unit with enough resources and valid gridnode
    [Test]
    public void Wood_Fence_Spawning(){
        // add wood resources to the test player
        // if (spawnfence() == 1)
            // send in the Player object
        // create a grid node 
        // spawn wood fence graphic at the grid node
        // if the gridnode is empty false, else true
        return;

    }

    [Test]
    public void Stone_Fence_Spawning(){
         // add rock resources to the test player
        // if (spawnfence() == 1)
            // send in the Player object
        // create a grid node 
        // spawn stone fence graphic at the grid node
        // if the gridnode is empty false, else true
        return;

    }

    [Test]
    public void Wood_Fence_Properties(){
        // make sure the prefab is the correct one for each type
        return;

    }

    [Test]
    public void Stone_Fence_Properties(){
        // make sure the prefab is the correct one for each type
        
        return;

    }

    // double -check that you cant spawn without enough resources
    [Test]
    public void Wood_Fence_Insufficient_Spawning(){
        // fence spawns in a
        return;

    }

    [Test]
    public void Stone_Fence_Insufficient_Spawning(){
        // fence spawns in a 
        return;

    }

    // refunding 

    [Test]
    public void Wood_Fence_Despawning(){
        // fence gets destroyed and disappears
        return;

    }

    [Test]
    public void Stone_Fence_Despawning(){
        // fence gets destroyed and disappears
        return;

    }

    [Test]
    public void Wood_Fence_Destruction(){
        // fence spawns gets destroyed by user 
        //make sure user gets refunded appropriate amoount
        return;

    }

    [Test]
    public void Stone_Fence_Destruction(){
        // fence spawns gets destroyed by user 
        // make sure user gets refunded appropriate amoount
        
        return;

    }

    // this test verifies using arrow keys to move a fence and rotating
    [Test]
    public void Wood_Fence_Controls(){
        // player must select a wood fence
        // check all four keys up, down, left, right
        // check all four sides, click r four times
            // check side matches prefab side
        return;

    }

    [Test]
    public void Stone_Fence_Controls(){
        return;

    }

    // test should focus on making sure that the nodes allowed are highilighted
    [Test]
    public void Wood_Fence_Highlighting(){
        // validate nodes for walking/editing
        return;

    }

    [Test]
    public void Stone_Fence_Highlighting(){
        // validate nodes for walking/editing
        return;

    }

}
