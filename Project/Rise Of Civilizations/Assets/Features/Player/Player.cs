using UnityEngine;

public class Player
{   
    // private data fields
    private int playerID;
    private string username;
    private bool isActive;
    private string rank;
    private int civilizationSize;
    private int totalWood;
    private int totalRocks;
    private int totalUnitsOwned;
    private Unit[] units;

    // constants 
    public const int S_Rocks_Requirement = 3;
    public const int S_Wood_Requirement = 3;
    public const int A_Rocks_Requirement = 5;
    public const int A_Wood_Requirement = 6;
    public const int C_Rocks_Requirement = 7;
    public const int C_Wood_Requirement = 9;
    

    //empty constructor
    public Player() : this(0){}

    //constructor with parameters
    public Player(int id){
        this.playerID = id; 
        this.username = "Daniel_The_Xavier_The_Third";
        this.rank = "noob";
        this.civilizationSize = 1;
        this.isActive = false;
        this.totalWood = 0;
        this.totalRocks = 0;
        this.totalUnitsOwned = 0;
    }
    // getters and setters
    internal void setplayerID(int id){ this.playerID = id;}
    internal int getplayerID() {return this.playerID;}

    internal void setUsername(string username){this.username = username;}
    internal string getUsername(){return this.username;}

    internal void setRank(string rank){ this.rank = rank;}
    internal string getRank(){return this.rank;}

    internal void setCivilizationSize(int size){this.civilizationSize = size;}
    internal int getCivilizationSize(){return this.civilizationSize;}

    // Dictionary<Resources.TypeEnum, int> resourceCount resourceCount["Wood"]

    internal void setisActive(bool active){ this.isActive = active;}
    internal bool getisActive(){ return this.isActive;}

    internal void setTotalWood(int total){ this.totalWood = total;}
    internal int getTotalWood(){ return this.totalWood;}

    internal void setTotalRocks(int total){ this.totalRocks = total;}
    internal int getTotalRocks(){ return this.totalRocks;}

    internal void setTotalUnits(int total){ this.totalUnitsOwned = total;}
    internal int getTotalUnits(){ return this.totalUnitsOwned;}

    
    // removing or adding resources from player object using string parameter and validating amount being withdrawn
    public bool add_or_sub_resources(char sign, char resource, int amount) {
        if (amount < 0) {
            Debug.Log("Invalid Amount: Cannot be negative");
            return false;
        }
        switch (sign) {
            case '+':
                switch (resource) {
                    case 'r':
                        totalRocks += amount;
                        return true;
                    case 'w':
                        totalWood += amount;
                        return true;
                    default:
                        Debug.Log("Unknown Resource Key");
                        return false;
                }

            case '-': 
                switch (resource) {
                    case 'r':
                        if (totalRocks < amount) {
                            Debug.Log("Invalid Operation: Not enough rocks");
                            return false;
                        }
                        totalRocks -= amount;
                        return true;
                    case 'w':
                        if (totalWood < amount) {
                            Debug.Log("Invalid Operation: Not enough wood");
                            return false;
                        }
                        totalWood -= amount;
                        return true;
                    default:
                        Debug.Log("Unknown Resource Key");
                        return false;
                }

            default:
                Debug.Log("Unknown Operation Symbol");
                return false;
        }
    }

    // building units by spending resources based on a char literal representing the type of unit to build
    public bool buyUnit(Unit.UnitTypeEnum unitEnum){
        switch(unitEnum)
        {
            case Unit.UnitTypeEnum.Swordsman:
                // check if player has enough resources to build a unit
                if ((this.add_or_sub_resources('-', 'r', S_Rocks_Requirement) == true) && 
                    (this.add_or_sub_resources('-', 'w', S_Wood_Requirement) == true)){
                    return true;
                } 
                else {
                    Debug.Log("Invalid Operation: Not enough resources to build a Swordsman Unit");
                    return false;
                }

            case Unit.UnitTypeEnum.Archer:
                if ((this.add_or_sub_resources('-', 'r', A_Rocks_Requirement) == true) && 
                    (this.add_or_sub_resources('-', 'w', A_Wood_Requirement) == true)){
                    return true;
                } 
                else {
                    Debug.Log("Invalid Operation: Not enough resources to build an Archer Unit");
                    return false;
                }

            case Unit.UnitTypeEnum.Cavalry:
                if ((this.add_or_sub_resources('-', 'r', C_Rocks_Requirement) == true) && 
                    (this.add_or_sub_resources('-', 'w', C_Wood_Requirement) == true)){
                    return true;
                } 
                else {
                    Debug.Log("Invalid Operation: Not enough resources to build a Calvary Unit");
                    return false;
                }

            default:
                Debug.Log("Unknown Unit Type");
                return false; 
        }
    }

    // function for adding new units to individual unit array
    public bool create_and_add_Unit(Unit.UnitTypeEnum unitEnum, GridNode currentNode){
        // check if player has enough resources to buy the unit
        if (this.buyUnit(unitEnum) == true){
            // create a new unit 
            Unit newUnit = new Unit(unitEnum, currentNode);
            // link the new unit to current player
            newUnit.setOwnerId(this.playerID);
            // initialize units array if it is null
            if (this.units == null){
                this.units = new Unit[0];
            }
            // resize the units array to accommodate the new unit
            System.Array.Resize(ref this.units, this.totalUnitsOwned + 1);

            this.units[this.totalUnitsOwned] = newUnit;
            this.setTotalUnits(this.getTotalUnits() + 1);
            return true;
        }
        Debug.Log("Unable to build and add Unit");
        return false;
    }



}