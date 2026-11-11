using System;
using UnityEngine;
// using UnityEngine.InputSystem;

public class MoveUnit : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private UnitHealthBar healthBar;
    private Unit unit;
    internal event Action UnitMoved;

    internal void setGridGenerator(GridGenerator gridGenerator)
    {
        this.gridGenerator = gridGenerator;
    }

    internal void setUnit(Unit unit)
    {
        this.unit = unit;

        if (healthBar != null)
        {
            healthBar.UpdateHealth(
                this.unit.getCurrentHealth(),
                this.unit.getTotalHealth()
            );

            this.unit.HealthChanged += healthBar.UpdateHealth;            
        }
        // healthBar.UpdateHealth(
        //     this.unit.getCurrentHealth(),
        //     this.unit.getTotalHealth()
        // );

        // this.unit.HealthChanged += healthBar.UpdateHealth;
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
            && !destinationNode.isUnitPresent;
    }

    internal bool TryMove(GridNode destinationNode, int movementCost)
    {
        if (movementCost <= 0)
        {
            Debug.LogError($"Movement cost must be positive. Attempted movement cost: {movementCost}");
            return false;
        }

        if (!CanMove(destinationNode))
        {
            return false;
        }

        if (unit.getActiveMovementPoints() < movementCost) 
        {
            return false;
        }

        GridNode currentNode = unit.getCurrentNode();
        currentNode.setOccupyingUnit(null);

        destinationNode.setOccupyingUnit(unit);
        unit.setCurrentNode(destinationNode);
        unit.decreaseActiveMovementPoints(movementCost);

        transform.position = destinationNode.WorldPosition;

        UnitMoved?.Invoke();

        return true;
    }

    private void OnDestroy()
    {
        if (unit != null && healthBar != null)
        {
            unit.HealthChanged -= healthBar.UpdateHealth;
        }
    }
}
