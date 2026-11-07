using System.Collections.Generic;
using UnityEngine;

public class ChangePlayer : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private TileSelectionManager tileSelectionManager;
    [SerializeField] private PlayerPanel playerPanel;

    [Header("Current Turn State")]
    [SerializeField] private int currentPlayerId = 1;

    void Awake()
    {
        if (tileSelectionManager == null)
            tileSelectionManager = Object.FindAnyObjectByType<TileSelectionManager>();

        if (playerPanel == null)
            playerPanel = Object.FindAnyObjectByType<PlayerPanel>();
    }

    // Hook this up to a "Next Turn / Cycle Player" UI Button's OnClick() event
    public void CycleToNextPlayer()
    {
        if (PlayerManager.Players.Count == 0)
        {
            Debug.LogWarning("No players registered in PlayerManager.");
            return;
        }

        // Gather and sort all registered Player IDs so cycling order is consistent
        List<int> playerIds = new List<int>(PlayerManager.Players.Keys);
        playerIds.Sort();

        int currentIndex = playerIds.IndexOf(currentPlayerId);
        if (currentIndex == -1) {currentIndex = 0;}
        int nextIndex = (currentIndex + 1) % playerIds.Count;

        SwitchToPlayer(playerIds[nextIndex]);
    }

    // Or hook this up to specific "Player 1", "Player 2" buttons in the Inspector
    public void SwitchToPlayer(int newPlayerId)
    {
        // 1. Update isActive flags on Player instances
        foreach (var kvp in PlayerManager.Players)
        {
            kvp.Value.setisActive(kvp.Key == newPlayerId);
        }

        currentPlayerId = newPlayerId;

        // 2. Update TileSelectionManager
        if (tileSelectionManager != null)
        {
            tileSelectionManager.SetCurrentPlayerId(currentPlayerId);
        }

        // 3. Update PlayerPanel UI
        if (playerPanel != null)
        {
            playerPanel.SetTargetPlayer(currentPlayerId);
        }

        // 4. Optional: Reset movement points for the newly active player's units at turn start
        Player activePlayer = PlayerManager.GetPlayerByID(currentPlayerId);
        if (activePlayer != null)
        {
            foreach (Unit unit in activePlayer.GetUnits())
            {
                if (unit != null)
                {
                    unit.resetActiveMovementPoints();
                }
            }
            Debug.Log($"Switched active player to: {activePlayer.getUsername()} (ID: {currentPlayerId})");
        }
    }
}
