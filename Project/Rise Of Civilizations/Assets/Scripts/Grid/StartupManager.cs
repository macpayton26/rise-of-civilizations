using UnityEngine;

public class StartupManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private GridPlacement gridPlacement;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gridGenerator.InitializeGrid();
        gridPlacement.PlaceInitialUnits();
    }
}
