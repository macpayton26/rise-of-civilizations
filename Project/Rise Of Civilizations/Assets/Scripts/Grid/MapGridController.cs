using UnityEngine;
using UnityEngine.InputSystem;

public class MapGridController : MonoBehaviour
{
    private Renderer tilemapRenderer;
    private Material gridMaterial;

    // Hardcode your shader reference names to avoid typos
    private static readonly int ShaderThicknessID = Shader.PropertyToID("_GridThickness");
    private static readonly int ShaderColorID = Shader.PropertyToID("_GridColor");

    [Header("Default Grid Settings")]
    [Range(0f, 0.1f)] public float defaultThickness = 0.02f;
    public Color defaultColor = Color.white;

    private bool isGridOn = true;
    private float currentSavedThickness;

    void Awake()
    {
        // Get the renderer component
        tilemapRenderer = GetComponent<Renderer>();
        
        // Use .material to automatically instantiate a runtime clone.
        // This ensures changes only affect this specific object, not the source file.
        gridMaterial = tilemapRenderer.material;

        // Set initial values
        currentSavedThickness = defaultThickness;
        SetGridThickness(defaultThickness);
        SetGridColor(defaultColor);
    }

    /// Changes the thickness of the grid lines instantly.
    public void SetGridThickness(float thickness)
    {
        if (isGridOn)
        {
            currentSavedThickness = thickness;
            gridMaterial.SetFloat(ShaderThicknessID, thickness);
        }
        else
        {
            // If grid is off, save it for later when we turn it back on
            currentSavedThickness = thickness;
        }
    }

    /// Changes the color of the grid lines instantly.
    public void SetGridColor(Color newColor)
    {
        gridMaterial.SetColor(ShaderColorID, newColor);
    }

    /// Toggles the grid visibility on or off.
    public void ToggleGrid(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            SetGridActive(!isGridOn);
        }
        
    }

    /// Explicitly sets the grid visibility state.
    public void SetGridActive(bool state)
    {
        isGridOn = state;

        if (isGridOn)
        {
            // Restore the line thickness
            gridMaterial.SetFloat(ShaderThicknessID, currentSavedThickness);
        }
        else
        {
            // Force thickness to 0 to completely hide the lines visually
            gridMaterial.SetFloat(ShaderThicknessID, 0f);
        }
    }

    // void Update()
    // {
    //     // Toggles the grid whenever the G key is pressed
    //     if (Input.GetKeyDown(KeyCode.G))
    //     {
    //         ToggleGrid();
    //     }
    // }

}
