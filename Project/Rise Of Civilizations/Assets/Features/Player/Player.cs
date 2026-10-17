using UnityEngine;

public class Player
{   
    public int playerID;
    private bool playerStatus;
    private int totalWood;
    private int totalRocks;
    private int totalUnitsOwned;
    private Unit[] units;

    //empty constructor
    public Player() : this(0){}

    //constructor with parameters
    public Player(int id){
        this.playerID = id; 
        this.playerStatus = false;
        this.totalWood = 0;
        this.totalRocks = 0;
        this.totalUnitsOwned = 0;
    }
    // getters and setters
    internal void setPlayerStatus(bool status){ this.playerStatus = status;}
    internal bool getPlayerStatus(){ return this.playerStatus;}

    internal void setTotalWood(int total){ this.totalWood = total;}
    internal int getTotalWood(){ return this.totalWood;}

    internal void setTotalRocks(int total){ this.totalRocks = total;}
    internal int getTotalRocks(){ return this.totalRocks;}

    internal void setTotalUnits(int total){ this.totalUnitsOwned = total;}
    internal int getTotalUnits(){ return this.totalUnitsOwned;}

    // adding resources to player data field based on string parameter
    public bool addResource(string resource, int amount){
        switch (resource){
            case "r": 
                totalRocks = this.getTotalRocks() + amount;
                this.setTotalRocks(totalRocks);
                return true;
            case "w":
                totalWood = this.getTotalWood() + amount;
                this.setTotalWood(totalWood);
                return true;
            default:
                Debug.Log("Unknown Resource Label");
                return false;
        }
    }

    
    // removing resources from players data field using string parameter and validating amount being withdrawn
    public bool removeResource(string resource, int amount){
        switch (resource){
            case "r":
                if(this.getTotalRocks() < amount){
                    break;
                } else {
                    totalRocks = this.getTotalRocks() - amount;
                    this.setTotalRocks(totalRocks);
                    return true;
                }
            case "w":
                if(this.getTotalWood() < amount){
                    break;
                } else {
                    totalWood = this.getTotalWood() - amount;
                    this.setTotalWood(totalWood);
                    return true;
                }
            default:
                Debug.Log("Unknown Resource Label");
                return false;
        }
        Debug.Log("Invalid Operation: Negative Balance");
        return false;
    }


}
