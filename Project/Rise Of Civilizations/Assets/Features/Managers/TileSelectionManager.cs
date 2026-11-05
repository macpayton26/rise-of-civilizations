using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections; // Required for Unity 6 New Input System

public class TileSelectionManager : MonoBehaviour
{
    public GridGenerator gridGenScript;

    [Header("Input Action References")]
    [SerializeField] private InputActionReference pointActionReference;  // Your Vector2 position action
    [SerializeField] private InputActionReference clickActionReference;  // Your Button click action
    private float lastClickTime = -1f;
    private const float doubleClickThreshold = 0.3f;
    private Coroutine pendingClick;
    private Vector3Int? lastClickedCell = null;

    [Header("Scene References")]
    [SerializeField] private Tilemap targetTilemap;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private MovementRangeHighlightController movementRangeHighlight;

    private Unit selectedUnit;
    //private MoveUnit selectedMoveUnit;
    private MovementRangeCalculator rangeCalculator;
    private HashSet<GridNode> reachableNodes;

    private InputAction pointAction;
    private InputAction clickAction;

    void Awake()
    {
        // Set default fallbacks if left empty in the inspector
        if (mainCamera == null) mainCamera = Camera.main;
        if (targetTilemap == null) targetTilemap = Object.FindAnyObjectByType<Tilemap>();
    }

    void OnEnable()
    {
        // Safely cache and enable inputs
        if (pointActionReference != null)
        {
            pointAction = pointActionReference.action;
            pointAction.Enable();
        }

        if (clickActionReference != null)
        {
            // Subscribing to the ".performed" event triggers your function 
            // automatically ONLY on the frame the button goes down.
            clickAction = clickActionReference.action;
            clickAction.performed += OnTileClicked;
            clickAction.Enable();
        }
    }

    void OnDisable()
    {
        // Unsubscribe to prevent memory leaks when disabled/destroyed
        if (clickAction != null)
        {
            clickAction.performed -= OnTileClicked;
            clickAction.Disable();
        }
        pointAction?.Disable();

        if (pendingClick != null)
        {
            StopCoroutine(pendingClick);
            pendingClick = null;
        }

        lastClickedCell = null;
        lastClickTime = -1f;
    }

    // This method fires instantly when the left-click happens
    private void OnTileClicked(InputAction.CallbackContext context)
    {
        if (targetTilemap == null || mainCamera == null || pointAction == null) return;

        // 1. Get the current mouse screen position from your point action
        Vector2 mouseScreenPos = pointAction.ReadValue<Vector2>();

        // 2. Convert Screen coordinates into 2D World space positions
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        // 3. Translate that world position into the specific grid coordinates (X, Y)
        Vector3Int cellPosition = targetTilemap.WorldToCell(mouseWorldPos);


        // 4. Verify if a tile actually exists at that grid layout coordinate
        if (targetTilemap.HasTile(cellPosition))
        {
            // Fetch the specific GridNode
            GridNode node = gridGenScript.GetNodeFromPosition(cellPosition);

            // detect double click for attack
            bool isDoubleClick = 
                lastClickedCell.HasValue &&
                lastClickedCell.Value == cellPosition &&
                Time.unscaledTime - lastClickTime <= doubleClickThreshold;


            if (isDoubleClick)
            {
                if (pendingClick != null)
                {
                    StopCoroutine(pendingClick);
                    pendingClick = null;
                }

                lastClickedCell = null;

                if (TryAttackTarget(node))
                {
                    return;
                }

                // Execute your custom select gameplay rules
                ProcessTileSelection(cellPosition, node);
                return;
            }
            
            if (pendingClick != null)
            {
                StopCoroutine(pendingClick);

                Vector3Int previousCell = lastClickedCell.Value;
                GridNode previousNode = gridGenScript.GetNodeFromPosition(previousCell);

                ProcessTileSelection(previousCell, previousNode);
            }

            lastClickedCell = cellPosition;
            lastClickTime = Time.unscaledTime;

            pendingClick = StartCoroutine(ProcessDelayedClick(cellPosition, node));
        }
        else
        {
            Debug.Log($"Clicked empty space at grid coordinate: {cellPosition}");
        }
    }

    private void ProcessTileSelection(Vector3Int coordinates, GridNode node)
    {
        string debugTileSelection = $"Successfully selected GridNode: '{node.getTerrainType()}' at Grid Coordinates: {coordinates}";
        
        bool tryToSelectUnit = TrySelectUnit(node);

        // Your gameplay logic goes here!
        debugTileSelection = debugTileSelection + $"\nHas unit: {tryToSelectUnit}";

        if (tryToSelectUnit)
        {
            GetSelectedUnitsRange();

            debugTileSelection = debugTileSelection + "\n"
                               + $"Unit movement points: {selectedUnit.getActiveMovementPoints()}\n"
                               + $"Number of reachable nodes: {reachableNodes.Count}";
        }
        else if (selectedUnit != null && 
                 reachableNodes != null &&
                 reachableNodes.Contains(node))
        {
            // movement
            MoveUnit moveUnit = selectedUnit.getMoveUnit();
            moveUnit.TryMove(node, rangeCalculator.GetMovementCostToNode(node));
        }
        else 
        {
            ClearSelectedUnit();
        }
        // Example Actions:
        // - Spend reasources to upgrade this tile
        // - Tell your unit to walk towards this coordinate
        // - Pop-up describing information on tile

        Debug.Log(debugTileSelection);
    }

    private void ClearSelectedUnit()
    {
        if (selectedUnit != null)
        {
            MoveUnit moveUnit = selectedUnit.getMoveUnit();
            moveUnit.UnitMoved -= HandleUnitMoved;

            selectedUnit.setIsActive(false);
            selectedUnit = null;

        }

        reachableNodes = null;
        rangeCalculator = null;

        movementRangeHighlight.ClearHighlight();
    }

    internal void GetSelectedUnitsRange()
    {
        rangeCalculator = new MovementRangeCalculator();
        rangeCalculator.setGridProvider(gridGenScript);

        reachableNodes = rangeCalculator.GetReachableNodes(
            selectedUnit.getCurrentNode(), 
            selectedUnit.getActiveMovementPoints()
        );

        movementRangeHighlight.ShowHighlight(reachableNodes);
    }

    private bool TrySelectUnit(GridNode node)
    {
        if (node.getOccupyingUnit() != null)
        {
            ClearSelectedUnit();

            selectedUnit = node.getOccupyingUnit();
            if (selectedUnit.getActiveMovementPoints() == 0)
            {
                selectedUnit.resetActiveMovementPoints();
            }
            selectedUnit.setIsActive(true);

            MoveUnit moveUnit = selectedUnit.getMoveUnit();
            moveUnit.UnitMoved += HandleUnitMoved;

            return true;
        }
        
        return false;
    }

    private void HandleUnitMoved()
    {
        if (selectedUnit.getActiveMovementPoints() == 0)
        {
            ClearSelectedUnit();
            return;
        }

        GetSelectedUnitsRange();
    }

    private bool TryAttackTarget(GridNode node)
    {
        if (selectedUnit == null || node == null)
        {
            return false;
        }

        Unit targetUnit = node.getOccupyingUnit();

        if (targetUnit != null)
        {
            if (ReferenceEquals(selectedUnit, targetUnit))
            {
                return false;
            }
    
            return UnitAttack.Attack(selectedUnit, targetUnit, gridGenScript);
        }

        BuildingBase targetBuilding = node.getPlacedBuilding();

        if (targetBuilding != null)
        {
            return UnitAttack.Attack(selectedUnit, targetBuilding, gridGenScript);
        }
        
        GameObject targetResource = node.getPOI();

        if(targetResource != null)
        {
            targetResource.GetComponent<ResourceNode>().CaptureNode(selectedUnit.getOwnerId());
        }

        return false;
    }

    private IEnumerator ProcessDelayedClick(Vector3Int cellPosition, GridNode node)
    {
        yield return new WaitForSecondsRealtime(doubleClickThreshold);

        pendingClick = null;
        lastClickedCell = null;

        ProcessTileSelection(cellPosition, node);
    }
}