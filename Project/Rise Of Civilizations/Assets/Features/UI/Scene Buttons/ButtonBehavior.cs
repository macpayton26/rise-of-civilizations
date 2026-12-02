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
        /*if (UnitCatalogUI.Instance != null){
            UnitCatalogUI.Instance.ClosePanel();
        }*/
    }

    // --- Unit Catalog: Add Unit Behaviors ---

    public void AddArcher()
    {
        Debug.Log("Add Archer Button Clicked!");
        /*if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OnClickAddArcher();
        }*/
    }

    public void AddSwordsman()
    {
        Debug.Log("Add Swordsman Button Clicked!");
        /*if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OnClickAddSwordsman();
        }*/
    }

    public void AddCavalry()
    {
        Debug.Log("Add Cavalry Button Clicked!");
        /*if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OnClickAddCavalry();
        }*/
    }

    // --- Unit Catalog: Remove Unit Behaviors ---

    public void RemoveArcher()
    {
        Debug.Log("Remove Archer Button Clicked!");
        /*if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OnClickRemoveArcher();
        }*/
    }

    public void RemoveSwordsman()
    {
        Debug.Log("Remove Swordsman Button Clicked!");
        /*if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OnClickRemoveSwordsman();
        }*/
    }

    public void RemoveCavalry()
    {
        Debug.Log("Remove Cavalry Button Clicked!");
        /*if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.OnClickRemoveCavalry();
        }*/
    }
}