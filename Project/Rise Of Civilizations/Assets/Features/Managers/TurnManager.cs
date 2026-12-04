using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum TurnPhase
{
    NotStarted,
    TurnStart,
    PlayerInput,
    TurnEnd,
    GameOver
}

public class TurnManager : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference endTurnActionReference;
    private InputAction endTurnAction;
    public static TurnManager Instance { get; private set; }

    [Header("Scene References")]
    [SerializeField] private TileSelectionManager tileSelectionManager;
    [SerializeField] private PlayerPanel playerPanel;

    [Header("Turn Rules")]
    [Tooltip("If false, players do not receive passive turn income on Turn 1.")]
    [SerializeField] private bool grantIncomeOnFirstTurn = false;

    public int CurrentTurnNumber { get; private set; } = 0;
    public int ActivePlayerId { get; private set; } = -1;
    public TurnPhase CurrentPhase { get; private set; } = TurnPhase.NotStarted;
    public bool CanAcceptPlayerInput => CurrentPhase == TurnPhase.PlayerInput;

    // Subscribers: (activePlayerId, turnNumber)
    public event Action<int, int> OnTurnStarted;
    public event Action<int, int> OnTurnEnded;
    public event Action<int> OnMatchEnded;

    private readonly List<int> turnOrder = new List<int>();
    private int currentTurnIndex = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (tileSelectionManager == null)
            tileSelectionManager = FindAnyObjectByType<TileSelectionManager>();

        if (playerPanel == null)
            playerPanel = FindAnyObjectByType<PlayerPanel>();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnEnable()
    {
        if (endTurnActionReference != null)
        {
            endTurnAction = endTurnActionReference.action;
            endTurnAction.performed += OnEndTurnPerformed;
            endTurnAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (endTurnAction != null)
        {
            endTurnAction.performed -= OnEndTurnPerformed;
            endTurnAction.Disable();
        }
    }

    private void OnEndTurnPerformed(InputAction.CallbackContext context)
    {
        EndCurrentTurn();
    }

    /// <summary>
    /// Initializes turn order from PlayerManager and begins Turn 1.
    /// Call this once at the end of StartupManager.Start().
    /// </summary>
    public void StartMatch(int startingPlayerId = -1)
    {
        turnOrder.Clear();
        turnOrder.AddRange(PlayerManager.Players.Keys);
        turnOrder.Sort();

        if (turnOrder.Count == 0)
        {
            Debug.LogError("TurnManager: Cannot start match — no players registered in PlayerManager.");
            return;
        }

        currentTurnIndex = startingPlayerId != -1
            ? Mathf.Max(0, turnOrder.IndexOf(startingPlayerId))
            : 0;

        CurrentTurnNumber = 1;
        BeginTurn(turnOrder[currentTurnIndex]);
    }

    /// <summary>
    /// Ends the active player's turn and advances to the next player in turnOrder.
    /// Hook your "End Turn" UI button or InputAction to this method.
    /// </summary>
    public void EndCurrentTurn()
    {
        if (CurrentPhase != TurnPhase.PlayerInput || turnOrder.Count == 0)
            return;

        FinishCurrentTurn();

        currentTurnIndex = (currentTurnIndex + 1) % turnOrder.Count;
        if (currentTurnIndex == 0)
        {
            CurrentTurnNumber++;
        }

        BeginTurn(turnOrder[currentTurnIndex]);
    }

    /// <summary>
    /// Debug/UI helper to jump directly to a specific player ID (used by ChangePlayer).
    /// </summary>
    public void ForceSwitchToPlayer(int targetPlayerId)
    {
        if (CurrentPhase == TurnPhase.GameOver)
            return;

        int targetIndex = turnOrder.IndexOf(targetPlayerId);
        if (targetIndex == -1)
        {
            Debug.LogWarning($"TurnManager: Player ID {targetPlayerId} is not in the active turn order.");
            return;
        }

        if (CurrentPhase == TurnPhase.PlayerInput)
        {
            FinishCurrentTurn();
        }

        currentTurnIndex = targetIndex;
        BeginTurn(turnOrder[currentTurnIndex]);
    }

    /// <summary>
    /// Removes a defeated player from the turn order and ends the match if one remains.
    /// </summary>
    public void EliminatePlayer(int playerId)
    {
        int removedIndex = turnOrder.IndexOf(playerId);
        if (removedIndex == -1)
            return;

        bool wasActivePlayer = (playerId == ActivePlayerId);
        turnOrder.RemoveAt(removedIndex);

        if (turnOrder.Count <= 1)
        {
            CurrentPhase = TurnPhase.GameOver;

            if (UnitCatalogUI.Instance != null)
                UnitCatalogUI.Instance.ClosePanel();

            if (tileSelectionManager != null)
                tileSelectionManager.SetCurrentPlayerId(-1);

            int winnerId = turnOrder.Count == 1 ? turnOrder[0] : -1;
            Debug.Log($"TurnManager: Match Over! Winner Player ID: {winnerId}");
            OnMatchEnded?.Invoke(winnerId);
            return;
        }

        if (wasActivePlayer)
        {
            currentTurnIndex = removedIndex % turnOrder.Count;
            BeginTurn(turnOrder[currentTurnIndex]);
        }
        else if (removedIndex < currentTurnIndex)
        {
            currentTurnIndex--;
        }
    }

    private void FinishCurrentTurn()
    {
        CurrentPhase = TurnPhase.TurnEnd;

        // Close open modals so the next player never inherits the previous player's UI
        if (UnitCatalogUI.Instance != null)
        {
            UnitCatalogUI.Instance.ClosePanel();
        }

        // Reset the ending player's units right away so indicator/sprite visuals clear immediately
        Player endingPlayer = PlayerManager.GetPlayerByID(ActivePlayerId);
        if (endingPlayer != null)
        {
            foreach (Unit unit in endingPlayer.GetUnits())
            {
                unit?.ResetTurnState();
            }
        }

        OnTurnEnded?.Invoke(ActivePlayerId, CurrentTurnNumber);
    }

    private void BeginTurn(int playerId)
    {
        CurrentPhase = TurnPhase.TurnStart;
        ActivePlayerId = playerId;

        // 1. Update Player.isActive flags
        foreach (var kvp in PlayerManager.Players)
        {
            kvp.Value.setisActive(kvp.Key == ActivePlayerId);
        }

        Player activePlayer = PlayerManager.GetPlayerByID(ActivePlayerId);
        if (activePlayer != null)
        {
            // 2. Apply passive income (Phase 3 TB-07/TB-08 will also hook buildings & resource nodes to OnTurnStarted)
            if (CurrentTurnNumber > 1 || grantIncomeOnFirstTurn)
            {
                activePlayer.ApplyTurnIncome();
            }

            // 3. Refresh movement points for the active player's units
            // (Phase 2 TB-04 will replace this with unit.ResetTurnState())
            foreach (Unit unit in activePlayer.GetUnits())
            {
                if (unit != null)
                {
                    unit.ResetTurnState();
                }
            }

            Debug.Log($"[Turn {CurrentTurnNumber}] Active Player: {activePlayer.getUsername()} (ID: {ActivePlayerId})");
        }

        // 4. Sync selection and HUD
        if (tileSelectionManager != null)
        {
            tileSelectionManager.SetCurrentPlayerId(ActivePlayerId);
        }

        if (playerPanel != null)
        {
            playerPanel.SetTargetPlayer(ActivePlayerId);
        }

        // 5. Notify listeners and unlock player input
        OnTurnStarted?.Invoke(ActivePlayerId, CurrentTurnNumber);
        CurrentPhase = TurnPhase.PlayerInput;
    }
}