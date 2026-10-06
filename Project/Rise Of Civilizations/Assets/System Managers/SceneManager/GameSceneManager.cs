using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameSceneManager : MonoBehaviour
{
    public string loadingSceneName = "LoadingScene";
    public string mapGridSceneName = "MapGridScene";
    public string closingSceneName = "ClosingScene";

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    // PLAY BUTTON
    public void PlayGame()
    {
        Debug.Log("Play Button Clicked!");

        SceneManager.LoadScene(loadingSceneName);
    }

    // LOADING SCENE
    public void LoadMapGrid()
    {
        StartCoroutine(LoadMapGridAsync());
    }

    private IEnumerator LoadMapGridAsync()
    {
        Debug.Log("Loading Map Grid...");

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(mapGridSceneName);

        while (!operation.isDone)
        {
            yield return null;
        }

        Debug.Log("Map Grid Loaded!");
    }

    // CLOSE BUTTON
    public void CloseGame()
    {
        Debug.Log("Close Button Clicked!");

        SceneManager.LoadScene(closingSceneName);
    }
}