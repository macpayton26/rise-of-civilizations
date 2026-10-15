using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MapGridInputHandler : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionProperty exitAction; // Button (ESC Key)
    
    [Header("Scene Settings")]
    public string closingSceneName = "ClosingScene";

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
        if (exitAction.action.triggered)
        {
            Debug.Log("ESC key pressed. Loading closing scene...");
            SceneManager.LoadScene(closingSceneName);
        }
    }
}