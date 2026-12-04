using System;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using System.Collections.Generic;

public class Unit
{
    private GridNode currentNode;
    private int totalMovementPoints; // split into total & available, with 0 <= available <= total
    private int activeMovementPoints;
    private int ownerId;
    private bool isActive;
    private int totalHealth;
    private int currentHealth;
    private (int min, int max) attackRangePoints;
    private int attackStrengthPoints;
    private int level; // upgrade level through the main building

    public enum UnitTypeEnum
    {
        Swordsman,
        Archer,
        Cavalry
    }
    private string unitTypeString;
    private MoveUnit moveUnit;

    internal bool isAlive => currentHealth > 0;

    public event Action<int, int> HealthChanged;

    private bool hasAttackedThisTurn;

    public bool HasAttackedThisTurn => hasAttackedThisTurn;
    public bool CanAttack => isAlive && !hasAttackedThisTurn;
    public bool CanAct => isAlive && (activeMovementPoints > 0 || !hasAttackedThisTurn);

    public event Action<Unit> ActionStateChanged;

    internal Unit(UnitTypeEnum unitType, GridNode currentNode)
    {
        this.ownerId = -1;
        this.currentNode = currentNode;
        switch(unitType)
        {
            case UnitTypeEnum.Swordsman:
                this.totalMovementPoints = 2;
                this.totalHealth = 5;
                this.attackRangePoints = (1, 1);
                this.attackStrengthPoints = 1;
                this.unitTypeString = "Swordsman";
                break;
            case UnitTypeEnum.Archer:
                this.totalMovementPoints = 2;
                this.totalHealth = 3;
                this.attackRangePoints = (2, 2);
                this.attackStrengthPoints = 2;
                this.unitTypeString = "Archer";
                break;
            case UnitTypeEnum.Cavalry:
                this.totalMovementPoints = 4;
                this.totalHealth = 7;
                this.attackRangePoints = (1, 1);
                this.attackStrengthPoints = 3;
                this.unitTypeString = "Horsey Dude";
                break;
        }

        this.activeMovementPoints = totalMovementPoints;
        this.currentHealth = totalHealth;  
    }

    internal Unit(UnitTypeEnum unitType, GridNode currentNode, int playerID) : this(unitType,currentNode)
    {
        this.ownerId = playerID;
    }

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
        ActionStateChanged?.Invoke(this);
    }

    internal void decreaseActiveMovementPoints(int movementCost)
    {
        activeMovementPoints = Math.Max(0, activeMovementPoints - movementCost);
        ActionStateChanged?.Invoke(this);
    }

    // Set endsMovement = false if you want hit-and-run (attack then move)
    internal void ConsumeAttackAction(bool endsMovement = false)
    {
        hasAttackedThisTurn = true;
        if (endsMovement)
        {
            activeMovementPoints = 0;
        }
        ActionStateChanged?.Invoke(this);
    }

    internal void ResetTurnState()
    {
        activeMovementPoints = totalMovementPoints;
        hasAttackedThisTurn = false;
        ActionStateChanged?.Invoke(this);
    }

    internal void ExhaustForTurn()
    {
        activeMovementPoints = 0;
        hasAttackedThisTurn = true;
        ActionStateChanged?.Invoke(this);
    }


    internal void setOwnerId(int id){
         this.ownerId = id;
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
        this.currentHealth = Math.Max(0, currentHealth - attackStrength);

        HealthChanged?.Invoke(this.currentHealth, this.totalHealth);
    }

    public (int min, int max) getAttackRangePoints(){
        return this.attackRangePoints;
    }

    public int getAttackStrengthPoints(){
        return this.attackStrengthPoints;
    }
    
    // added a getter and setter for unit level

    public int getLevel(){
        return this.level;
    }

    internal void setLevel(int level){
        this.level = level;
    }

    internal MoveUnit getMoveUnit()
    {
        return this.moveUnit;
    }

    internal void setMoveUnit(MoveUnit moveUnit)
    {
        this.moveUnit = moveUnit;
    }

    public string getUnitTypeString()
    {
        return this.unitTypeString;
    }

    public UnitTypeEnum getUnitType()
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

    // For testing
    internal int getTotalMovementPoints()
    {
        return this.totalMovementPoints;
    }

    internal int getTotalHealth()
    {
        return this.totalHealth;
    }
    
    public bool HasValidTargetInRange(GridGenerator gridGen)
    {
        if (!CanAttack || gridGen == null || currentNode == null)
            return false;

        if (!ReferenceEquals(currentNode.getOccupyingUnit(), this))
            return false;

        AttackRangeCalculator rangeCalc = new AttackRangeCalculator();
        rangeCalc.setGridProvider(gridGen);
        HashSet<GridNode> attackableNodes = rangeCalc.GetAttackableNodes(currentNode);

        foreach (GridNode node in attackableNodes)
        {
            if (node == null) continue;

            // Enemy unit in range
            Unit targetUnit = node.getOccupyingUnit();
            if (targetUnit != null && targetUnit.isAlive && targetUnit.getOwnerId() != ownerId)
                return true;

            // Enemy building in range
            BuildingBase targetBuilding = node.getPlacedBuilding();
            if (targetBuilding != null && targetBuilding.PlayerID != ownerId)
                return true;

            // Unowned or enemy resource node in range
            GameObject poi = node.getPOI();
            if (poi != null && poi.TryGetComponent(out ResourceNode resourceNode) && resourceNode.ownerPlayerID != ownerId)
                return true;
        }

        return false;
    }

}
