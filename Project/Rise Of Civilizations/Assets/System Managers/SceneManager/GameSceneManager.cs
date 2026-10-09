using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public string loadingScene = "LoadingScene";
    public string mapGridScene = "MapGridScene";
    public string closingScene = "ClosingScene";
    public string mainmenu = "MainMenu";
    public string how2play = "HowToPlay";

    // PLAY BUTTON: Goes from Title Screen to Main Menu
    public void PlayGame()
    {
        Debug.Log("Play Button Clicked!");
        SceneManager.LoadScene(mainmenu);
    }

    // MAIN MENU BUTTON 1: Opens the How To Play scene
    public void OpenHowToPlay()
    {
        Debug.Log("How To Play Button Clicked!");
        SceneManager.LoadScene(how2play);
    }

    // MAIN MENU BUTTON 2: Starts the Map Grid via the Loading Scene
    public void StartMapGridWithLoading()
    {
        Debug.Log("Starting Map Grid via Loading Scene...");
        SceneManager.LoadScene(loadingScene);
    }

    // MAIN MENU BUTTON 3: Opens the Closing Scene (which will then quit after a delay)
    public void Exit()
    {
        Debug.Log("Close/Exit Button Clicked!");
        SceneManager.LoadScene(closingScene);
    }

    // UTILITY: Go back to Main Menu from other scenes (like HowToPlay)
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainmenu);
    }
}