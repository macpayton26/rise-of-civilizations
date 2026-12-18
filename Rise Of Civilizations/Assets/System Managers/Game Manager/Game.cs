// Stephanie Beltran
// This is a game object, it keeps track of individual game data
using UnityEngine;

public class Game
{
    private int gameID; // unique 9-digit identifer per game
    private float gameTime; // time running since game started
    private int gameLevel; // level 1, 2 or 3
    private string gameState; // where the player is located at
    
    // constructor and initialization
    public Game(int id, int level, string state){
        gameID = id; // game identifer for now just sequential
        gameLevel = level; // for now just 1
        gameState = state; // online or offline
        gameTime = 0f; // begin clock, for security logs
    }

    public void UpdateTime(float deltaTime){
        gameTime +=deltaTime;
    }

    public float GetGameTime() => gameTime;
    public int GetGameID() => gameID;
    public int GetGameLevel() => gameLevel;
    public string GetGameState() => gameState;

}