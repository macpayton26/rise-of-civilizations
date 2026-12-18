using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic; // Required for Unity 6 New Input System

public class NewInputGridHighlight : MonoBehaviour
{
    [Header("Input Configurations")]
    [SerializeField] private InputActionReference pointActionReference; 
    // Drag your "Point [Value: Vector2]" action reference from your Input Action Asset asset here

    [Header("Scene References")]
    [SerializeField] private Tilemap targetTilemap;
    [SerializeField] private Camera mainCamera;

    private SpriteRenderer highlightRenderer;
    private InputAction pointAction;

    void Awake()
    {
        highlightRenderer = GetComponent<SpriteRenderer>();

        // Set default fallbacks if left empty in the inspector
        if (mainCamera == null) mainCamera = Camera.main;
        if (targetTilemap == null) targetTilemap = Object.FindAnyObjectByType<Tilemap>();
    }

    void OnEnable()
    {
        // Cache and enable the input reading action safely
        if (pointActionReference != null)
        {
            pointAction = pointActionReference.action;
            pointAction.Enable();
        }
    }

    void OnDisable()
    {
        // Clean up input listeners when object is turned off
        pointAction?.Disable();
    }

    void Update()
    {
        if (targetTilemap == null || mainCamera == null || pointAction == null) return;

        // 1. Read Vector2 screen coordinates out of the New Input System
        Vector2 mouseScreenPos = pointAction.ReadValue<Vector2>();

        // 2. Convert Screen position into 2D World space positions
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0f; 

        // 3. Convert World space coordinates directly into an integer grid-cell coordinate index
        Vector3Int cellPosition = targetTilemap.WorldToCell(mouseWorldPos);

        // 4. Snap the visual overlay selector onto the grid map
        if (targetTilemap.HasTile(cellPosition))
        {
            highlightRenderer.enabled = true;
            
            // Instantly snap to the exact grid space center point
            transform.position = targetTilemap.GetCellCenterWorld(cellPosition);
        }
        else
        {
            // Hide selection overlay when cursor points to empty backdrop space
            highlightRenderer.enabled = false;
        }
    }
}

