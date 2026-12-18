using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    //public static PlayerManager Instance { get; private set; }
    // A global look-up dictionary mapping Player ID to their Player object
    public static Dictionary<int, Player> Players = new Dictionary<int, Player>();


    public static void RegisterPlayer(int id, Player playerObj)
    {
        if (!Players.ContainsKey(id))
        {
            Players.Add(id, playerObj);
        }
        else
        {
            Players[id] = playerObj;
        }
    }

    public static void UnregisterPlayer(int id)
    {
        if (Players.ContainsKey(id))
        {
            Players.Remove(id);
        }
    }

    public static void ClearAllPlayers()
    {
        Players.Clear();
    }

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