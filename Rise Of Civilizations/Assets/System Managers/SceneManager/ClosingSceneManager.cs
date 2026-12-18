using UnityEngine;
using System.Collections;

public class ClosingSceneManager : MonoBehaviour
{
    [Header("Closing Settings")]
    public float quitDelay = 3f; // Time to show the closing scene before quitting

    private void Start()
    {
        StartCoroutine(QuitAfterDelay());
    }

    private IEnumerator QuitAfterDelay()
    {
        Debug.Log("Goodbye :,)");

        yield return new WaitForSeconds(quitDelay);

        #if UNITY_EDITOR
        // Stop play mode in the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        // Quit application (works in builds)
        Application.Quit();
        #endif
    }
}
