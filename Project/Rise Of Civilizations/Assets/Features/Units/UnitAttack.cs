using System;
using System.Collections.Generic;
using TextMateSharp.Themes;
using UnityEngine;

public static class UnitAttack
{
    public static bool Attack(Unit attacker, Unit target, GridGenerator gridGen)
    {
        String debugLog = "";

        if (!ValidateAttack(attacker, target.getCurrentNode(), gridGen))
        {
            debugLog += "Invalid attack.";
            Debug.LogError(debugLog);
            return false;
        }

        if(attacker.getOwnerId() == target.getOwnerId())
        {
            debugLog += "Owned by same player. Invalid attack.";
            Debug.Log(debugLog);
            return false;
        }

        debugLog += "Valid attack.\n\n" +
                    "BEFORE ATTACK\n" +
                    $"Attacking unit: {attacker.getUnitTypeString()} with strength {attacker.getAttackStrengthPoints()}\n" +
                    $"Defending unit: {target.getUnitTypeString()} with current health {target.getCurrentHealth()}\n"; 

        target.decreaseCurrentHealth(attacker.getAttackStrengthPoints());
        attacker.ConsumeAttackAction();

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

    public static bool Attack(Unit attacker, BuildingBase target, GridGenerator gridGen)
    {
        String debugLog = "";

        if (!ValidateAttack(attacker, target.getCurrentNode(), gridGen))
        {
            debugLog += "Invalid attack.";
            Debug.LogError(debugLog);
            return false;
        }

        if(attacker.getOwnerId() == target.PlayerID)
        {
            debugLog += "Owned by same player. Invalid attack.";
            Debug.Log(debugLog);
            return false;
        }

        debugLog += "Valid attack.\n\n" +
                    "BEFORE ATTACK\n" +
                    $"Attacking unit: {attacker.getUnitTypeString()} with strength {attacker.getAttackStrengthPoints()}\n" +
                    $"Defending building: Building with current health {target.getCurrentHealth()}\n";

        target.TakeDamage(attacker.getAttackStrengthPoints());
        attacker.ConsumeAttackAction();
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

    private static bool ValidateAttack(Unit attacker, GridNode targetNode, GridGenerator gridGen)
    {
        if (attacker == null || !attacker.isAlive)
        {
            Debug.LogError("Attacker is null or dead.");
            return false;
        }

        if (TurnManager.Instance != null &&
            (!TurnManager.Instance.CanAcceptPlayerInput || attacker.getOwnerId() != TurnManager.Instance.ActivePlayerId))
        {
            Debug.LogWarning("Invalid attack: not this player's turn.");
            return false;
        }

        if (!attacker.CanAttack)
        {
            Debug.Log("Invalid attack: unit has already acted this turn.");
            return false;
        }
        if (targetNode == null)
        {
            Debug.LogError("The target node is null.");
            return false;
        }

        AttackRangeCalculator rangeCalculator = new AttackRangeCalculator();
        rangeCalculator.setGridProvider(gridGen);
        HashSet<GridNode> attackRange = rangeCalculator.GetAttackableNodes(attacker.getCurrentNode());
        if (!(attackRange.Contains(targetNode)))
        {
            Debug.LogError("The target node is not in range for the selected unit.");
            return false;
        }

        Unit targetUnit = targetNode.getOccupyingUnit();
        BuildingBase targetBuilding = targetNode.getPlacedBuilding();
        if (targetUnit == null && targetBuilding == null)
        {
            Debug.LogError("The targeted node does not contain a valid target (no unit or building.)");
            return false;
        }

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