using UnityEngine;

public class ButtonBehavior : MonoBehaviour
{   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        //empty
    }

    public void play(){
        //play button is clicked, use temporary test-01 function
        Debug.Log("Play Button Clicked!");
        Button.Test_01_Open2DLandingPage();
    }

    public void close_application(){
        // button is clicked, close the applicication
        Debug.Log("Close Button Clicked!");
        Debug.Log("Goodbye :,)");
        Application.Quit();
        
    }

      // --- Button Click Handler for Exit ---
    public void close_panel(){
        Debug.Log("Exit Button Clicked!");
        Debug.Log("Unit Catalog Panel Closed");
        if (UnitCatalogUI.Instance != null){
            UnitCatalogUI.Instance.ClosePanel();
        }
    }

}
