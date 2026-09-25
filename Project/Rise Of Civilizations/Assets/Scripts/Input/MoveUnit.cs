using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveUnit : MonoBehaviour
{
    [SerializeField] private InputActionReference moveUnitAction;
    [SerializeField] private GridGenerator gridGenerator;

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
        
    }

    // Update is called once per frame
    void Update()
    {

        if (moveUnitAction.action.WasPressedThisFrame())
        {
            Vector2 moveInput = moveUnitAction.action.ReadValue<Vector2>();

            Vector3Int currentCell = gridGenerator.terrainTilemap.WorldToCell(transform.position);
            GridNode currentNode = gridGenerator.GetNodeFromPosition(currentCell);

            string debugMove = "PRE-MOVEMENT \n" + 
                $"Current: {currentCell} \n" + 
                $"Is occupied: {(currentNode.getHasUnit()) && (currentNode.getOccupyingUnit() != null)} \n";

            Vector3Int directionInt = new Vector3Int(
                Mathf.RoundToInt(moveInput.x),
                Mathf.RoundToInt(moveInput.y),
                0
            );

            string direction = ""; 
            if (directionInt.x == 1) { direction = "Right"; }
            else if (directionInt.x == -1) { direction = "Left"; }
            else if (directionInt.y == 1) { direction = "Up"; }
            else if (directionInt.y == -1) { direction = "Down"; };


            Vector3Int destinationCell = currentCell + directionInt;
            GridNode destinationNode = gridGenerator.GetNodeFromPosition(destinationCell);
            
            bool canMove = 
                destinationNode != null && 
                destinationNode.isWalkable &&
                !destinationNode.hasUnit;

            debugMove = debugMove + 
                $"Direction: {direction} \n" + 
                $"Destination: {destinationCell} \n" +
                $"Valid destination: {destinationNode != null} \n" + 
                $"Can move: {canMove} \n\n";


            if (canMove)
            {
                currentNode.setHasUnit(false);
                currentNode.setOccupyingUnit(null);

                destinationNode.setHasUnit(true);
                destinationNode.setOccupyingUnit(gameObject);

                transform.position = destinationNode.WorldPosition;

                debugMove = debugMove + 
                    "POST-MOVEMENT \n" +
                    $"Old node is occupied: {(currentNode.getHasUnit()) && (currentNode.getOccupyingUnit() != null)} \n" +
                    $"New node is occupied: {(destinationNode.getHasUnit()) && (destinationNode.getOccupyingUnit() != null)}";
            }
            else
            {
                debugMove = debugMove + "INVALID MOVEMENT - NO MOVEMENT MADE";
            }



            Debug.Log(debugMove);
        }
    }
}
