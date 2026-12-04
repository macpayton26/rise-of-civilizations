using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class TileSelectionManager : MonoBehaviour
{
    public GridGenerator gridGenScript;

    private int currentPlayerId = 1;

    [Header("Input Action References")]
    [SerializeField] private InputActionReference pointActionReference;  // Your Vector2 position action
    [SerializeField] private InputActionReference clickActionReference;  // Your Button click action
    private InputAction pointAction;
    private InputAction clickAction;
    private bool clickPending;

    [Header("Scene References")]
    [SerializeField] private Tilemap targetTilemap;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private MovementRangeHighlightController movementRangeHighlight;
    [SerializeField] private AttackRangeHighlightController attackRangeHighlight;
    [SerializeField] private CameraController cameraController;

    private Unit selectedUnit;
    private MovementRangeCalculator rangeCalculator;
    private HashSet<GridNode> reachableNodes;
    private HashSet<GridNode> attackableTargetNodes;

    public bool HasSelectedUnit => selectedUnit != null;

    public void SetCurrentPlayerId(int playerId)
    {
        clickPending = false;
        currentPlayerId = playerId;
        ClearSelectedUnit();
    }

    public void DeselectUnit()
    {
        ClearSelectedUnit();
    }

    void Awake()
    {
        // Set default fallbacks if left empty in the inspector
        if (mainCamera == null) mainCamera = Camera.main;
        if (targetTilemap == null) targetTilemap = Object.FindAnyObjectByType<Tilemap>();
        if (cameraController == null) cameraController = Object.FindAnyObjectByType<CameraController>();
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
        clickPending = false;
    }

    void Update()
    {
        if (TurnManager.Instance != null && !TurnManager.Instance.CanAcceptPlayerInput)
        {
            clickPending = false;
            return;
        }

        if (clickPending)
        {
            clickPending = false;
            HandleTileClick();
        }

        if (UnitCatalogUI.Instance != null && UnitCatalogUI.Instance.IsOpen)
            return;

        // Press Tab to cycle to the next unit that can still act this turn
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            SelectNextActionableUnit();
        }
    }

    // Queue the click so UI raycast check runs safely inside Update() instead of the InputSystem callback
    private void OnTileClicked(InputAction.CallbackContext context)
    {
        clickPending = true;
    }

    private void HandleTileClick()
    {
        if (targetTilemap == null || mainCamera == null || pointAction == null)
            return;

        // Prevent clicking through UI panels/buttons onto the map
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 mouseScreenPos = pointAction.ReadValue<Vector2>();
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f;

        Vector3Int cellPosition = targetTilemap.WorldToCell(mouseWorldPos);

        if (targetTilemap.HasTile(cellPosition))
        {
            GridNode node = gridGenScript.GetNodeFromPosition(cellPosition);
            if (node != null)
            {
                ProcessTileSelection(cellPosition, node);
            }
            else
            {
                ClearSelectedUnit();
            }
        }
        else
        {
            ClearSelectedUnit();
        }
    }

    private void ProcessTileSelection(Vector3Int coordinates, GridNode node)
    {
        // 1. Context-sensitive Attack / Capture: clicking any red-highlighted target in range acts immediately
        if (selectedUnit != null &&
            selectedUnit.CanAttack &&
            attackableTargetNodes != null &&
            attackableTargetNodes.Contains(node))
        {
            TryAttackTarget(node);
            return;
        }

        // 2. Friendly unit click: deselect if same unit, or switch selection immediately
        Unit clickedUnit = node.getOccupyingUnit();
        if (clickedUnit != null && clickedUnit.getOwnerId() == currentPlayerId)
        {
            if (ReferenceEquals(clickedUnit, selectedUnit))
            {
                ClearSelectedUnit();
                return;
            }

            if (clickedUnit.CanAct)
            {
                SelectUnit(clickedUnit);
            }
            else
            {
                ClearSelectedUnit();
            }
            return;
        }

        // 3. Friendly Starter Building: open Unit Catalog
        BuildingBase building = node.getPlacedBuilding();
        if (building != null && building.PlayerID == currentPlayerId && building is StarterBuilding starterBuilding)
        {
            ClearSelectedUnit();
            if (UnitCatalogUI.Instance != null)
            {
                UnitCatalogUI.Instance.OpenPanel(starterBuilding);
                Debug.Log($"Opened Unit Catalog for Starter Building at {coordinates}");
            }
            return;
        }

        // 4. Context-sensitive Movement: clicking any blue-highlighted reachable tile moves immediately
        if (selectedUnit != null &&
            reachableNodes != null &&
            reachableNodes.Contains(node))
        {
            MoveUnit moveUnit = selectedUnit.getMoveUnit();
            if (moveUnit != null)
            {
                List<GridNode> path = rangeCalculator.GetPathToNode(node);
                int cost = rangeCalculator.GetMovementCostToNode(node);
                moveUnit.TryMove(node, cost, path);
            }
            return;
        }

        // 5. Clicking empty/unreachable space deselects the current unit
        ClearSelectedUnit();
    }

    private void SelectUnit(Unit unit)
    {
        ClearSelectedUnit();

        selectedUnit = unit;
        selectedUnit.setIsActive(true);

        MoveUnit moveUnit = selectedUnit.getMoveUnit();
        if (moveUnit != null)
        {
            moveUnit.UnitMoved += HandleUnitMoved;
        }

        RefreshSelectedUnitHighlights();
    }

    private void ClearSelectedUnit()
    {
        if (selectedUnit != null)
        {
            MoveUnit moveUnit = selectedUnit.getMoveUnit();
            if (moveUnit != null)
            {
                moveUnit.UnitMoved -= HandleUnitMoved;
            }

            selectedUnit.setIsActive(false);
            selectedUnit = null;
        }

        reachableNodes = null;
        attackableTargetNodes = null;
        rangeCalculator = null;

        if (movementRangeHighlight != null)
            movementRangeHighlight.ClearHighlight();

        if (attackRangeHighlight != null)
            attackRangeHighlight.ClearHighlight();
    }

    internal void GetSelectedUnitsMovementRange()
    {
        RefreshSelectedUnitHighlights();
    }

    private void RefreshSelectedUnitHighlights()
    {
        if (selectedUnit == null || selectedUnit.getCurrentNode() == null)
        {
            ClearSelectedUnit();
            return;
        }

        // 1. Compute valid attack/capture targets currently in range
        attackableTargetNodes = new HashSet<GridNode>();
        if (selectedUnit.CanAttack)
        {
            AttackRangeCalculator attackRangeCalculator = new AttackRangeCalculator();
            attackRangeCalculator.setGridProvider(gridGenScript);
            HashSet<GridNode> rawAttackNodes = attackRangeCalculator.GetAttackableNodes(selectedUnit.getCurrentNode());

            foreach (GridNode candidate in rawAttackNodes)
            {
                if (IsValidActionTarget(candidate))
                {
                    attackableTargetNodes.Add(candidate);
                }
            }
        }

        // 2. Compute reachable movement tiles
        if (selectedUnit.getActiveMovementPoints() > 0)
        {
            rangeCalculator = new MovementRangeCalculator();
            rangeCalculator.setGridProvider(gridGenScript);
            reachableNodes = rangeCalculator.GetReachableNodes(
                selectedUnit.getCurrentNode(),
                selectedUnit.getActiveMovementPoints()
            );

            // Avoid stacking blue movement highlight under red attack/capture target highlights
            HashSet<GridNode> movementDisplayNodes = new HashSet<GridNode>(reachableNodes);
            movementDisplayNodes.ExceptWith(attackableTargetNodes);
            movementRangeHighlight?.ShowHighlight(movementDisplayNodes);
        }
        else
        {
            rangeCalculator = null;
            reachableNodes = null;
            movementRangeHighlight?.ClearHighlight();
        }

        // 3. Show red highlights on actionable targets in range
        if (attackableTargetNodes.Count > 0)
        {
            attackRangeHighlight?.ShowHighlight(attackableTargetNodes);
        }
        else
        {
            attackRangeHighlight?.ClearHighlight();
        }
    }

    private bool IsValidActionTarget(GridNode node)
    {
        if (node == null || selectedUnit == null)
            return false;

        int ownerId = selectedUnit.getOwnerId();

        Unit targetUnit = node.getOccupyingUnit();
        if (targetUnit != null)
        {
            return targetUnit.getOwnerId() != ownerId && !ReferenceEquals(targetUnit, selectedUnit);
        }

        BuildingBase targetBuilding = node.getPlacedBuilding();
        if (targetBuilding != null)
        {
            return targetBuilding.PlayerID != ownerId;
        }

        GameObject poi = node.getPOI();
        if (poi != null)
        {
            ResourceNode resourceNode = poi.GetComponent<ResourceNode>();
            if (resourceNode != null && resourceNode.ownerPlayerID != ownerId)
            {
                return true;
            }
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

        RefreshSelectedUnitHighlights();

        // Auto-deselect if 0 MP remains and there are no valid targets to attack/capture
        bool hasMovementLeft = selectedUnit.getActiveMovementPoints() > 0 && reachableNodes != null && reachableNodes.Count > 0;
        bool hasTargetsInRange = selectedUnit.CanAttack && attackableTargetNodes != null && attackableTargetNodes.Count > 0;

        if (!hasMovementLeft && !hasTargetsInRange)
        {
            ClearSelectedUnit();
        }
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

        if (actionSucceeded)
        {
            if (selectedUnit == null || !selectedUnit.CanAct)
            {
                ClearSelectedUnit();
            }
            else
            {
                RefreshSelectedUnitHighlights();
            }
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

    private void SelectNextActionableUnit()
    {
        Player activePlayer = PlayerManager.GetPlayerByID(currentPlayerId);
        if (activePlayer == null)
            return;

        Unit[] units = activePlayer.GetUnits();
        List<Unit> actionableUnits = new List<Unit>();
        foreach (Unit unit in units)
        {
            if (unit != null && unit.CanAct && unit.getCurrentNode() != null)
            {
                actionableUnits.Add(unit);
            }
        }

        if (actionableUnits.Count == 0)
            return;

        int nextIndex = 0;
        if (selectedUnit != null)
        {
            int currentIndex = actionableUnits.IndexOf(selectedUnit);
            if (currentIndex >= 0)
            {
                nextIndex = (currentIndex + 1) % actionableUnits.Count;
            }
        }

        Unit nextUnit = actionableUnits[nextIndex];
        SelectUnit(nextUnit);

        if (cameraController != null && nextUnit.getCurrentNode() != null)
        {
            cameraController.CenterOnWorldPositionSmooth(nextUnit.getCurrentNode().WorldPosition);
        }
    }
}