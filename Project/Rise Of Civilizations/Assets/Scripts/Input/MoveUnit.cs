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
            Vector3Int direction = new Vector3Int(
                Mathf.RoundToInt(moveInput.x),
                Mathf.RoundToInt(moveInput.y),
                0
            );
            Vector3Int destinationCell = currentCell + direction;
            GridNode destinationNode = gridGenerator.GetNodeFromPosition(destinationCell);
            bool isWalkable = destinationNode != null && destinationNode.isWalkable;

            if (isWalkable)
            {
                transform.position = destinationNode.WorldPosition;
            }

            Debug.Log(
                $"Current: {currentCell}, \n" +
                $"Direction: {direction}, \n" +
                $"Destination: {destinationCell}, \n" + 
                $"Valid cell: {destinationNode != null} \n" +
                $"Is walkable: {isWalkable}"
            );
        }
    }
}
