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
        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        SetupMoveUnitForLastSpawned();
        
        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);
        // Test against player ID and unit owner ID equality upon creation
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Created unit owner ID must match player ID.");

        int woodBeforeRemoval = player.GetResource(ResourceType.Wood);
        int rocksBeforeRemoval = player.GetResource(ResourceType.Rocks);
        Vector3Int removedCoordinates = new Vector3Int(testNode.X, testNode.Y, 0);

        bool removed = player.remove_and_delete_Unit(Unit.UnitTypeEnum.Archer);
        yield return null;

        Assert.IsTrue(removed, "Archer unit should be successfully removed.");
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.IsFalse(testNode.isUnitPresent, "Node should no longer have an occupying unit.");
        
        Assert.AreEqual(woodBeforeRemoval + 3, player.GetResource(ResourceType.Wood));
        Assert.AreEqual(rocksBeforeRemoval + 3, player.GetResource(ResourceType.Rocks));
        
        Debug.Log($"Archer unit successfully removed and verified gone from coordinates ({removedCoordinates.x}, {removedCoordinates.y})");
    }

    [UnityTest]
    public IEnumerator Test_RemoveSwordsman()
    {
        player.AddResource(ResourceType.Wood, 5);
        player.AddResource(ResourceType.Rocks, 6);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Swordsman, testNode);
        SetupMoveUnitForLastSpawned();

        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);
        // Test against player ID and unit owner ID equality upon creation
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Created unit owner ID must match player ID.");

        int woodBeforeRemoval = player.GetResource(ResourceType.Wood);
        int rocksBeforeRemoval = player.GetResource(ResourceType.Rocks);
        Vector3Int removedCoordinates = new Vector3Int(testNode.X, testNode.Y, 0);

        bool removed = player.remove_and_delete_Unit(Unit.UnitTypeEnum.Swordsman);
        yield return null;

        Assert.IsTrue(removed, "Swordsman unit should be successfully removed.");
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.IsFalse(testNode.isUnitPresent, "Node should no longer have an occupying unit.");
        
        Assert.AreEqual(woodBeforeRemoval + 5, player.GetResource(ResourceType.Wood));
        Assert.AreEqual(rocksBeforeRemoval + 6, player.GetResource(ResourceType.Rocks));
        
        Debug.Log($"Swordsman unit successfully removed and verified gone from coordinates ({removedCoordinates.x}, {removedCoordinates.y})");
    }

    [UnityTest]
    public IEnumerator Test_RemoveCavalry()
    {
        player.AddResource(ResourceType.Wood, 7);
        player.AddResource(ResourceType.Rocks, 9);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Cavalry, testNode);
        SetupMoveUnitForLastSpawned();

        Unit occupyingUnit = testNode.getOccupyingUnit();
        Assert.IsNotNull(occupyingUnit);
        // Test against player ID and unit owner ID equality upon creation
        Assert.AreEqual(player.getplayerID(), occupyingUnit.getOwnerId(), "Created unit owner ID must match player ID.");

        int woodBeforeRemoval = player.GetResource(ResourceType.Wood);
        int rocksBeforeRemoval = player.GetResource(ResourceType.Rocks);
        Vector3Int removedCoordinates = new Vector3Int(testNode.X, testNode.Y, 0);

        bool removed = player.remove_and_delete_Unit(Unit.UnitTypeEnum.Cavalry);
        yield return null;

        Assert.IsTrue(removed, "Cavalry unit should be successfully removed.");
        Assert.AreEqual(0, player.getTotalUnits());
        Assert.IsFalse(testNode.isUnitPresent, "Node should no longer have an occupying unit.");
        
        Assert.AreEqual(woodBeforeRemoval + 7, player.GetResource(ResourceType.Wood));
        Assert.AreEqual(rocksBeforeRemoval + 9, player.GetResource(ResourceType.Rocks));
        
        Debug.Log($"Cavalry unit successfully removed and verified gone from coordinates ({removedCoordinates.x}, {removedCoordinates.y})");
    }

    [UnityTest]
    public IEnumerator Test_RemoveMultipleArchers_LowestHealthPriority()
    {
        // Spawn first archer
        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, testNode);
        SetupMoveUnitForLastSpawned();
        Unit firstArcher = player.GetUnits()[0];
        Assert.AreEqual(player.getplayerID(), firstArcher.getOwnerId(), "First archer owner ID must match player ID.");

        // Add resources for the second archer
        player.AddResource(ResourceType.Wood, 3);
        player.AddResource(ResourceType.Rocks, 3);

        GridNode secondNode = new GridNode(3, 3, Vector3.zero, TerrainType.Grass);
        player.create_and_add_Unit(Unit.UnitTypeEnum.Archer, secondNode);
        SetupMoveUnitForLastSpawned();
        Unit secondArcher = player.GetUnits()[1];
        Assert.AreEqual(player.getplayerID(), secondArcher.getOwnerId(), "Second archer owner ID must match player ID.");

        // Damage the first archer
        firstArcher.decreaseCurrentHealth(2);

        Assert.AreEqual(2, player.getTotalUnits());

        bool removed = player.remove_and_delete_Unit(Unit.UnitTypeEnum.Archer);
        yield return null;

        Assert.IsTrue(removed);
        Assert.AreEqual(1, player.getTotalUnits());
        
        Unit remainingUnit = player.GetUnits()[0];
        Assert.AreEqual(secondArcher, remainingUnit);
        Assert.AreEqual(player.getplayerID(), remainingUnit.getOwnerId(), "Remaining unit owner ID must still match player ID.");

        Debug.Log("Successfully removed lowest health duplicate Archer unit and verified remaining unit ownership.");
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

        bool removed = player.remove_and_delete_Unit(Unit.UnitTypeEnum.Cavalry);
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