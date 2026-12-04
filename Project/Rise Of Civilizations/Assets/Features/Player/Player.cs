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
    private int totalFencesOwned;
    private Unit[] units;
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
                    if ((cost.Key == ResourceType.Wood) || (cost.Key == ResourceType.Rocks))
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

    public bool create_and_add_Unit(Unit.UnitTypeEnum unitEnum, GridNode currentNode){
        // checki if the player has enough resources to buy the unit
        if (!buyUnit(unitEnum)){
            return false; // Not enough resources
        } else{
            // create the unit and add it to the player's unit list
            Unit newUnit = new Unit(unitEnum, currentNode, this.playerID);
            if (this.units == null){
                this.units = new Unit[1];
                this.units[0] = newUnit;
            } else {
                Array.Resize(ref this.units, this.totalUnitsOwned + 1);
                this.units[this.totalUnitsOwned] = newUnit;
            }
            this.totalUnitsOwned++;
            return true;
        }

    }
  
    public bool remove_and_delete_unit(Unit targetUnit, int targetIndex)
    {
        if (this.units == null || this.totalUnitsOwned <= 0 || targetUnit == null)
        {
            if (MessagePanel.Instance != null)
            {
                MessagePanel.Instance.Missing_Unit_Error();
            }
            return false;
        }

        if (targetIndex < 0 || targetIndex >= this.totalUnitsOwned || this.units[targetIndex] != targetUnit)
        {
            targetIndex = System.Array.IndexOf(this.units, targetUnit);
            if (targetIndex < 0 || targetIndex >= this.totalUnitsOwned)
            {
                if (MessagePanel.Instance != null)
                {
                    MessagePanel.Instance.Missing_Unit_Error();
                }
                return false;
            }
        }

        // Refund resources based on target unit's type
        Dictionary<ResourceType, int> costToRefund = null;
        switch (targetUnit.getUnitType())
        {
            case Unit.UnitTypeEnum.Swordsman:
                costToRefund = SwordsmanCost;
                break;
            case Unit.UnitTypeEnum.Archer:
                costToRefund = ArcherCost;
                break;
            case Unit.UnitTypeEnum.Cavalry:
                costToRefund = CavalryCost;
                break;
        }

        if (costToRefund != null)
        {
            foreach (var resource in costToRefund)
            {
                AddResource(resource.Key, resource.Value);
            }
        }

        // Remove visual object from the world / grid node via UnitPlacement
        UnitPlacement.RemoveUnit(targetUnit);

        // Remove from the player's unit array by shifting/resizing
        for (int i = targetIndex; i < this.totalUnitsOwned - 1; i++)
        {
            this.units[i] = this.units[i + 1];
        }
        this.units[this.totalUnitsOwned - 1] = null;
        this.totalUnitsOwned--;
        System.Array.Resize(ref this.units, this.totalUnitsOwned);

        return true;
    }

    public bool remove_weakest_unit(Unit.UnitTypeEnum targetType)
    {
        Unit weakest = weakestunit(targetType);
        if (weakest == null || this.units == null || this.totalUnitsOwned <= 0)
        {
            return false;
        }

        int targetIndex = -1;
        for (int i = 0; i < this.totalUnitsOwned; i++)
        {
            if (this.units[i] == weakest)
            {
                targetIndex = i;
                break;
            }
        }

        if (targetIndex < 0)
        {
            return false;
        }

        return remove_and_delete_unit(weakest, targetIndex);
    }

    // Helper function to get weakest unit of a specific type for a player
    // simple linear search 
    public Unit weakestunit(Unit.UnitTypeEnum targetType){
        if (this.units == null || this.totalUnitsOwned <= 0)
        {
            return null;
        }

        if (this.totalUnitsOwned == 1)
        {
            return (this.units[0] != null && this.units[0].getUnitType() == targetType)
                ? this.units[0]
                : null;
        }

        int minHealth = int.MaxValue;
        Unit weakestUnit = null;

        for (int i = 0; i < this.totalUnitsOwned; i++)
        {
            Unit candidate = this.units[i];
            if (candidate != null && candidate.getUnitType() == targetType)
            {
                int currentHealth = candidate.getCurrentHealth();
                if (currentHealth < minHealth)
                {
                    minHealth = currentHealth;
                    weakestUnit = candidate;
                }
            }
        }

        return weakestUnit;
    }
     
    // FENCE Mechanisms
    public bool buyFence(int type){
        if (type < 0 || type > 2){
            Debug.LogError("Invalid Fence Type");
            return false;
        } else if ((this.TrySpendResources(WoodFence) == false) || (this.TrySpendResources(StoneFence) == false)){
            Debug.LogError("Insufficient Funds");
            return false;
        } else {
            // fence ID - player's fence length + 1
            int fenceID = this.GetFences().Length + 1;
            // create fence object and link to player
            Fence newFence = new Fence(fenceID, type,this.getplayerID());
            // add fence object to the player's Fence Array
            if (this.fences == null){
                this.fences = new Fence[1];
                this.fences[0] = newFence;
            } else {
                Array.Resize(ref this.fences, this.totalFencesOwned + 1);
                this.fences[this.totalFencesOwned] = newFence;
            }
            this.totalFencesOwned++;
            return true;
        }
    }

    public bool refundFence(int type){
        return true;
    }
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
    internal int getTotalUnits(){ return this.totalUnitsOwned;}

    public Unit[] GetUnits(){ return this.units ?? new Unit[0];}
    public Fence[] GetFences(){ return this.fences ?? new Fence[0];}
}

    