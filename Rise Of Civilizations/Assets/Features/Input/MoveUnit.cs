using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveUnit : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private UnitHealthBar healthBar;
    [SerializeField] private float moveSpeed = 8f;

    private Unit unit;
    private Coroutine moveCoroutine;
    private Vector3? targetVisualPosition;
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
        return TryMove(destinationNode, movementCost, null);
    }

    internal bool TryMove(GridNode destinationNode, int movementCost, List<GridNode> path)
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

        MoveVisual(destinationNode, path);

        UnitMoved?.Invoke();

        return true;
    }

    private void MoveVisual(GridNode destinationNode, List<GridNode> path)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        if (Application.isPlaying && isActiveAndEnabled && moveSpeed > 0f)
        {
            List<Vector3> waypoints = new List<Vector3>();
            if (path != null && path.Count > 0)
            {
                foreach (GridNode step in path)
                {
                    if (step != null)
                    {
                        waypoints.Add(step.WorldPosition);
                    }
                }
            }

            if (waypoints.Count == 0)
            {
                waypoints.Add(destinationNode.WorldPosition);
            }

            targetVisualPosition = destinationNode.WorldPosition;
            moveCoroutine = StartCoroutine(MoveAlongWaypoints(waypoints));
        }
        else
        {
            targetVisualPosition = null;
            transform.position = destinationNode.WorldPosition;
        }
    }

    private IEnumerator MoveAlongWaypoints(List<Vector3> waypoints)
    {
        foreach (Vector3 waypoint in waypoints)
        {
            while ((transform.position - waypoint).sqrMagnitude > 0.0001f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    waypoint,
                    moveSpeed * Time.deltaTime
                );
                yield return null;
            }
            transform.position = waypoint;
        }

        targetVisualPosition = null;
        moveCoroutine = null;
    }

    private void OnDisable()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }

        if (targetVisualPosition.HasValue)
        {
            transform.position = targetVisualPosition.Value;
            targetVisualPosition = null;
        }
    }

    private void OnDestroy()
    {
        if (unit != null && healthBar != null)
        {
            unit.HealthChanged -= healthBar.UpdateHealth;
        }
    }
}
