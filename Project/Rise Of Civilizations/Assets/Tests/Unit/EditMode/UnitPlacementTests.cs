using NUnit.Framework;
using Unity.GraphToolkit.Editor;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitPlacementTests
{
    private GameObject generatorObject;
    private GridGenerator gridGenerator;

    private GameObject placementObject;
    private GridPlacement gridPlacement;

    private GridNode node;

    private GameObject unitPrefabObject;

    [SetUp]
    public void SetUp()
    {
        generatorObject = new GameObject("Test GridGenerator");
        gridGenerator = generatorObject.AddComponent<GridGenerator>();

        placementObject = new GameObject("Test GridPlacement");
        gridPlacement = placementObject.AddComponent<GridPlacement>();
        gridPlacement.setGridGenerator(gridGenerator);

        node = new GridNode(
            5,
            5,
            new Vector3(5.5f, 5.5f, 0),
            TerrainType.Grass
        );

        unitPrefabObject = new GameObject("Test Unit Prefab");
        unitPrefabObject.AddComponent<MoveUnit>();
        gridPlacement.setUnitPrefab(Unit.UnitTypeEnum.Swordsman, unitPrefabObject);
    }

    [Test]
    public void PlaceUnit_AssignsNodeAndOccupiesIt()
    {
        bool placeUnitResult = gridPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);

        Unit placedUnit = node.getOccupyingUnit();

        Assert.IsTrue(placeUnitResult);
        Assert.IsTrue(node.isOccupied);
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

        bool placeUnitResult = gridPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, (GridNode)null);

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

        bool placeUnitResult = gridPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);

        Assert.IsFalse(placeUnitResult);
        Assert.IsFalse(node.isOccupied);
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

        bool placeUnitResult = gridPlacement.PlaceUnit(Unit.UnitTypeEnum.Swordsman, node);

        Assert.IsFalse(placeUnitResult);
        Assert.IsTrue(node.isOccupied);
        Assert.AreSame(existingUnit, node.getOccupyingUnit());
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
    }
}
