using UnityEngine;

public class ChangePlayer : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private TurnManager turnManager;

    private void Awake()
    {
        if (turnManager == null)
            turnManager = FindAnyObjectByType<TurnManager>();
    }

    public void CycleToNextPlayer()
    {
        TurnManager manager = turnManager != null ? turnManager : TurnManager.Instance;
        if (manager == null)
        {
            Debug.LogError("ChangePlayer: No TurnManager found in scene.");
            return;
        }

        manager.EndCurrentTurn();
    }

    public void SwitchToPlayer(int newPlayerId)
    {
        TurnManager manager = turnManager != null ? turnManager : TurnManager.Instance;
        if (manager == null)
        {
            Debug.LogError("ChangePlayer: No TurnManager found in scene.");
            return;
        }

        manager.ForceSwitchToPlayer(newPlayerId);
    }
}