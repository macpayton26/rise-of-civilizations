using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class GridNode_UnitPlacementTests
{
    private GridNode node;
    private Unit occupyingUnit;

    [SetUp]
    public void SetUp()
    {
        node = new GridNode(1, 1, new Vector3(1.5f, 1.5f, 0.0f), TerrainType.Grass);
    }

    [Test]
    public void NoUnitOnInitialization()
    {
        Assert.IsNull(node.getOccupyingUnit());
        Assert.IsFalse(node.isOccupied);
    }

    [Test]
    public void PlacingUnitShowsNodeIsOccupied()
    {
        occupyingUnit = new Unit(Unit.UnitTypeEnum.Archer, node);
        node.setOccupyingUnit(occupyingUnit);

        Assert.IsNotNull(node.getOccupyingUnit());
        Assert.AreSame(occupyingUnit, node.getOccupyingUnit());
        Assert.IsTrue(node.isOccupied);
    }

    [Test]
    public void NullingOccupyingUnitClearsNode()
    {
        occupyingUnit = new Unit(Unit.UnitTypeEnum.Archer, node);
        node.setOccupyingUnit(occupyingUnit);

        Assert.IsTrue(node.isOccupied);

        node.setOccupyingUnit(null);
        Assert.IsNull(node.getOccupyingUnit());
        Assert.IsFalse(node.isOccupied);
    }
}