using UnityEngine;
using System.Collections;

public class ClosingSceneManager : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(QuitAfterDelay());
    }

    private IEnumerator QuitAfterDelay()
    {
        Debug.Log("Goodbye :,)");

        yield return new WaitForSeconds(2f);

        Application.Quit();
    }
}