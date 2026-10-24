using System.Deployment.Internal;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitPlacementTests
{
    private GameObject generatorObject;
    private GridGenerator gridGenerator;

    private GameObject placementObject;
    private UnitPlacement unitPlacement;

    private GridNode node;

    private GameObject unitPrefabObject;

    private GameObject swordsmanPrefabObject;
    private GameObject archerPrefabObject;
    private GameObject cavalryPrefabObject;

    [SetUp]
    public void SetUp()
    {
        generatorObject = new GameObject("Test GridGenerator");
        gridGenerator = generatorObject.AddComponent<GridGenerator>();

        placementObject = new GameObject("Test UnitPlacement");
        unitPlacement = placementObject.AddComponent<UnitPlacement>();
        unitPlacement.setGridGenerator(gridGenerator);

        node = new GridNode(
            5,
            5,
            new Vector3(5.5f, 5.5f, 0),
            TerrainType.Grass
        );

        unitPrefabObject = new GameObject("Test Unit Prefab");
        unitPrefabObject.AddComponent<MoveUnit>();
        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Swordsman, unitPrefabObject);

        swordsmanPrefabObject = new GameObject("Test Swordsman Prefab");
        archerPrefabObject = new GameObject("Test Archer Prefab");
        cavalryPrefabObject = new GameObject("Test Cavalry Prefab");

        swordsmanPrefabObject.AddComponent<MoveUnit>();
        archerPrefabObject.AddComponent<MoveUnit>();
        cavalryPrefabObject.AddComponent<MoveUnit>();

        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Swordsman, swordsmanPrefabObject);
        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Archer, archerPrefabObject);
        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Cavalry, cavalryPrefabObject);
    }

    [Test]
    public void PlaceUnit_AssignsNodeAndOccupiesIt()
    {
        bool placeUnitResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);

        Unit placedUnit = node.getOccupyingUnit();

        Assert.IsTrue(placeUnitResult);
        Assert.IsTrue(node.isUnitPresent);
        Assert.IsNotNull(placedUnit);
        Assert.AreSame(node, placedUnit.getCurrentNode());
        Assert.AreEqual(node.WorldPosition, placedUnit.getMoveUnit().transform.position);
    }

    [Test]
    public void PlaceUnit_NullNode_DoesNotPlaceUnit()
    {
        LogAssert.Expect(
            LogType.Error,
            "Cannot place unit: GridNode does not exist."
        );

        bool placeUnitResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, (GridNode)null);

        Assert.IsFalse(placeUnitResult);
    }

    [Test]
    public void PlaceUnit_UnwalkableNode_DoesNotPlaceUnit()
    {
        node.setWalkable(false);

        LogAssert.Expect(
            LogType.Error,
            $"Cannot place unit at ({node.X}, {node.Y}): GridNode is not walkable."
        );

        bool placeUnitResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);

        Assert.IsFalse(placeUnitResult);
        Assert.IsFalse(node.isUnitPresent);
        Assert.IsNull(node.getOccupyingUnit());
    }

    [Test]
    public void PlaceUnit_OccupiedNode_DoesNotPlaceUnit()
    {
        Unit existingUnit = new Unit(Unit.UnitTypeEnum.Swordsman, node);

        node.setOccupyingUnit(existingUnit);

        LogAssert.Expect(
            LogType.Error,
            $"Cannot place unit at ({node.X}, {node.Y}): GridNode is occupied by another unit."
        );

        bool placeUnitResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);

        Assert.IsFalse(placeUnitResult);
        Assert.IsTrue(node.isUnitPresent);
        Assert.AreSame(existingUnit, node.getOccupyingUnit());
    }

    [Test]
    public void UnitPlacement_Swordsman_UsesCorrectPrefab()
    {
        unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);
        GameObject spawnedObject = node.getOccupyingUnit().getMoveUnit().gameObject;

        Assert.AreEqual("Test Swordsman Prefab(Clone)", spawnedObject.name);
    }

    [Test]
    public void UnitPlacement_Archer_UsesCorrectPrefab()
    {
        unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Archer, node);
        GameObject spawnedObject = node.getOccupyingUnit().getMoveUnit().gameObject;

        Assert.AreEqual("Test Archer Prefab(Clone)", spawnedObject.name);
    }

    [Test]
    public void UnitPlacement_Cavalry_UsesCorrectPrefab()
    {
        unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Cavalry, node);
        GameObject spawnedObject = node.getOccupyingUnit().getMoveUnit().gameObject;

        Assert.AreEqual("Test Cavalry Prefab(Clone)", spawnedObject.name);
    }

    [Test]
    public void UnitPlacement_NullPrefab()
    {
        unitPlacement.setUnitPrefab(Unit.UnitTypeEnum.Cavalry, null);

        LogAssert.Expect(
            LogType.Error,
            "No prefab exists for unit type: Cavalry"
        );

        bool placeUnitResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Cavalry, node);

        Assert.IsFalse(placeUnitResult);
        Assert.IsNull(node.getOccupyingUnit());
    }

    [Test]
    public void UnitPlacement_RemoveUnit()
    {
        bool unitPlacementResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);
        Unit unit = node.getOccupyingUnit();

        Assert.IsTrue(unitPlacementResult);
        Assert.IsTrue(node.isUnitPresent);
        Assert.IsNotNull(unit);
        Assert.AreSame(node, unit.getCurrentNode());
        Assert.AreEqual(node.WorldPosition, unit.getMoveUnit().transform.position);

        UnitPlacement.RemoveUnit(unit);

        Assert.IsNull(node.getOccupyingUnit());
        Assert.IsFalse(node.isUnitPresent);
        Assert.IsNull(unit.getCurrentNode());
        Assert.IsNull(unit.getMoveUnit());
    }

    [Test]
    public void UnitPlacement_RemoveUnit_NullNode()
    {
        bool unitPlacementResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);
        Unit unit = node.getOccupyingUnit();

        Assert.IsTrue(unitPlacementResult);
        Assert.IsTrue(node.isUnitPresent);
        Assert.IsNotNull(unit);
        Assert.AreSame(node, unit.getCurrentNode());
        Assert.AreEqual(node.WorldPosition, unit.getMoveUnit().transform.position);

        unit.setCurrentNode(null);

        LogAssert.Expect(
            LogType.Error,
            "Error: Unit does not belong to a node."
        );

        UnitPlacement.RemoveUnit(unit);

        Assert.IsTrue(node.isUnitPresent);
        Assert.AreSame(unit, node.getOccupyingUnit());
        Assert.IsNull(unit.getCurrentNode());
        Assert.IsNotNull(unit.getMoveUnit());
    }

    [Test]
    public void UnitPlacement_RemoveUnit_NullMoveUnit()
    {
        bool unitPlacementResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);
        Unit unit = node.getOccupyingUnit();

        Assert.IsTrue(unitPlacementResult);
        Assert.IsTrue(node.isUnitPresent);
        Assert.IsNotNull(unit);
        Assert.AreSame(node, unit.getCurrentNode());
        Assert.AreEqual(node.WorldPosition, unit.getMoveUnit().transform.position);

        unit.setMoveUnit(null);

        LogAssert.Expect(
            LogType.Error,
            "Error: Unit does not have a MoveUnit component."
        );

        UnitPlacement.RemoveUnit(unit);

        Assert.IsTrue(node.isUnitPresent);
        Assert.AreSame(unit, node.getOccupyingUnit());
        Assert.IsNotNull(unit.getCurrentNode());
        Assert.IsNull(unit.getMoveUnit());
    }

    [Test]
    public void UnitPlacement_RemoveUnit_SecondUnit()
    {
        bool unitPlacementResult = unitPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);
        Unit unit1 = node.getOccupyingUnit();

        Assert.IsTrue(unitPlacementResult);
        Assert.IsTrue(node.isUnitPresent);
        Assert.IsNotNull(unit1);
        Assert.AreSame(node, unit1.getCurrentNode());
        Assert.AreEqual(node.WorldPosition, unit1.getMoveUnit().transform.position);

        Unit unit2 = new Unit(Unit.UnitTypeEnum.Archer, node);
        unit2.setCurrentNode(node);
        node.setOccupyingUnit(unit2);

        LogAssert.Expect(
            LogType.Error,
            "Error: Node contains a different unit."
        );

        UnitPlacement.RemoveUnit(unit1);

        Assert.IsTrue(node.isUnitPresent);
        Assert.AreNotSame(unit1, node.getOccupyingUnit());
        Assert.AreSame(unit2, node.getOccupyingUnit());
        Assert.AreSame(node, unit1.getCurrentNode());
        Assert.AreSame(node, unit2.getCurrentNode());
        Assert.AreSame(unit1.getCurrentNode(), unit2.getCurrentNode());
        Assert.IsNotNull(unit1.getMoveUnit());
    }

    [TearDown]
    public void TearDown()
    {
        if (node.getOccupyingUnit() != null)
        {
            MoveUnit moveUnit = node.getOccupyingUnit().getMoveUnit();

            if (moveUnit != null)
            {
                Object.DestroyImmediate(moveUnit.gameObject);
            }
        }
        Object.DestroyImmediate(placementObject);
        Object.DestroyImmediate(generatorObject);
        Object.DestroyImmediate(unitPrefabObject);
        Object.DestroyImmediate(swordsmanPrefabObject);
        Object.DestroyImmediate(archerPrefabObject);
        Object.DestroyImmediate(cavalryPrefabObject);
    }
}
