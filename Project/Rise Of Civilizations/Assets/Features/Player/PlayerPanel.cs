using UnityEngine;
using TMPro;

public class PlayerPanel : MonoBehaviour
{
    [SerializeField] private TurnManager turnManager;

    [Header("UI Text References")]
    public TextMeshProUGUI playerNameText;
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI woodText;
    public TextMeshProUGUI rocksText;
    //public TextMeshProUGUI foodText;
    //public TextMeshProUGUI techText;

    private Player currentPlayer;

    private void OnEnable()
    {
        if (turnManager == null)
            turnManager = FindAnyObjectByType<TurnManager>();

        if (turnManager != null)
            turnManager.OnTurnStarted += HandleTurnStarted;
    }

    private void OnDisable()
    {
        if (turnManager != null)
            turnManager.OnTurnStarted -= HandleTurnStarted;
    }

    private void HandleTurnStarted(int activePlayerId, int turnNumber)
    {
        SetTargetPlayer(activePlayerId);
    }

    // Call this method to switch which player's stats are showing
    public void SetTargetPlayer(int playerID)
    {
        // 1. Unsubscribe from the old player to prevent memory leaks and ghost updates
        if (currentPlayer != null)
        {
            currentPlayer.OnResourceChanged -= UpdateResourceText;
        }

        // 2. Find the new player
        currentPlayer = PlayerManager.GetPlayerByID(playerID);

        // 3. Subscribe to the new player and force an immediate UI refresh
        if (currentPlayer != null)
        {
            currentPlayer.OnResourceChanged += UpdateResourceText;
            
            if (playerNameText != null)
                playerNameText.text = currentPlayer.getUsername();
            if (rankText != null)
                rankText.text = ""; //currentPlayer.getRank();

            RefreshAllResources();
        }
    }

    // This runs automatically whenever Player.AddResource or Player.TrySpendResource is called
    private void UpdateResourceText(ResourceType type, int newAmount)
    {
        switch (type)
        {
            case ResourceType.Wood: 
                woodText.text = newAmount.ToString(); 
                break;
            case ResourceType.Rocks: 
                rocksText.text = newAmount.ToString(); 
                break;
            case ResourceType.Food: 
                //foodText.text = newAmount.ToString(); 
                break;
            case ResourceType.TechPoints: 
                //techText.text = newAmount.ToString(); 
                break;
        }
    }

    // Forces a full update when first switching to a new player
    private void RefreshAllResources()
    {
        UpdateResourceText(ResourceType.Wood, currentPlayer.GetResource(ResourceType.Wood));
        UpdateResourceText(ResourceType.Rocks, currentPlayer.GetResource(ResourceType.Rocks));
        //UpdateResourceText(ResourceType.Food, currentPlayer.GetResource(ResourceType.Food));
        //UpdateResourceText(ResourceType.TechPoints, currentPlayer.GetResource(ResourceType.TechPoints));
    }

    // Clean up events if the UI panel is destroyed
    private void OnDestroy()
    {
        if (currentPlayer != null)
        {
            currentPlayer.OnResourceChanged -= UpdateResourceText;
        }
    }
}