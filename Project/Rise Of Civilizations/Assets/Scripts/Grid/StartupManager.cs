using UnityEngine;

public class StartupManager : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gridGenerator.InitializeGrid();
    }
}
