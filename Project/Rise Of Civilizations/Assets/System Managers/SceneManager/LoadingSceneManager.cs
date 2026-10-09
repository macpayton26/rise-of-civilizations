using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingSceneManager : MonoBehaviour
{
    [Header("Loading Settings")]
    public float waitTime = 3f; // Default 3 seconds wait time

    private void Start()
    {
        StartCoroutine(LoadMapGridAfterDelay());
    }

    private IEnumerator LoadMapGridAfterDelay()
    {
        Debug.Log($"Waiting for {waitTime} seconds...");
        yield return new WaitForSeconds(waitTime);

        GameSceneManager sceneManager = FindFirstObjectByType<GameSceneManager>();
        string targetScene = "MapGridScene";

        if (sceneManager != null)
        {
            targetScene = sceneManager.mapGridScene;
        }

        Debug.Log("Loading Map Grid...");
        AsyncOperation operation = SceneManager.LoadSceneAsync(targetScene);

        while (!operation.isDone)
        {
            yield return null;
        }

        Debug.Log("Map Grid Loaded!");
    }
}