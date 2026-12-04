using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;

public class TileSelectionManager : MonoBehaviour
{
    public GridGenerator gridGenScript;

    private int currentPlayerId = 1;

    [Header("Input Action References")]
    [SerializeField] private InputActionReference pointActionReference;  // Your Vector2 position action
    [SerializeField] private InputActionReference clickActionReference;  // Your Button click action
    private float lastClickTime = -1f;
    private const float doubleClickThreshold = 0.3f;
    private Coroutine pendingClick;
    private Vector3Int? lastClickedCell = null;
    private InputAction pointAction;
    private InputAction clickAction;

    [Header("Scene References")]
    [SerializeField] private Tilemap targetTilemap;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private MovementRangeHighlightController movementRangeHighlight;
    [SerializeField] private AttackRangeHighlightController attackRangeHighlight;

    private Unit selectedUnit;
    private MovementRangeCalculator rangeCalculator;
    private HashSet<GridNode> reachableNodes;
    private enum SelectionModes
    {
        Movement,
        Attack
    }

    SelectionModes currentMode = SelectionModes.Movement;

    public void SetCurrentPlayerId(int playerId)
    {
        if (pendingClick != null)
        {
            StopCoroutine(pendingClick);
            pendingClick = null;
        }

        lastClickedCell = null;
        lastClickTime = -1f;
        currentPlayerId = playerId;
        ClearSelectedUnit();
    }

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
        if (TurnManager.Instance != null && !TurnManager.Instance.CanAcceptPlayerInput)
            return;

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

                Unit clickedUnit = node.getOccupyingUnit();

                if ((selectedUnit != null) && ReferenceEquals(clickedUnit, selectedUnit))
                {
                    ToggleSelectionMode();
                    Debug.Log($"Selection mode: {currentMode.ToString()}");
                } 
                else if (clickedUnit != null)
                {
                    if (TrySelectUnit(node))
                    {
                        GetSelectedUnitsMovementRange();
                    }
                    Debug.Log($"Selection mode: {currentMode.ToString()}");
                }
                else
                {
                    ClearSelectedUnit();
                    Debug.Log($"Selection mode: {currentMode.ToString()}");
                }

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
        if (currentMode == SelectionModes.Attack)
        {
            if ((node.getOccupyingUnit() == null) && (node.getPlacedBuilding() == null) && (node.getPOI() == null)) 
            {
                ClearSelectedUnit();
            }
            else if (selectedUnit != null && !ReferenceEquals(node.getOccupyingUnit(), selectedUnit))
            {
                TryAttackTarget(node);
            }

            return;
        }

        BuildingBase building = node.getPlacedBuilding();
        if (building != null)
        {
            if (building.PlayerID == currentPlayerId && building is StarterBuilding starterBuilding)
            {
                if (UnitCatalogUI.Instance != null)
                {
                    UnitCatalogUI.Instance.OpenPanel(starterBuilding);
                    Debug.Log($"Opened Unit Catalog for Starter Building at {coordinates}");
                }
                return; // Stop further selection logic (like selecting units or moving)
            }
        }

        string debugTileSelection = $"Successfully selected GridNode: '{node.getTerrainType()}' at Grid Coordinates: {coordinates}\n" +
                                    $"Current selection mode: {currentMode.ToString()}";
        

        bool tryToSelectUnit = TrySelectUnit(node);

        // Your gameplay logic goes here!
        debugTileSelection = debugTileSelection + $"\nHas unit: {tryToSelectUnit}";

        if (tryToSelectUnit)
        {
            GetSelectedUnitsMovementRange();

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

    private void ClearSelectedUnit(){
        if (selectedUnit != null)
        {
            MoveUnit moveUnit = selectedUnit.getMoveUnit();
            if (moveUnit != null) // <-- Add this check
            {
                moveUnit.UnitMoved -= HandleUnitMoved;
            }

            selectedUnit.setIsActive(false);
            selectedUnit = null;
        }

        reachableNodes = null;
        rangeCalculator = null;
        currentMode = SelectionModes.Movement;

        if (movementRangeHighlight != null)
            movementRangeHighlight.ClearHighlight();
            
        if (attackRangeHighlight != null)
            attackRangeHighlight.ClearHighlight();
    }

    internal void GetSelectedUnitsMovementRange()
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
        Unit candidate = node.getOccupyingUnit();
        if (candidate != null && candidate.getOwnerId() == currentPlayerId && candidate.CanAct)
        {
            ClearSelectedUnit();

            selectedUnit = candidate;
            selectedUnit.setIsActive(true);

            MoveUnit moveUnit = selectedUnit.getMoveUnit();
            if (moveUnit != null)
            {
                moveUnit.UnitMoved += HandleUnitMoved;
            }

            return true;
        }

        return false;
    }

    private void HandleUnitMoved()
    {
        if (selectedUnit == null || !selectedUnit.CanAct)
        {
            ClearSelectedUnit();
            return;
        }

        // Keep selected if 0 MP remains so the player can still double-click to attack
        if (selectedUnit.getActiveMovementPoints() == 0)
        {
            movementRangeHighlight?.ClearHighlight();
            reachableNodes = null;
            return;
        }

        GetSelectedUnitsMovementRange();
    }

    private bool TryAttackTarget(GridNode node)
    {
        if (selectedUnit == null || node == null || !selectedUnit.CanAttack)
            return false;

        bool actionSucceeded = false;

        Unit targetUnit = node.getOccupyingUnit();
        if (targetUnit != null)
        {
            if (ReferenceEquals(selectedUnit, targetUnit))
                return false;

            actionSucceeded = UnitAttack.Attack(selectedUnit, targetUnit, gridGenScript);
        }
        else if (node.getPlacedBuilding() != null)
        {
            actionSucceeded = UnitAttack.Attack(selectedUnit, node.getPlacedBuilding(), gridGenScript);
        }
        else if (node.getPOI() != null)
        {
            actionSucceeded = TryCaptureResourceNode(node);
        }

        if (actionSucceeded && (selectedUnit == null || !selectedUnit.CanAct))
        {
            ClearSelectedUnit();
        }

        return actionSucceeded;
    }

    private bool TryCaptureResourceNode(GridNode node)
    {
        ResourceNode resourceNode = node.getPOI().GetComponent<ResourceNode>();
        if (resourceNode == null || resourceNode.ownerPlayerID == selectedUnit.getOwnerId())
            return false;

        AttackRangeCalculator rangeCalc = new AttackRangeCalculator();
        rangeCalc.setGridProvider(gridGenScript);
        HashSet<GridNode> validNodes = rangeCalc.GetAttackableNodes(selectedUnit.getCurrentNode());
        if (!validNodes.Contains(node))
        {
            Debug.Log("Resource node is out of range to capture.");
            return false;
        }

        resourceNode.CaptureNode(selectedUnit.getOwnerId());
        selectedUnit.ConsumeAttackAction();
        return true;
    }

    private void GetSelectedUnitsAttackRange()
    {
        AttackRangeCalculator attackRangeCalculator = new AttackRangeCalculator();
        attackRangeCalculator.setGridProvider(gridGenScript);

        HashSet<GridNode> attackableNodes = attackRangeCalculator.GetAttackableNodes(selectedUnit.getCurrentNode());

        attackRangeHighlight.ShowHighlight(attackableNodes);
    }

    private IEnumerator ProcessDelayedClick(Vector3Int cellPosition, GridNode node)
    {
        yield return new WaitForSecondsRealtime(doubleClickThreshold);

        pendingClick = null;
        lastClickedCell = null;

        ProcessTileSelection(cellPosition, node);
    }

    private void ToggleSelectionMode()
    {
        if (selectedUnit == null) return;

        if (currentMode == SelectionModes.Movement)
        {
            if (!selectedUnit.CanAttack)
            {
                Debug.Log("Unit has already attacked this turn.");
                return;
            }

            currentMode = SelectionModes.Attack;
            movementRangeHighlight?.ClearHighlight();
            GetSelectedUnitsAttackRange();
        }
        else
        {
            currentMode = SelectionModes.Movement;
            attackRangeHighlight?.ClearHighlight();
            GetSelectedUnitsMovementRange();
        }
    }

}