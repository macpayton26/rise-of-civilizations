using System;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class Unit
{
    // public int unitId -- needed to differentiate different units from each other
    private GridNode currentNode;
    private int totalMovementPoints; // split into total & available, with 0 <= available <= total
    private int activeMovementPoints;
    private int ownerId;
    private bool isActive;
    private int totalHealth;
    private int currentHealth;
    private int attackRangePoints;
    private int attackStrengthPoints;
    internal enum UnitTypeEnum
    {
        Swordsman,
        Archer,
        Cavalry
    }
    private string unitTypeString;
    private MoveUnit moveUnit;

    internal Unit(UnitTypeEnum unitType, GridNode currentNode)
    {
        this.currentNode = currentNode;
        switch(unitType)
        {
            case UnitTypeEnum.Swordsman:
                this.totalMovementPoints = 2;
                this.totalHealth = 5;
                this.attackRangePoints = 1;
                this.attackStrengthPoints = 1;
                this.unitTypeString = "Swordsman";
                break;
            case UnitTypeEnum.Archer:
                this.totalMovementPoints = 2;
                this.totalHealth = 3;
                this.attackRangePoints = 2;
                this.attackStrengthPoints = 2;
                this.unitTypeString = "Archer";
                break;
            case UnitTypeEnum.Cavalry:
                this.totalMovementPoints = 4;
                this.totalHealth = 7;
                this.attackRangePoints = 1;
                this.attackStrengthPoints = 3;
                this.unitTypeString = "Horsey Dude";
                break;
        }

        this.activeMovementPoints = totalMovementPoints;
        this.currentHealth = totalHealth;  
    }

    // Getters and Setters
    internal GridNode getCurrentNode()
    {
        return this.currentNode;
    }
    internal void setCurrentNode(GridNode node)
    {
        this.currentNode = node;
    }

    internal int getActiveMovementPoints()
    {
        return this.activeMovementPoints;
    }

    internal void resetActiveMovementPoints()
    {
        activeMovementPoints = totalMovementPoints;
    }

    internal void decreaseActiveMovementPoints(int movementCost)
    {
        activeMovementPoints -= movementCost;

        if (activeMovementPoints < 0)
        {
            activeMovementPoints = 0;
        }
    }

    public int getOwnerId()
    {
        return this.ownerId;
    }

    public bool getIsActive()
    {
        return isActive;
    }

    public void setIsActive(bool isActive)
    {
        this.isActive = isActive;
    }

    public int getCurrentHealth(){
            return this.currentHealth;
    }
    public void resetCurrentHealth(){
        this.currentHealth = totalHealth;
    }
    public void decreaseCurrentHealth(int attackStrength){
        this.currentHealth -= attackStrength;

        if (currentHealth < 0)
        {
            this.currentHealth = 0;
        }
    }
    public bool isAlive(){
        return currentHealth > 0;
    }
    public int getAttackRangePoints(){
        return this.attackRangePoints;
    }
    public int getAttackStrengthPoints(){
        return this.attackStrengthPoints;
    }

    internal MoveUnit getMoveUnit()
    {
        return this.moveUnit;
    }

    internal void setMoveUnit(MoveUnit moveUnit)
    {
        this.moveUnit = moveUnit;
    }

    // Utility functions
    // tracking Unit movement points
/*     internal void initializeUnit(GridNode initialNode, GridGenerator generator)
    {
        this.setCurrentNode(initialNode);
        this.activeMovementPoints = totalMovementPoints;
        
        initialNode.setOccupyingUnit(this.gameObject);

        MoveUnit moveUnit = this.GetComponent<MoveUnit>();

        if (moveUnit == null)
        {
            Debug.LogError("Error: This unit prefab does not have a MoveUnit component");
            return;
        }

        moveUnit.setGridGenerator(generator);
    } */

    internal string getUnitTypeString()
    {
        return this.unitTypeString;
    }

    internal UnitTypeEnum getUnitType()
    {
        switch(this.unitTypeString)
        {
            case "Swordsman":
                return UnitTypeEnum.Swordsman;
            case "Archer":
                return UnitTypeEnum.Archer;
            case "Horsey Dude":
                return UnitTypeEnum.Cavalry;
        }

        return UnitTypeEnum.Swordsman; // for clearing compile errors; how do I do this? possible throw exception?
    }

    internal string getUnitType()
    {
        return this.unitTypeString;
    }
}
