using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveUnit : MonoBehaviour
{
    [SerializeField] private InputActionReference moveUnitAction;
    [SerializeField] private GridGenerator gridGenerator;
    private Unit unit;
    internal event Action UnitMoved;

    private void OnEnable()
    {
        moveUnitAction.action.Enable();
    }

    private void OnDisable()
    {
        moveUnitAction.action.Disable();
    }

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

    // Update is called once per frame
    void Update()
    {
        if (!unit.getIsActive())
        {
            return;
        }

        if (moveUnitAction.action.WasPressedThisFrame())
        {
            Vector2 moveInput = moveUnitAction.action.ReadValue<Vector2>();

            GridNode currentNode = unit.getCurrentNode();
            Vector3Int currentCell = new Vector3Int(
                currentNode.X,
                currentNode.Y,
                0
            );

            string debugMove = "PRE-MOVEMENT \n" + 
                $"Current: {currentCell} \n" + 
                $"Is occupied: {(currentNode.isOccupied) && (currentNode.getOccupyingUnit() != null)} \n";

            Vector3Int directionInt = GetDirection(moveInput);

            string direction = ""; 
            if (directionInt.x == 1) { direction = "Right"; }
            else if (directionInt.x == -1) { direction = "Left"; }
            else if (directionInt.y == 1) { direction = "Up"; }
            else if (directionInt.y == -1) { direction = "Down"; }


            Vector3Int destinationCell = currentCell + directionInt;
            GridNode destinationNode = gridGenerator.GetNodeFromPosition(destinationCell);
            
            debugMove = debugMove + 
                $"Direction: {direction} \n" + 
                $"Destination: {destinationCell} \n" +
                $"Valid destination: {destinationNode != null} \n";

            bool tryMove = TryMove(destinationNode);

            debugMove = debugMove + $"Can move: {tryMove} \n\n";

            if (tryMove)
            {
                debugMove = debugMove + 
                    "POST-MOVEMENT \n" +
                    $"Old node is occupied: {(currentNode.isOccupied) && (currentNode.getOccupyingUnit() != null)} \n" +
                    $"New node is occupied: {(destinationNode.isOccupied) && (destinationNode.getOccupyingUnit() != null) && (unit.getCurrentNode() == destinationNode)}";
            }
            else
            {
                debugMove = debugMove + "INVALID MOVEMENT - NO MOVEMENT MADE";
            }

            Debug.Log(debugMove);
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
            && !destinationNode.isOccupied;
    }

    internal bool TryMove(GridNode destinationNode)
    {
        GridNode currentNode = unit.getCurrentNode();

        if (CanMove(destinationNode) /* && UnitHasEnoughMovementPoints(destinationNode) */)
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
