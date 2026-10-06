using UnityEngine;

public class LoadingSceneManager : MonoBehaviour
{
    private void Start()
    {
        GameSceneManager sceneManager =
            FindFirstObjectByType<GameSceneManager>();

        if (sceneManager != null)
        {
            sceneManager.LoadMapGrid();
        }
        else
        {
            Debug.LogError("GameSceneManager was not found!");
        }
    }
}



