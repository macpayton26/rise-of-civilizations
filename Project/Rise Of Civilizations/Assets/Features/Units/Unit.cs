using UnityEngine;

public class Unit : MonoBehaviour
{
    // public int unitId -- needed to differentiate different units from each other
    private GridNode currentNode;
    [SerializeField] private int movementPoints; // split into total & available, with 0 <= available <= total
    [SerializeField] private int ownerId;
    private bool isActive;

    // Getters and Setters
    public GridNode getCurrentNode()
    {
        return this.currentNode;
    }
    public void setCurrentNode(GridNode node)
    {
        this.currentNode = node;
    }

    public int getMovementPoints()
    {
        return this.movementPoints;
    }
    public void setMovementPoints(int movementPoints)
    {
        this.movementPoints = movementPoints;
    }

    public int getOwnerId()
    {
        return this.ownerId;
    }
    public void setOwnerId(int ownerId)
    {
        this.ownerId = ownerId;
    }

    public bool getIsActive()
    {
        return isActive;
    }

    public void setIsActive(bool isActive)
    {
        this.isActive = isActive;
    }

    // Utility functions
    // tracking Unit movement points
    internal void initializeUnit(GridNode initialNode, GridGenerator generator)
    {
        this.setCurrentNode(initialNode);
        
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
