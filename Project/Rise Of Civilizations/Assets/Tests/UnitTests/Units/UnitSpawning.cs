using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitSpawning
{
    // create a player object

    // test spawing an archer unit
        // add enough resources to the player object
        // after player clicks the add_archer button 
        // check if the player can buy an archer unit
        // true : 
            // create a unit object, add it to user profile
            // spawn the unit in an empty node that is walkable and empty 
            // perhaps the nearest empty node closes to starter building 
            // (print the coordinates of where the unit was spawned in)
            // Purchase Successful! 
            // Archer Unit spawned at (x,y)
        // freturn false

    // test spawing an swordman unit
        // add enough resources to the player object
        // after player clicks the add_swordman button 
        // check if the player can buy an swordman unit
        // true : 
            // create a unit object, add it to user profile
            // spawn the unit in an empty node that is walkable and empty 
            // perhaps the nearest empty node closes to starter building 
            // (print the coordinates of where the unit was spawned in)
            // Purchase Successful! 
            // swordman Unit spawned at (x,y)
        // return false

    // test spawing an cavalry unit
        // add enough resources to the player object
        // after player clicks the add_cavalry button 
        // check if the player can buy an cavalry unit
        // true : 
            // create a unit object, add it to user profile
            // spawn the unit in an empty node that is walkable and empty 
            // perhaps the nearest empty node closes to starter building 
            // (print the coordinates of where the unit was spawned in)
            // Purchase Successful! 
            // Cavalry Unit spawned at (x,y)
        // return false 

    // test removing an archer unit
        // give the user enough resources to spawn an army unit
        // after player clicks remove_archer button
        // check if the player has an archer unit to refund
        // if so, remove one archer unit from their unit array
        // update total_wood and total_rocks by adding refunded wood and rocks amount
        // return true
        // else return false

    // test removing an archer unit
        // give the user enough resources to spawn an army unit
        // after player clicks remove_archer button
        // check if the player has an archer unit to refund
        // if so, remove one archer unit from their unit array
        // update total_wood and total_rocks by adding refunded wood and rocks amount
        // return true
        // else return false

    // test removing an swordman unit
        // give the user enough resources to spawn an army unit
        // after player clicks remove_swordman button
        // check if the player has an swordman unit to refund
        // if so, remove one swordman unit from their unit array
        // update total_wood and total_rocks by adding refunded wood and rocks amount
        // return true
        // else return false

    // test removing an cavalry unit
        // give the user enough resources to spawn an army unit
        // after player clicks remove_cavalry button
        // check if the player has an v unit to refund
        // if so, remove one cavalry unit from their unit array
        // update total_wood and total_rocks by adding refunded wood and rocks amount
        // return true
        // else return false

    // test adding a unit with insufficient resources
        // no spawning done
    
    // test removing unit from map and player profile with insufficient units
        // no removing done
        // no changes to player data
        // node is still occupied
}
