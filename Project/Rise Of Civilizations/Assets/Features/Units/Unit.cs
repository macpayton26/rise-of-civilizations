using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class Unit : MonoBehaviour
{
    // public int unitId -- needed to differentiate different units from each other
    private GridNode currentNode;
    [SerializeField] private int totalMovementPoints; // split into total & available, with 0 <= available <= total
    private int activeMovementPoints;
    [SerializeField] private int ownerId;
    private bool isActive; // active as in actively walking?
    private int totalHealth;
    private int attackRangePoints;
    private int strengthPoints;
    private enum unitType;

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
        return 100;
    }
    public bool resetCurrentHealth(){
        return 0;
    }
    public bool decreaseCurrentHealth(int strengthPoints){
        return 1;
    }
    public bool isAlive(){
        return 1;
    }
    public int getAttackRangePoints(){
        return 1;
    }
    public int getAttackStrengthPoints(){
        return 2;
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
}
