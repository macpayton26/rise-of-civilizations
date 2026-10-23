using UnityEngine;
using System.Collections.Generic;

public enum ResourceType
{
    Wood,
    Rocks,
    Food,
    TechPoints
}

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

    // The unified resource tracker
    private Dictionary<ResourceType, int> resources;
    // Projected income per turn
    private Dictionary<ResourceType, int> income;

    // constants 
    // public const int S_Rocks_Requirement = 3;
    // public const int S_Wood_Requirement = 3;
    // public const int A_Rocks_Requirement = 5;
    // public const int A_Wood_Requirement = 6;
    // public const int C_Rocks_Requirement = 7;
    // public const int C_Wood_Requirement = 9;

    // Constants for unit costs 
    public static readonly Dictionary<ResourceType, int> SwordsmanCost = new Dictionary<ResourceType, int> {
        { ResourceType.Rocks, 3 }, { ResourceType.Wood, 3 }
    };
    public static readonly Dictionary<ResourceType, int> ArcherCost = new Dictionary<ResourceType, int> {
        { ResourceType.Rocks, 5 }, { ResourceType.Wood, 6 }
    };
    public static readonly Dictionary<ResourceType, int> CavalryCost = new Dictionary<ResourceType, int> {
        { ResourceType.Rocks, 7 }, { ResourceType.Wood, 9 }
    };
    

    //empty constructor
    public Player() : this(0){}

    //constructor with parameters
    public Player(int id){
        this.playerID = id; 
        this.username = "Daniel_The_Xavier_The_Third";
        this.rank = "noob";
        this.civilizationSize = 1;
        this.isActive = false;
        this.totalUnitsOwned = 0;

        resources = new Dictionary<ResourceType, int>
        {
            { ResourceType.Wood, 0 },
            { ResourceType.Rocks, 0 },
            { ResourceType.Food, 0 },
            { ResourceType.TechPoints, 0 }
        };

        income = new Dictionary<ResourceType, int>
        {
            { ResourceType.Wood, 0 },
            { ResourceType.Rocks, 0 },
            { ResourceType.Food, 0 },
            { ResourceType.TechPoints, 0 }
        };
    }

    // --- Resource Management ---

    public int GetResource(ResourceType type)
    {
        return resources.ContainsKey(type) ? resources[type] : 0;
    }

    public void AddResource(ResourceType type, int amount)
    {
        if (amount < 0) return;
        resources[type] += amount;
    }

    // Safely checks if ALL resources are available before spending ANY
    public bool TrySpendResources(Dictionary<ResourceType, int> costs)
    {
        // 1. Verify we have enough of everything
        foreach (var cost in costs)
        {
            if (GetResource(cost.Key) < cost.Value)
            {
                Debug.Log($"Invalid Operation: Not enough {cost.Key}");
                return false;
            }
        }

        // 2. Perform the deduction only after verification passes
        foreach (var cost in costs)
        {
            resources[cost.Key] -= cost.Value;
        }
        return true;
    }

    // --- Turn Yield Processing ---

    // Call this when the turn ends to apply income
    public void ApplyTurnIncome()
    {
        foreach (var key in income.Keys)
        {
            resources[key] += income[key];
        }
    }

    // --- Unit Building ---

    public bool buyUnit(Unit.UnitTypeEnum unitEnum)
    {
        switch(unitEnum)
        {
            case Unit.UnitTypeEnum.Swordsman:
                return TrySpendResources(SwordsmanCost);
            case Unit.UnitTypeEnum.Archer:
                return TrySpendResources(ArcherCost);
            case Unit.UnitTypeEnum.Cavalry:
                return TrySpendResources(CavalryCost);
            default:
                Debug.Log("Unknown Unit Type");
                return false; 
        }
    }

    public bool create_and_add_Unit(Unit.UnitTypeEnum unitEnum, GridNode currentNode)
    {
        if (this.buyUnit(unitEnum))
        {
            //need to call PlaceUnit to place on grid
            Unit newUnit = new Unit(unitEnum, currentNode);
            newUnit.setOwnerId(this.playerID);
            
            if (this.units == null){
                this.units = new Unit[0];
            }
            
            System.Array.Resize(ref this.units, this.totalUnitsOwned + 1);
            this.units[this.totalUnitsOwned] = newUnit;
            this.totalUnitsOwned++;
            return true;
        }
        Debug.Log("Unable to build and add Unit");
        return false;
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

    // internal void setTotalWood(int total){ this.totalWood = total;}
    // internal int getTotalWood(){ return this.totalWood;}

    // internal void setTotalRocks(int total){ this.totalRocks = total;}
    // internal int getTotalRocks(){ return this.totalRocks;}

    internal void setTotalUnits(int total){ this.totalUnitsOwned = total;}
    internal int getTotalUnits(){ return this.totalUnitsOwned;}

    
    // removing or adding resources from player object using string parameter and validating amount being withdrawn
    // public bool add_or_sub_resources(char sign, char resource, int amount) {
    //     if (amount < 0) {
    //         Debug.Log("Invalid Amount: Cannot be negative");
    //         return false;
    //     }
    //     switch (sign) {
    //         case '+':
    //             switch (resource) {
    //                 case 'r':
    //                     totalRocks += amount;
    //                     return true;
    //                 case 'w':
    //                     totalWood += amount;
    //                     return true;
    //                 default:
    //                     Debug.Log("Unknown Resource Key");
    //                     return false;
    //             }

    //         case '-': 
    //             switch (resource) {
    //                 case 'r':
    //                     if (totalRocks < amount) {
    //                         Debug.Log("Invalid Operation: Not enough rocks");
    //                         return false;
    //                     }
    //                     totalRocks -= amount;
    //                     return true;
    //                 case 'w':
    //                     if (totalWood < amount) {
    //                         Debug.Log("Invalid Operation: Not enough wood");
    //                         return false;
    //                     }
    //                     totalWood -= amount;
    //                     return true;
    //                 default:
    //                     Debug.Log("Unknown Resource Key");
    //                     return false;
    //             }

    //         default:
    //             Debug.Log("Unknown Operation Symbol");
    //             return false;
    //     }
    // }

    // building units by spending resources based on a char literal representing the type of unit to build
    // public bool buyUnit(Unit.UnitTypeEnum unitEnum){
    //     switch(unitEnum)
    //     {
    //         case Unit.UnitTypeEnum.Swordsman:
    //             // check if player has enough resources to build a unit
    //             if ((this.add_or_sub_resources('-', 'r', S_Rocks_Requirement) == true) && 
    //                 (this.add_or_sub_resources('-', 'w', S_Wood_Requirement) == true)){
    //                 return true;
    //             } 
    //             else {
    //                 Debug.Log("Invalid Operation: Not enough resources to build a Swordsman Unit");
    //                 return false;
    //             }

    //         case Unit.UnitTypeEnum.Archer:
    //             if ((this.add_or_sub_resources('-', 'r', A_Rocks_Requirement) == true) && 
    //                 (this.add_or_sub_resources('-', 'w', A_Wood_Requirement) == true)){
    //                 return true;
    //             } 
    //             else {
    //                 Debug.Log("Invalid Operation: Not enough resources to build an Archer Unit");
    //                 return false;
    //             }

    //         case Unit.UnitTypeEnum.Cavalry:
    //             if ((this.add_or_sub_resources('-', 'r', C_Rocks_Requirement) == true) && 
    //                 (this.add_or_sub_resources('-', 'w', C_Wood_Requirement) == true)){
    //                 return true;
    //             } 
    //             else {
    //                 Debug.Log("Invalid Operation: Not enough resources to build a Calvary Unit");
    //                 return false;
    //             }

    //         default:
    //             Debug.Log("Unknown Unit Type");
    //             return false; 
    //     }
    // }

    // // function for adding new units to individual unit array
    // public bool create_and_add_Unit(Unit.UnitTypeEnum unitEnum, GridNode currentNode){
    //     // check if player has enough resources to buy the unit
    //     if (this.buyUnit(unitEnum) == true){
    //         // create a new unit 
    //         Unit newUnit = new Unit(unitEnum, currentNode);
    //         // link the new unit to current player
    //         newUnit.setOwnerId(this.playerID);
    //         // initialize units array if it is null
    //         if (this.units == null){
    //             this.units = new Unit[0];
    //         }
    //         // resize the units array to accommodate the new unit
    //         System.Array.Resize(ref this.units, this.totalUnitsOwned + 1);

    //         this.units[this.totalUnitsOwned] = newUnit;
    //         this.setTotalUnits(this.getTotalUnits() + 1);
    //         return true;
    //     }
    //     Debug.Log("Unable to build and add Unit");
    //     return false;
    // }



}