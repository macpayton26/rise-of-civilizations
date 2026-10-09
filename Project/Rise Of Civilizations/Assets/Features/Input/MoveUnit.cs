using System;
using UnityEngine;
// using UnityEngine.InputSystem;

public class MoveUnit : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    private Unit unit;
    internal event Action UnitMoved;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        unit = GetComponent<Unit>();
    }

    internal void setGridGenerator(GridGenerator gridGenerator)
    {
        this.gridGenerator = gridGenerator;
    }

    internal void setUnit(Unit unit)
    {
        this.unit = unit;
    }

    internal Vector3Int GetDirection(Vector2 moveInput)
    {
        return new Vector3Int(
            Mathf.RoundToInt(moveInput.x),
            Mathf.RoundToInt(moveInput.y),
            0
        );
    }

    internal static bool CanMove(GridNode destinationNode)
    {
        return destinationNode != null 
            && destinationNode.isWalkable 
            && !destinationNode.isOccupied;
    }

    internal bool TryMove(GridNode destinationNode)
    {
        GridNode currentNode = unit.getCurrentNode();

        if (CanMove(destinationNode))
        {
            currentNode.setOccupyingUnit(null);

            destinationNode.setOccupyingUnit(gameObject);
            unit.setCurrentNode(destinationNode);

            transform.position = destinationNode.WorldPosition;

            return true;
        }
        else
        {
            return false;
        }
    }

    internal bool TryMove(GridNode destinationNode, int movementCost)
    {
        bool tryMove = (unit.getActiveMovementPoints() >= movementCost && TryMove(destinationNode));
        
        if (tryMove)
        {
            unit.decreaseActiveMovementPoints(movementCost);
            UnitMoved?.Invoke();
        }

        return tryMove;
    }
}
