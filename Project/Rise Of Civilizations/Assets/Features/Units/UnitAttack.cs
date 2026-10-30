using System;
using UnityEngine;

public static class UnitAttack
{
    public static bool Attack(Unit attacker, Unit target)
    {
        String debugLog = "";

        if (!ValidateAttack(attacker, target.getCurrentNode()))
        {
            debugLog += "Invalid attack.";
            Debug.Log(debugLog);
            return false;
        }

        debugLog += "Valid attack.\n\n" +
                    "BEFORE ATTACK\n" +
                    $"Attacking unit: {attacker.getUnitTypeString()} with strength {attacker.getAttackStrengthPoints()}\n" +
                    $"Defending unit: {target.getUnitTypeString()} with current health {target.getCurrentHealth()}\n"; 

        target.decreaseCurrentHealth(attacker.getAttackStrengthPoints());

        debugLog += "\nAFTER ATTACK\n" +
                    $"Defending unit: {target.getUnitTypeString()} with current health {target.getCurrentHealth()}\n" +
                    $"Is defending unit alive? {target.isAlive}";

        if (!target.isAlive)
        {
            UnitPlacement.RemoveUnit(target);
        }

        Debug.Log(debugLog);
        return true;
    }

    public static bool Attack(Unit attacker, BuildingBase target)
    {
        String debugLog = "";

        if (!ValidateAttack(attacker, target.getCurrentNode()))
        {
            debugLog += "Invalid attack.";
            Debug.Log(debugLog);
            return false;
        }

        debugLog += "Valid attack.\n\n" +
                    "BEFORE ATTACK\n" +
                    $"Attacking unit: {attacker.getUnitTypeString()} with strength {attacker.getAttackStrengthPoints()}\n" +
                    $"Defending building: Building with current health {target.getCurrentHealth()}\n";

        target.TakeDamage(attacker.getAttackStrengthPoints());
        // remove from battlefield is handled by BuildingBase.TakeDamage();
        
        // Player attackingPlayer = attacker.getOwner();
        // Player defendingPlayer = target.getOwner();
        //
        // If defending player's resource count is less than attack strength, then everything is transferred. Otherwise, it's equal to attack strength.
        // int rockAmount = defendingPlayer.getTotalRock() < attacker.getAttackStrengthPoints() ? defendingPlayer.getTotalRock() : attacker.getAttackStrengthPoints;
        // defendingPlayer.add_or_sub_resources('-', 'r', rockAmount);
        // attackingPlayer.add_or_sub_resources('+', 'r', rockAmount);
        //
        // int woodAmount = defendingPlayer.getTotalWood() < attacker.getAttackStrengthPoints() ? defendingPlayer.getTotalWood() : attacker.getAttackStrengthPoints;
        // defendingPlayer.add_or_sub_resources('-', 'w', woodAmount);
        // attackingPlayer.add_or_sub_resources('+', 'w', woodAmount);

        debugLog += "\nAFTER ATTACK\n" +
                    $"Defending building: Building with current health {target.getCurrentHealth()}\n";

        Debug.Log(debugLog);
        return true;
    }

    private static bool ValidateAttack(Unit attacker, GridNode targetNode)
    {
        String debugLog = "";
        // targetNode is occupied?
        if (targetNode == null)
        {
            debugLog += "The target node is null.";
            Debug.Log(debugLog);
            return false;
        }
        // Is in range?
            // Need AttackRangeCalculator, largely based on Dijkstra's?
            // If attacker.getAttackRangePoints = 1, get neighbors; if 2, get neighbors 2 nodes out - neighbor.1
        // Controlled by different players?
            // Need way of getting players
            // Using node here complicates that - I could overload this method again, or we could make Unit and BuildingBase inherit from a shared class.
            // For as the code currently stands: overload

        return true;
    }
}

/* PROGRESS:
 * Step 1: Units attack each other
 *    I don't want to worry about range right now; if unit is "active" and another unit is double left clicked, call UnitAttack.Attack().
 *    Task 1.1: show green/red heath bar
 *    Task 1.2: add unit removal logic for when currentHealth = 0;
 *    
 */