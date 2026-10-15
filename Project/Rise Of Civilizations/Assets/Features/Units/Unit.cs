using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class Unit : MonoBehaviour
{
    // public int unitId -- needed to differentiate different units from each other
    private GridNode currentNode;
    [SerializeField] private int totalMovementPoints; // split into total & available, with 0 <= available <= total
    private int activeMovementPoints;
    [SerializeField] private int ownerId;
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

    // Getters and Setters
    public GridNode getCurrentNode()
    {
        return this.currentNode;
    }
    public void setCurrentNode(GridNode node)
    {
        this.currentNode = node;
    }

    public int getActiveMovementPoints()
    {
        return this.activeMovementPoints;
    }

    // maintained for testing
    internal void setActiveMovementPoints(int activeMovementPoints)
    {
        this.activeMovementPoints = activeMovementPoints;        
    }

    public void resetActiveMovementPoints()
    {
        activeMovementPoints = totalMovementPoints;
    }

    public void decreaseActiveMovementPoints(int movementCost)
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

    // Utility functions
    // tracking Unit movement points
    internal void initializeUnit(GridNode initialNode, GridGenerator generator)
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
    }

    internal string getUnitType()
    {
        return this.unitTypeString;
    }
}
