using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MapGridInputHandler : MonoBehaviour
{
    [Header("Scene Settings")]
    public string closingSceneName = "ClosingScene";

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("ESC key pressed. Loading closing scene...");
            SceneManager.LoadScene(closingSceneName);
        }
    }
}