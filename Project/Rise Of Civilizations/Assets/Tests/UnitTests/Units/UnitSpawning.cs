using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitSpawning
{
    private Player player;
    private GridNode testNode;
    private GameObject unitPlacementObj;
    private UnitPlacement unitPlacement;


    [SetUp]
    public void SetUp()
    {
        player = new Player(1, "SpawningTestPlayer", Color.blue);
        testNode = new GridNode(2, 3, Vector3.zero, TerrainType.Grass);

        unitPlacementObj = new GameObject("UnitPlacementManager");
        unitPlacement = unitPlacementObj.AddComponent<UnitPlacement>();

        // Create individual dummy prefabs or use one for all types
        GameObject archerPrefab = new GameObject("Archer");
        archerPrefab.AddComponent<MoveUnit>();
        GameObject swordsmanPrefab = new GameObject("Swordsman");
        swordsmanPrefab.AddComponent<MoveUnit>();
        GameObject cavalryPrefab = new GameObject("Cavalry");
        cavalryPrefab.AddComponent<MoveUnit>();

        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Archer, archerPrefab);
        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Swordsman, swordsmanPrefab);
        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Cavalry, cavalryPrefab);
    }

    [TearDown]
    public void TearDown()
    {
        if (testNode != null)
        {
            testNode.setOccupyingUnit(null);
        }
        if (unitPlacementObj != null)
        {
            Object.DestroyImmediate(unitPlacementObj);
        }
    }

    [UnityTest]
    public IEnumerator Test_SpawnArcher()
    {
        player.AddResource(ResourceType.Wood, 5);
        player.AddResource(ResourceType.Rocks, 6);

        bool success = player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        SetupMoveUnitForLastSpawned();
        yield return null;

        Assert.IsTrue(success, "Purchase Successful!");
        
        Assert.IsTrue(testNode.isUnitPresent, "Node should be occupied by a unit.");
        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);
        
        // Test against player ID and unit owner ID equality
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Spawned unit owner ID must match player ID.");
        Assert.AreEqual(Unit.UnitTypeEnum.Archer, occupyingUnit.getUnitType());

        Debug.Log($"Archer Unit spawned and verified at ({testNode.X}, {testNode.Y})");
        Assert.AreEqual(1, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_SpawnSwordsman()
    {
        player.AddResource(ResourceType.Wood, 5);
        player.AddResource(ResourceType.Rocks, 6);

        bool success = player.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        SetupMoveUnitForLastSpawned();
        yield return null;

        Assert.IsTrue(success, "Purchase Successful!");
        
        Assert.IsTrue(testNode.isUnitPresent, "Node should be occupied by a unit.");
        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);

        // Test against player ID and unit owner ID equality
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Spawned unit owner ID must match player ID.");
        Assert.AreEqual(Unit.UnitTypeEnum.Swordsman, occupyingUnit.getUnitType());

        Debug.Log($"Swordsman Unit spawned and verified at ({testNode.X}, {testNode.Y})");
        Assert.AreEqual(1, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_SpawnCavalry()
    {
        player.AddResource(ResourceType.Wood, 7);
        player.AddResource(ResourceType.Rocks, 9);

        bool success = player.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode);
        SetupMoveUnitForLastSpawned();
        yield return null;

        Assert.IsTrue(success, "Purchase Successful!");
        
        Assert.IsTrue(testNode.isUnitPresent, "Node should be occupied by a unit.");
        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);

        // Test against player ID and unit owner ID equality
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Spawned unit owner ID must match player ID.");
        Assert.AreEqual(Unit.UnitTypeEnum.Cavalry, occupyingUnit.getUnitType());

        Debug.Log($"Cavalry Unit spawned and verified at ({testNode.X}, {testNode.Y})");
        Assert.AreEqual(1, player.getTotalUnits());
    }

    [UnityTest]
    public IEnumerator Test_RemoveArcher()
    {
        // add resources and spawn an archer
        player.AddResource(ResourceType.Wood, 5);
        player.AddResource(ResourceType.Rocks, 6);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        SetupMoveUnitForLastSpawned();  

        // assume the unit is there and remove it
        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Spawned unit owner ID must match player ID.");
        Assert.AreEqual(Unit.UnitTypeEnum.Archer, occupyingUnit.getUnitType());             

        // remove the unit and check that it was removed from the map and the player's data
        bool removed = player.remove_and_delete_unit(occupyingUnit, 0);
        yield return null;

        Assert.IsTrue(removed, "Archer unit should be successfully removed.");
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.IsFalse(testNode.isUnitPresent, "Node should no longer have an occupying unit.");

    }

    [UnityTest]
    public IEnumerator Test_RemoveSwordsman()
    {
        // add resources and spawn an archer
        player.AddResource(ResourceType.Wood, 7);
        player.AddResource(ResourceType.Rocks, 9);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        SetupMoveUnitForLastSpawned();  

        // assume the unit is there and remove it
        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Spawned unit owner ID must match player ID.");
        Assert.AreEqual(Unit.UnitTypeEnum.Swordsman, occupyingUnit.getUnitType());             

        // remove the unit and check that it was removed from the map and the player's data
        bool removed = player.remove_and_delete_unit(occupyingUnit, 0);
        yield return null;

        Assert.IsTrue(removed, "Swordsman unit should be successfully removed.");
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.IsFalse(testNode.isUnitPresent, "Node should no longer have an occupying unit.");

    }

    [UnityTest]
    public IEnumerator Test_RemoveCavalry()
    {
        // add resources and spawn an archer
        player.AddResource(ResourceType.Wood, 7);
        player.AddResource(ResourceType.Rocks, 9);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode);
        SetupMoveUnitForLastSpawned();  

        // assume the unit is there and remove it
        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Spawned unit owner ID must match player ID.");
        Assert.AreEqual(Unit.UnitTypeEnum.Cavalry, occupyingUnit.getUnitType());             

        // remove the unit and check that it was removed from the map and the player's data
        bool removed = player.remove_and_delete_unit(occupyingUnit, 0);
        yield return null;

        Assert.IsTrue(removed, "Cavalry unit should be successfully removed.");
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.IsFalse(testNode.isUnitPresent, "Node should no longer have an occupying unit.");

    }

    [UnityTest]
    public IEnumerator Remove_Lowest_Health_Unit_Test(){
        // Add enough resources for 3 archers
        player.AddResource(ResourceType.Wood, 40);
        player.AddResource(ResourceType.Rocks, 40);

        // Use 3 distinct, walkable, unoccupied GridNodes so UnitPlacement assigns MoveUnit to each
        // (Replace grid.GetNode(...) with however your test suite creates/fetches GridNodes)
        GridNode node1 = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);// Example of creating a grid and getting a node
        GridNode node2 = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
        GridNode node3 = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);

        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, node1);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, node2);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, node3);
        yield return null;

        // Archer starting health is 3 -> set healths to 3, 2, and 1
        player.GetUnits()[1].decreaseCurrentHealth(1); // 3 - 1 = 2
        player.GetUnits()[2].decreaseCurrentHealth(2); // 3 - 2 = 1

        // Removes index 2 (health = 1), leaving healths [3, 2]

        bool removedFirst = player.remove_weakest_unit(Unit.UnitTypeEnum.Archer);
        Assert.IsTrue(removedFirst);
        Assert.AreEqual(2, player.getTotalUnits());

        // Removes index 1 (health = 2), leaving health [3]
        bool removedSecond = player.remove_weakest_unit(Unit.UnitTypeEnum.Archer);
        Assert.IsTrue(removedSecond);
        Assert.AreEqual(1, player.getTotalUnits());
    }
    [UnityTest]
    public IEnumerator Remove_Lowest_Health_Unit_Multiple_Types()
    {
        player.AddResource(ResourceType.Wood, 80);
        player.AddResource(ResourceType.Rocks, 80);

        GridNode node1 = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
        GridNode node2 = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
        GridNode node3 = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);
        GridNode node4 = new GridNode(0, 0, Vector3.zero, TerrainType.Grass);

        // 2 units of same type (Archer) + 2 units of different types (Swordsman, Cavalry)
        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, node1);
        SetupMoveUnitForLastSpawned();
        yield return null;

        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, node2);
        SetupMoveUnitForLastSpawned();
        yield return null;

        player.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, node3);
        SetupMoveUnitForLastSpawned();
        yield return null;

        player.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, node4);
        SetupMoveUnitForLastSpawned();
        yield return null;

        player.GetUnits()[0].decreaseCurrentHealth(1); // Archer 0: health = 2
        player.GetUnits()[1].decreaseCurrentHealth(2); // Archer 1: health = 1 (weakest Archer)

        bool removed = player.remove_weakest_unit(Unit.UnitTypeEnum.Archer);
        yield return null;

        Assert.IsTrue(removed);
        Assert.AreEqual(3, player.getTotalUnits());
        Assert.IsFalse(node2.isUnitPresent, "Removed weakest Archer node should no longer have an occupying unit.");
    }

    [UnityTest]
    public IEnumerator Test_AddUnit_InsufficientResources()
    {
        player.TrySpendResources(new System.Collections.Generic.Dictionary<ResourceType, int> {
            { ResourceType.Wood, player.GetResource(ResourceType.Wood) },
            { ResourceType.Rocks, player.GetResource(ResourceType.Rocks) }
        });

        int initialWood = player.GetResource(ResourceType.Wood);
        int initialRocks = player.GetResource(ResourceType.Rocks);

        bool success = player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        yield return null;

        Assert.IsFalse(success, "Spawning should fail due to insufficient resources.");
        Assert.AreEqual(0, player.getTotalUnits(), "No units should be added.");
        Assert.AreEqual(initialWood, player.GetResource(ResourceType.Wood));
        Assert.AreEqual(initialRocks, player.GetResource(ResourceType.Rocks));
    }

    [UnityTest]
    public IEnumerator Test_RemoveUnit_InsufficientUnits()
    {
        Assert.AreEqual(0, player.getTotalUnits());

        int initialWood = player.GetResource(ResourceType.Wood);
        int initialRocks = player.GetResource(ResourceType.Rocks);

        bool removed = player.remove_weakest_unit(Unit.UnitTypeEnum.Cavalry);
        yield return null;

        Assert.IsFalse(removed, "Removal should fail when no units of that type exist.");
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.AreEqual(initialWood, player.GetResource(ResourceType.Wood));
        Assert.AreEqual(initialRocks, player.GetResource(ResourceType.Rocks));
    }

    // --- Helper Methods ---
    private void SetupMoveUnitForLastSpawned()
    {
        var units = player.GetUnits();
        if (units != null && units.Length > 0)
        {
            var unit = units[units.Length - 1];
            if (unit.getMoveUnit() == null)
            {
                GameObject unitObj = new GameObject("TestMoveUnitObject");
                MoveUnit moveUnit = unitObj.AddComponent<MoveUnit>();
                moveUnit.setUnit(unit);
                unit.setMoveUnit(moveUnit);
                if (unit.getCurrentNode() != null)
                {
                    unit.getCurrentNode().setOccupyingUnit(unit);
                }
            }
        }
    }
}