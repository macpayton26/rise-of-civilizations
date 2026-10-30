using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    // A global look-up dictionary mapping Player ID to their GameObject
    public static Dictionary<int, Player> Players = new Dictionary<int, Player>();

    // Call this method from your Player script's Awake() or Start()
    public static void RegisterPlayer(int id, Player playerObj)
    {
        if (!Players.ContainsKey(id))
        {
            Players.Add(id, playerObj);
        }
    }

    public static void UnregisterPlayer(int id)
    {
        if (Players.ContainsKey(id))
        {
            Players.Remove(id);
        }
    }

    // Call this from any script to find your player instantly!
    public static Player GetPlayerByID(int id)
    {
        if (Players.TryGetValue(id, out Player player))
        {
            return player;
        }
        Debug.LogWarning($"Player with ID {id} not found.");
        return null;
    }
}
