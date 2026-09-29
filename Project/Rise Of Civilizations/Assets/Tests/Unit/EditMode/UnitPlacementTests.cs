using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitPlacementTests
{
    private GameObject generatorObject;
    private GridGenerator gridGenerator;

    private GameObject placementObject;
    private GridPlacement gridPlacement;

    private GameObject unitObject;
    private Unit unit;

    private GridNode node;

    private GameObject placedUnitObject;
    private GameObject existingUnitObject;

    [SetUp]
    public void SetUp()
    {
        generatorObject = new GameObject("Test GridGenerator");
        gridGenerator = generatorObject.AddComponent<GridGenerator>();

        placementObject = new GameObject("Test GridPlacement");
        gridPlacement = placementObject.AddComponent<GridPlacement>();
        gridPlacement.setGridGenerator(gridGenerator);

        unitObject = new GameObject("Test Unit");
        unit = unitObject.AddComponent<Unit>();
        unitObject.AddComponent<MoveUnit>();

        node = new GridNode(
            5,
            5,
            new Vector3(5.5f, 5.5f, 0),
            TerrainType.Grass
        );
    }

    [Test]
    public void PlaceUnit_AssignsNodeAndOccupiesIt()
    {
        bool placeUnitResult = gridPlacement.PlaceUnit(unit, node);

        placedUnitObject = node.getOccupyingUnit();
        Unit placedUnit = placedUnitObject.GetComponent<Unit>();

        Assert.IsTrue(placeUnitResult);
        Assert.IsTrue(node.getHasUnit());
        Assert.AreSame(placedUnitObject, node.getOccupyingUnit());
        Assert.AreSame(node, placedUnit.getCurrentNode());
        Assert.AreEqual(node.WorldPosition, placedUnitObject.transform.position);
    }

    [Test]
    public void PlaceUnit_NullNode_DoesNotPlaceUnit()
    {
        LogAssert.Expect(
            LogType.Error,
            "Cannot place unit: GridNode does not exist."
        );

        bool placeUnitResult = gridPlacement.PlaceUnit(unit, (GridNode)null);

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

        bool placeUnitResult = gridPlacement.PlaceUnit(unit, node);

        Assert.IsFalse(placeUnitResult);
        Assert.IsFalse(node.getHasUnit());
        Assert.IsNull(node.getOccupyingUnit());
    }

    [Test]
    public void PlaceUnit_OccupiedNode_DoesNotPlaceUnit()
    {
        existingUnitObject = new GameObject("ExistingUnit");

        node.setHasUnit(true);
        node.setOccupyingUnit(existingUnitObject);

        LogAssert.Expect(
            LogType.Error,
            $"Cannot place unit at ({node.X}, {node.Y}): GridNode is occupied by another unit."
        );

        bool placeUnitResult = gridPlacement.PlaceUnit(unit, node);

        Assert.IsFalse(placeUnitResult);
        Assert.IsTrue(node.getHasUnit());
        Assert.AreSame(existingUnitObject, node.getOccupyingUnit());
    }

    [TearDown]
    public void TearDown()
    {
        if (existingUnitObject != null)
        {
            Object.DestroyImmediate(existingUnitObject);
        }

        if (placedUnitObject != null)
        { 
            Object.DestroyImmediate(placedUnitObject);
        }

        Object.DestroyImmediate(unitObject);
        Object.DestroyImmediate(placementObject);
        Object.DestroyImmediate(generatorObject);

    }
}
