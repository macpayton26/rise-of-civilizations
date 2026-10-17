// Stephanie Beltran
// This file testing the functionality of a player class and it's methods

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PlayerTests 
{
    private Player playerTest01 = null;
    private Player playerTest02 = null;


    [SetUp]
    // creating a player class object 
    public void CreatePlayer()
    {
        playerTest01 = new Player(4);
    }

    // check if the initialized data fields are correct
    // id / status / totalwood / totalrocks / total units
    [Test]
    public void initializingPlayers(){
        Assert.That(playerTest01.playerID, Is.EqualTo(4));
        Assert.That(playerTest01.playerStatus, Is.EqualTo(false));
        Assert.That(playerTest01.totalWood, Is.EqualTo(0));
        Assert.That(playerTest01.totalRocks, Is.EqualTo(0));
        Assert.That(playerTest01.totalUnitsOwned, Is.EqualTo(0));
        Assert.That(playerTest01.units, Is.EqualTo(null));
      
    }
    
    // adding and removing resources
    [Test]
    public void AddingRocks(){
        Assert.That(playerTest01.addResource("r", 10), Is.EqualTo(true));
        Assert.That(playerTest01.getTotalRocks(), Is.EqualTo(10));
    }

    [Test]
    public void AddingWood(){
        Assert.That(playerTest01.addResource("w", 15), Is.EqualTo(true));
        Assert.That(playerTest01.getTotalWood(), Is.EqualTo(15));
    }

    // Testing resource removal (calling removeResource instead of addResource)
    [Test]
    public void RemovingRocks(){
        playerTest01.addResource("r", 20);
        Assert.That(playerTest01.removeResource("r", 5), Is.EqualTo(true));
        Assert.That(playerTest01.getTotalRocks(), Is.EqualTo(15));
    }

    [Test]
    public void RemovingWoodNegativeBalance(){
        playerTest01.addResource("w", 5);
        // Trying to remove more than available should fail
        Assert.That(playerTest01.removeResource("w", 10), Is.EqualTo(false));
        Assert.That(playerTest01.getTotalWood(), Is.EqualTo(5)); // Should remain unchanged
    }
  
}
