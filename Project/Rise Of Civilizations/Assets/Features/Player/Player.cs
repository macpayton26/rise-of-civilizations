using UnityEngine;

public class Player
{   
    // private data fields
    private int playerID;
    private bool isActive;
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
        this.isActive = false;
        this.totalWood = 0;
        this.totalRocks = 0;
        this.totalUnitsOwned = 0;
    }
    // getters and setters
    // should the getters be public ?? im having issues with the test file with internal and private
    internal void setplayerID(int id){ this.playerID = id;}
    public int getplayerID() {return this.playerID;}

    internal void setisActive(bool active){ this.isActive = active;}
    public bool getisActive(){ return this.isActive;}

    internal void setTotalWood(int total){ this.totalWood = total;}
    public int getTotalWood(){ return this.totalWood;}

    internal void setTotalRocks(int total){ this.totalRocks = total;}
    public int getTotalRocks(){ return this.totalRocks;}

    internal void setTotalUnits(int total){ this.totalUnitsOwned = total;}
    public int getTotalUnits(){ return this.totalUnitsOwned;}

    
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
    public bool buyUnit(string unit_type){
        switch(unit_type)
        {
            case "Swordsman":
                // check if player has enough resources to build a unit
                if ((this.add_or_sub_resources('-', 'r', S_Rocks_Requirement) == true) && 
                    (this.add_or_sub_resources('-', 'w', S_Wood_Requirement) == true))
                {
                    return true;
                } 
                else 
                {
                    Debug.Log("Invalid Operation: Not enough resources to build a Swordsman Unit");
                    return false;
                }

            case "Archer":
                if ((this.add_or_sub_resources('-', 'r', A_Rocks_Requirement) == true) && 
                    (this.add_or_sub_resources('-', 'w', A_Wood_Requirement) == true))
                {
                    return true;
                } 
                else 
                {
                    Debug.Log("Invalid Operation: Not enough resources to build an Archer Unit");
                    return false;
                }

            case "Calvary":
                if ((this.add_or_sub_resources('-', 'r', C_Rocks_Requirement) == true) && 
                    (this.add_or_sub_resources('-', 'w', C_Wood_Requirement) == true))
                {
                    return true;
                } 
                else 
                {
                    Debug.Log("Invalid Operation: Not enough resources to build a Calvary Unit");
                    return false;
                }

            default:
                Debug.Log("Unknown Unit Type");
                return false; 
        }
    }

    // function for adding new units to individual unit array
    public bool create_and_add_Unit(string unit_type, GridNode currentNode){
        // check if player has enough resources to buy the unit
        if (this.buyUnit(unit_type) == true)
        {
            // map string to UnitTypeEnum
            Unit.UnitTypeEnum unitEnum;
            switch (unit_type)
            {
                case "Swordsman":
                    unitEnum = Unit.UnitTypeEnum.Swordsman;
                    break;
                case "Archer":
                    unitEnum = Unit.UnitTypeEnum.Archer;
                    break;
                case "Calvary": 
                    unitEnum = Unit.UnitTypeEnum.Cavalry;
                    break;
                default:
                    Debug.Log("Unknown Unit Type");
                    return false;
            }

            // create a new unit 
            Unit newUnit = new Unit(unitEnum, currentNode);

            // link the new unit to current player
            newUnit.setOwnerId(this.playerID);

            // initialize units array if it is null
            if (this.units == null)
            {
                this.units = new Unit[0];
            }

            // resize the units array to accommodate the new unit
            System.Array.Resize(ref this.units, this.totalUnitsOwned + 1);

            // Add unit to the array
            this.units[this.totalUnitsOwned] = newUnit;

            // increment total units owned
            this.setTotalUnits(this.getTotalUnits() + 1);

            return true;
        }

        Debug.Log("Unable to build and add Unit");
        return false;
    }


}