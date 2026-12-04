using UnityEngine;
using System.Collections.Generic;
using System;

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
    private Color playerColor;
    private bool isActive;
    private string rank;
    private int civilizationSize;
    private int totalWood;
    private int totalRocks;
    private int totalUnitsOwned;
    private readonly List<Unit> units = new List<Unit>();
    private Fence[] fences; // new
    public event Action<ResourceType, int> OnResourceChanged;

    // The unified resource tracker
    private Dictionary<ResourceType, int> resources;
    // Projected income per turn
    private Dictionary<ResourceType, int> income;

    // Constants for unit costs 
    public static readonly Dictionary<ResourceType, int> ArcherCost = new Dictionary<ResourceType, int> {
        { ResourceType.Rocks, 3 }, { ResourceType.Wood, 3 }
    };

    public static readonly Dictionary<ResourceType, int> SwordsmanCost = new Dictionary<ResourceType, int> {
        { ResourceType.Rocks, 6 }, { ResourceType.Wood, 5 }
    };

    public static readonly Dictionary<ResourceType, int> CavalryCost = new Dictionary<ResourceType, int> {
        { ResourceType.Rocks, 9 }, { ResourceType.Wood, 5 }
    };
    
    // Constants for fence building 
    // 10 rock and 10 wood

    public static readonly Dictionary<ResourceType, int> WoodFence = new Dictionary<ResourceType, int> {
        { ResourceType.Wood, 10 }};

    public static readonly Dictionary<ResourceType, int> StoneFence = new Dictionary<ResourceType, int> {
        { ResourceType.Rocks, 10 }};


    //empty constructor
    public Player() : this(0, "Player", Color.white){}

    //constructor with parameters
    public Player(int id, string username, Color color){
        this.playerID = id; 
        this.username = username;
        this.playerColor = color;
        this.rank = "Noob";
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

        PlayerManager.RegisterPlayer(id, this);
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
        OnResourceChanged?.Invoke(type, resources[type]);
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

                // Communicate directly with the MessagePanel UI singleton
                if (MessagePanel.Instance != null)
                {
                    if (cost.Key == ResourceType.Wood || cost.Key == ResourceType.Rocks)
                    {
                        MessagePanel.Instance.Missing_Resources_Error(cost.Key);
                    }
                }

                return false;
            }
        }

        // 2. Perform the deduction only after verification passes
        foreach (var cost in costs)
        {
            resources[cost.Key] -= cost.Value;
            OnResourceChanged?.Invoke(cost.Key, resources[cost.Key]);
        }
        return true;
    }

    // --- Turn Yield Processing ---

    // Call this when the turn ends to apply income
    public void ApplyTurnIncome()
    {
        foreach (KeyValuePair<ResourceType, int> kvp in income)
        {
            if (kvp.Value == 0) continue;

            resources[kvp.Key] = Math.Max(0, resources[kvp.Key] + kvp.Value);
            OnResourceChanged?.Invoke(kvp.Key, resources[kvp.Key]);
        }
    }

    // --- Unit Building ---

    internal void RegisterUnit(Unit unit)
    {
        if (unit == null || units.Contains(unit)) return;
        units.Add(unit);
        totalUnitsOwned = units.Count;
    }

    internal void UnregisterUnit(Unit unit)
    {
        if (unit == null) return;
        if (units.Remove(unit))
        {
            totalUnitsOwned = units.Count;
        }
    }

    internal int getTotalUnits() => units.Count;
    public Unit[] GetUnits() => units.ToArray();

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
        UnitPlacement unitPlacement = UnityEngine.Object.FindAnyObjectByType<UnitPlacement>();
        if (unitPlacement == null || currentNode == null || !currentNode.isWalkable || currentNode.isUnitPresent)
        {
            Debug.Log("Unable to build and add Unit: invalid placement node.");
            return false;
        }

        if (this.buyUnit(unitEnum) && unitPlacement.PlaceUnit(unitEnum, currentNode, this.playerID))
        {
            return true;
        }

        Debug.Log("Unable to build and add Unit");
        return false;
    }
  
    public bool remove_and_delete_Unit(Unit.UnitTypeEnum unitEnum)
    {
        if (units.Count == 0)
        {
            MessagePanel.Instance?.Missing_Unit_Error();
            return false;
        }

        Unit targetUnit = null;
        int lowestHealth = int.MaxValue;

        foreach (Unit unit in units)
        {
            if (unit != null && unit.getUnitType() == unitEnum && unit.getCurrentHealth() < lowestHealth)
            {
                lowestHealth = unit.getCurrentHealth();
                targetUnit = unit;
            }
        }

        if (targetUnit == null)
        {
            MessagePanel.Instance?.Missing_Unit_Error();
            return false;
        }

        Dictionary<ResourceType, int> costToRefund = unitEnum switch
        {
            Unit.UnitTypeEnum.Swordsman => SwordsmanCost,
            Unit.UnitTypeEnum.Archer => ArcherCost,
            Unit.UnitTypeEnum.Cavalry => CavalryCost,
            _ => null
        };

        if (costToRefund != null)
        {
            foreach (var resource in costToRefund)
            {
                AddResource(resource.Key, resource.Value);
            }
        }

        // Automatically unregisters the unit from this Player's list
        UnitPlacement.RemoveUnit(targetUnit);
        return true;
    }

    // FENCE BUILDING

   /*
     public bool buyFence(int type){
        if(type == 1){
            if(TrySpendResources(WoodFence) == 1){
                // create a fence object
                // type wood
                // link it to the player, add to fence list
                Fence newFence = Fence(this.playerID, type);
                this.fences+= newFence;
                // spawn in map 
                if (newFence.spawnfence() == 1){
                    return true;
                }
            }
        } else if(type == 2){
            if(TrySpendResources(StoneFence) == 1){
                // create a fence object
                // type stone
                // link it to the player, add to fence list
                Fence newFence = Fence(this.playerID, type);
                this.fences+= newFence;
                // spawn in map 
                if (newFence.spawnfence() == 1){
                    return true;
                }
            }
        } else {
            // debug error : resource type unknown 
            return false;
        }
        // if type = 1 - wood   
        // if type = 2 - rock
        // call in spending resources with the price of 10
        // if you can spend it then, using type , remove 10 of the according resources
        // create a fence object
            // send in the player ID and type
        // add it to the fence list
    
        return;
    }


     /*

    public void removeFence(FenceType type){
        // check if list is empty
        // if not then remove one fence object, stack based, so the last on the list
        // add 5 units of the right resource according to type
        return;
    }

    */

    

    // getters and setters
    internal void setplayerID(int id){ this.playerID = id;}
    internal int getplayerID() {return this.playerID;}

    internal void setUsername(string username){this.username = username;}
    public string getUsername(){return this.username;}

    internal void setPlayerColor(Color color){this.playerColor = color;}
    public Color GetPlayerColor(){return this.playerColor;}

    internal void setRank(string rank){ this.rank = rank;}
    public string getRank(){return this.rank;}

    internal void setCivilizationSize(int size){this.civilizationSize = size;}
    internal int getCivilizationSize(){return this.civilizationSize;}

    internal void setisActive(bool active){ this.isActive = active;}
    internal bool getisActive(){ return this.isActive;}

    internal void setTotalUnits(int total){ this.totalUnitsOwned = total;}
    // internal int getTotalUnits(){ return this.totalUnitsOwned;}

    // public Unit[] GetUnits(){ return this.units ?? new Unit[0];}
    public Fence[] GetFences(){ return this.fences ?? new Fence[0];}
}

    