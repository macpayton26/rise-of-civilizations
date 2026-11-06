using UnityEngine;
using UnityEngine.UI;

public class UnitCatalogUI : MonoBehaviour
{
    public static UnitCatalogUI Instance { get; private set; }

    [Header("Panel Reference")]
    public GameObject unitCatalogPanel;

    [Header("Active Unit Count Texts")]
    public Text archerCountText;
    public Text swordsmanCountText;
    public Text cavalryCountText;

    [Header("Feedback Message Text (Optional)")]
    public Text feedbackMessageText;

    private StarterBuilding currentBuilding;
    private Player currentPlayer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (unitCatalogPanel != null)
        {
            unitCatalogPanel.SetActive(false);
        }

        // Automatically find and assign text components by child object name if not wired in Inspector
        if (archerCountText == null) archerCountText = FindChildText("total_active_archer");
        if (swordsmanCountText == null) swordsmanCountText = FindChildText("total_active_swordsmen");
        if (cavalryCountText == null) cavalryCountText = FindChildText("total_active_cavalry");
    }

    public void OpenPanel(StarterBuilding building)
    {
        currentBuilding = building;
        currentPlayer = PlayerManager.GetPlayerByID(building.PlayerID);

        if (unitCatalogPanel != null)
        {
            unitCatalogPanel.SetActive(true);
        }
        RefreshUI();
    }

    public void ClosePanel()
    {
        if (unitCatalogPanel != null)
        {
            unitCatalogPanel.SetActive(false);
        }
        currentBuilding = null;
        currentPlayer = null;
    }

    // --- Button Click Handlers for Archer ---
    public void OnClickAddArcher()
    {
        if (currentPlayer == null || currentBuilding == null) return;

        GridNode spawnNode = FindValidSpawnNode();
        if (spawnNode == null)
        {
            ShowMessage("not enough resources / no army unit available");
            return;
        }

        bool success = currentPlayer.create_and_add_Unit(Unit.UnitTypeEnum.Archer, spawnNode);
        if (success)
        {
            RefreshUI();
            ShowMessage("");
        }
        else
        {
            ShowMessage("not enough resources / no army unit available");
        }
    }

    public void OnClickRemoveArcher()
    {
        if (currentPlayer == null) return;

        bool success = currentPlayer.remove_and_delete_Unit(Unit.UnitTypeEnum.Archer);
        if (success)
        {
            RefreshUI();
            ShowMessage("");
        }
        else
        {
            ShowMessage("not enough resources / no army unit available");
        }
    }

    // --- Button Click Handlers for Swordsman ---
    public void OnClickAddSwordsman()
    {
        if (currentPlayer == null || currentBuilding == null) return;

        GridNode spawnNode = FindValidSpawnNode();
        if (spawnNode == null)
        {
            ShowMessage("not enough resources / no army unit available");
            return;
        }

        bool success = currentPlayer.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, spawnNode);
        if (success)
        {
            RefreshUI();
            ShowMessage("");
        }
        else
        {
            ShowMessage("not enough resources / no army unit available");
        }
    }

    public void OnClickRemoveSwordsman()
    {
        if (currentPlayer == null) return;

        bool success = currentPlayer.remove_and_delete_Unit(Unit.UnitTypeEnum.Swordsman);
        if (success)
        {
            RefreshUI();
            ShowMessage("");
        }
        else
        {
            ShowMessage("not enough resources / no army unit available");
        }
    }

    // --- Button Click Handlers for Cavalry ---
    public void OnClickAddCavalry()
    {
        if (currentPlayer == null || currentBuilding == null) return;

        GridNode spawnNode = FindValidSpawnNode();
        if (spawnNode == null)
        {
            ShowMessage("not enough resources / no army unit available");
            return;
        }

        bool success = currentPlayer.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, spawnNode);
        if (success)
        {
            RefreshUI();
            ShowMessage("");
        }
        else
        {
            ShowMessage("not enough resources / no army unit available");
        }
    }

    public void OnClickRemoveCavalry()
    {
        if (currentPlayer == null) return;

        bool success = currentPlayer.remove_and_delete_Unit(Unit.UnitTypeEnum.Cavalry);
        if (success)
        {
            RefreshUI();
            ShowMessage("");
        }
        else
        {
            ShowMessage("not enough resources / no army unit available");
        }
    }

    // --- Helper Methods ---

    private GridNode FindValidSpawnNode()
    {
        if (currentBuilding == null) return null;
        GridNode buildingNode = currentBuilding.getCurrentNode();
        if (buildingNode == null) return null;

        if (buildingNode.isWalkable && !buildingNode.isUnitPresent)
        {
            return buildingNode;
        }

        return null;
    }

    public void RefreshUI()
    {
        if (currentPlayer == null) return;

        int archerCount = 0;
        int swordsmanCount = 0;
        int cavalryCount = 0;

        foreach (var unit in currentPlayer.GetUnits())
        {
            if (unit == null) continue;
            switch (unit.getUnitType())
            {
                case Unit.UnitTypeEnum.Archer: archerCount++; break;
                case Unit.UnitTypeEnum.Swordsman: swordsmanCount++; break;
                case Unit.UnitTypeEnum.Cavalry: cavalryCount++; break;
            }
        }

        // Update Catalog active counts with "Active : X" format
        if (archerCountText) archerCountText.text = $"Active : {archerCount}";
        if (swordsmanCountText) swordsmanCountText.text = $"Active : {swordsmanCount}";
        if (cavalryCountText) cavalryCountText.text = $"Active : {cavalryCount}";

        // Update Player Profile Panel resources automatically
        PlayerStatusPanel statusPanel = FindFirstObjectByType<PlayerStatusPanel>();
        if (statusPanel != null)
        {
            statusPanel.UpdatePanel(currentPlayer);
        }
    }

    private Text FindChildText(string childName)
    {
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name == childName)
            {
                return t.GetComponent<Text>();
            }
        }
        return null;
    }

    private void ShowMessage(string message)
    {
        if (feedbackMessageText != null)
        {
            feedbackMessageText.text = message;
        }
        else if (!string.IsNullOrEmpty(message))
        {
            Debug.Log(message);
        }
    }
}