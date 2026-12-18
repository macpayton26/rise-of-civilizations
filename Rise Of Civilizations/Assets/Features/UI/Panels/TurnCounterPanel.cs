using UnityEngine;
using TMPro;

public class TurnCounterPanel : MonoBehaviour
{
    public TextMeshProUGUI turnNumberText;
    [SerializeField] private TurnManager turnManager;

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
        if (turnNumberText != null)
            turnNumberText.text = $"TURN {turnNumber}";
    }
}