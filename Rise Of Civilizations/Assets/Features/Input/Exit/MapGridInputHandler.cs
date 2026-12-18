using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MapGridInputHandler : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionProperty exitAction; // Button (ESC Key)

    [Header("Scene Settings")]
    public string closingSceneName = "ClosingScene";

    [Header("Cancel References (Optional)")]
    [SerializeField] private TileSelectionManager tileSelectionManager;

    private void Awake()
    {
        if (tileSelectionManager == null)
            tileSelectionManager = FindAnyObjectByType<TileSelectionManager>();
    }

    private void OnEnable()
    {
        exitAction.action?.Enable();
    }

    private void OnDisable()
    {
        exitAction.action?.Disable();
    }

    private void Update()
    {
        if (exitAction.action != null && exitAction.action.triggered)
        {
            // Close open Unit Catalog panel before exiting
            if (UnitCatalogUI.Instance != null && UnitCatalogUI.Instance.IsOpen)
            {
                UnitCatalogUI.Instance.ClosePanel();
                return;
            }

            // Deselect active unit before exiting
            if (tileSelectionManager != null && tileSelectionManager.HasSelectedUnit)
            {
                tileSelectionManager.DeselectUnit();
                return;
            }

            // Debug.Log("ESC key pressed. Loading closing scene...");
            // SceneManager.LoadScene(closingSceneName);
        }
    }
}