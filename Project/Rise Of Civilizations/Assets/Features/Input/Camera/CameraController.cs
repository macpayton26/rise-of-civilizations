using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionProperty moveAction;          // Vector2 (WASD)
    [SerializeField] private InputActionProperty zoomAction;          // Vector2 (Scroll Wheel)
    [SerializeField] private InputActionProperty keyZoomAction;       // Axis / Float (+/- Keys)
    [SerializeField] private InputActionProperty dragHoldAction;      // Button (Right Click)
    [SerializeField] private InputActionProperty mousePositionAction; // Vector2 (Pointer Pos)

    [Header("Pan Settings")]
    public float keyboardPanSpeed = 10f;
    public bool enableMouseDrag = true;

    [Header("Double Right-Click Settings")]
    public float doubleClickThreshold = 0.3f; // Max time between clicks
    public float centerDuration = 0.35f;      // Duration of smooth camera move (seconds)
    private float lastRightClickTime = 0f;
    private Coroutine activeCenterCoroutine;

    [Header("Zoom Settings")]
    public float zoomSpeed = 2f;
    public float keyZoomSpeed = 5f;
    public float minOrthographicSize = 3f;
    public float maxOrthographicSize = 12f;
    public float zoomSmoothTime = 0.1f;

    [Header("Turn Camera Focus")]
    [SerializeField] private bool focusStarterBuildingOnTurnStart = true;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private BuildingManager buildingManager;

    private Camera cam;
    private Tilemap targetTilemap;
    private int gridWidth;
    private int gridHeight;

    private float targetZoom;
    private float zoomVelocity;

    private Vector3 dragOriginWorld;
    private bool isDragging = false;

    private float minX, maxX, minY, maxY;
    private bool boundsInitialized = false;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        targetZoom = cam.orthographicSize;
    }

    private void OnEnable()
    {
        moveAction.action?.Enable();
        zoomAction.action?.Enable();
        keyZoomAction.action?.Enable();
        dragHoldAction.action?.Enable();
        mousePositionAction.action?.Enable();

        if (turnManager == null) turnManager = FindAnyObjectByType<TurnManager>();
        if (buildingManager == null) buildingManager = FindAnyObjectByType<BuildingManager>();

        if (turnManager != null)
            turnManager.OnTurnStarted += HandleTurnStarted;
    }

    private void OnDisable()
    {
        moveAction.action?.Disable();
        zoomAction.action?.Disable();
        keyZoomAction.action?.Disable();
        dragHoldAction.action?.Disable();
        mousePositionAction.action?.Disable();

        if (turnManager != null)
            turnManager.OnTurnStarted -= HandleTurnStarted;
    }

    public void SetMapBounds(int width, int height, Tilemap terrainTilemap)
    {
        gridWidth = width;
        gridHeight = height;
        targetTilemap = terrainTilemap;

        boundsInitialized = true;
        RecalculateBounds();
    }

    private void Update()
    {
        HandleZoom();
        HandleMouseClicksAndDrag();
        HandleKeyboardMovement();
    }

    private void HandleZoom()
    {
        float totalZoomDelta = 0f;

        float scrollInput = zoomAction.action != null ? zoomAction.action.ReadValue<Vector2>().y : 0f;
        if (Mathf.Abs(scrollInput) > 0.01f)
        {
            totalZoomDelta += Mathf.Sign(scrollInput) * zoomSpeed;
        }

        float keyInput = keyZoomAction.action != null ? keyZoomAction.action.ReadValue<float>() : 0f;
        if (Mathf.Abs(keyInput) > 0.01f)
        {
            totalZoomDelta += keyInput * keyZoomSpeed * Time.deltaTime;
        }

        if (Mathf.Abs(totalZoomDelta) > 0.001f)
        {
            targetZoom -= totalZoomDelta;
            targetZoom = Mathf.Clamp(targetZoom, minOrthographicSize, maxOrthographicSize);
        }

        if (!Mathf.Approximately(cam.orthographicSize, targetZoom))
        {
            cam.orthographicSize = Mathf.SmoothDamp(cam.orthographicSize, targetZoom, ref zoomVelocity, zoomSmoothTime);
            ClampAndMove(transform.position);
        }
    }

    private void HandleMouseClicksAndDrag()
    {
        if (!enableMouseDrag) return;

        Vector2 currentMouseScreenPos = mousePositionAction.action.ReadValue<Vector2>();

        // 1. Detect Right Click Down
        if (dragHoldAction.action.WasPressedThisFrame())
        {
            float timeSinceLastClick = Time.time - lastRightClickTime;

            // --- DOUBLE RIGHT-CLICK DETECTED ---
            if (timeSinceLastClick <= doubleClickThreshold)
            {
                Vector3 mouseWorldPos = cam.ScreenToWorldPoint(currentMouseScreenPos);
                Vector3Int clickedCell = targetTilemap.WorldToCell(mouseWorldPos);

                Vector3 cellCenterWorld = targetTilemap.GetCellCenterWorld(clickedCell);
                
                // Start smooth lerp coroutine instead of instant snap
                CenterOnWorldPositionSmooth(cellCenterWorld);

                isDragging = false;
                lastRightClickTime = 0f;
                return;
            }

            lastRightClickTime = Time.time;

            // Stop auto-centering if user initiates manual drag
            StopActiveCenterRoutine();

            dragOriginWorld = cam.ScreenToWorldPoint(currentMouseScreenPos);
            isDragging = true;
        }

        // 2. Dragging Logic
        if (dragHoldAction.action.IsPressed() && isDragging)
        {
            Vector3 currentMouseWorldPos = cam.ScreenToWorldPoint(currentMouseScreenPos);
            Vector3 difference = dragOriginWorld - currentMouseWorldPos;

            Vector3 targetPosition = transform.position + difference;
            ClampAndMove(targetPosition);
        }

        // 3. Right Click Release
        if (dragHoldAction.action.WasReleasedThisFrame())
        {
            isDragging = false;
        }
    }

    private void HandleKeyboardMovement()
    {
        if (isDragging) return;

        Vector2 inputVector = moveAction.action.ReadValue<Vector2>();

        if (inputVector != Vector2.zero)
        {
            // Cancel auto-centering if player uses WASD/Arrows
            StopActiveCenterRoutine();

            Vector3 move = new Vector3(inputVector.x, inputVector.y, 0f).normalized * keyboardPanSpeed * Time.deltaTime;
            Vector3 targetPos = transform.position + move;

            ClampAndMove(targetPos);
        }
    }

    private void HandleTurnStarted(int activePlayerId, int turnNumber)
    {
        if (!focusStarterBuildingOnTurnStart || buildingManager == null)
            return;

        foreach (BuildingBase building in buildingManager.ActiveBuildings)
        {
            if (building is StarterBuilding && building.PlayerID == activePlayerId)
            {
                CenterOnWorldPositionSmooth(building.transform.position);
                return;
            }
        }
    }

    public void CenterOnWorldPosition(Vector3 targetWorldPos)
    {
        StopActiveCenterRoutine();
        Vector3 targetCameraPos = new Vector3(targetWorldPos.x, targetWorldPos.y, transform.position.z);
        ClampAndMove(targetCameraPos);
    }

    public void CenterOnWorldPositionSmooth(Vector3 targetWorldPos)
    {
        StopActiveCenterRoutine();
        activeCenterCoroutine = StartCoroutine(SmoothCenterRoutine(targetWorldPos));
    }

    private IEnumerator SmoothCenterRoutine(Vector3 targetWorldPos)
    {
        Vector3 startPos = transform.position;
        
        // Calculate clamped target location
        float clampedTargetX = Mathf.Clamp(targetWorldPos.x, minX, maxX);
        float clampedTargetY = Mathf.Clamp(targetWorldPos.y, minY, maxY);
        Vector3 targetCameraPos = new Vector3(clampedTargetX, clampedTargetY, transform.position.z);

        float elapsedTime = 0f;

        while (elapsedTime < centerDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / centerDuration;

            // Ease in/out smooth step S-curve
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(startPos, targetCameraPos, smoothT);
            yield return null;
        }

        transform.position = targetCameraPos;
        activeCenterCoroutine = null;
    }

    private void StopActiveCenterRoutine()
    {
        if (activeCenterCoroutine != null)
        {
            StopCoroutine(activeCenterCoroutine);
            activeCenterCoroutine = null;
        }
    }

    private void RecalculateBounds()
    {
        if (targetTilemap == null) return;

        Vector3 minMapPos = targetTilemap.CellToWorld(new Vector3Int(0, 0, 0));
        Vector3 maxMapPos = targetTilemap.CellToWorld(new Vector3Int(gridWidth, gridHeight, 0));

        minX = minMapPos.x - 1f;
        maxX = maxMapPos.x + 1f;
        minY = minMapPos.y - 1f;
        maxY = maxMapPos.y + 1f;
    }

    private void ClampAndMove(Vector3 targetPos)
    {
        if (!boundsInitialized)
        {
            transform.position = targetPos;
            return;
        }

        float clampedX = Mathf.Clamp(targetPos.x, minX, maxX);
        float clampedY = Mathf.Clamp(targetPos.y, minY, maxY);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}