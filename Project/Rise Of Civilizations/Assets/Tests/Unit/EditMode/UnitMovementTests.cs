using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitMovementTests
{

    private MoveUnit moveUnit;

    private GameObject generatorObject;
    private GridGenerator gridGenerator;

    private GameObject unitObject;
    private Unit unit;

    private GridNode destinationNode;

    [SetUp]
    public void SetUp()
    {
        generatorObject = new GameObject("Test GridGenerator");
        gridGenerator = generatorObject.AddComponent<GridGenerator>();

        unitObject = new GameObject("Test Unit");
        unit = unitObject.AddComponent<Unit>();
        moveUnit = unitObject.AddComponent<MoveUnit>();

        destinationNode = new GridNode(
            5,
            5,
            new Vector3(5.5f, 5.5f, 0),
            TerrainType.Grass
        );
    }

    // testing if I can move to a destination node
    [Test]
    public void CanMove_ValidNode()
    {
        Assert.IsTrue(moveUnit.CanMove(destinationNode));
    }

    [Test]
    public void CanMove_NullNode()
    {
        Assert.IsFalse(moveUnit.CanMove(null));
    }

    [Test]
    public void CanMove_UnwalkableNode()
    {
        destinationNode.setWalkable(false);
        Assert.IsFalse(moveUnit.CanMove(destinationNode));
    }

    [Test]
    public void CanMove_OccupiedNode()
    {
        destinationNode.setHasUnit(true);
        Assert.IsFalse(moveUnit.CanMove(destinationNode));
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(unitObject);
        Object.DestroyImmediate(generatorObject);
    }

    // Successful single-square movement
    [Test]
    public void STUB_MoveOneSquareUp()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_MoveOneSquareDown()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_MoveOneSquareLeft()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_MoveOneSquareRight()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_MoveOneSquareDiagonal()
    {
        // go through all four permutations: (-1, -1), (-1, 1), (1, 1), (1, -1)
        Assert.IsTrue(true);
    }

    // after valid movement    
    [Test]
    public void STUB_DestinationNodeBecomesCurrent()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_OldNodeIsNoLongerOccupied()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_OldNodeOccupyingUnitIsNull()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_NewCurrentNodeIsOccupied()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_MovedUnitOccupiesNewCurrentNode()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_TransformMovesToDestinationWorldPosition()
    {
        Assert.IsTrue(true);
    }

    // invalid moves
    [Test]
    public void STUB_CannotMoveOutsideGrid()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_CannotMoveIntoUnwalkableNode()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_CannotMoveIntoOccupiedNode()
    {
        Assert.IsTrue(true);
    }

    // after invalid move
    [Test]
    public void STUB_CurrentNodeDoesNotChange()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_CurrentNodeRemainsOccupied()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_CurrentNodeStillContainsMovingUnit()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_TransformDoesNotMove()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_StateOfDestinationNodeDoesNotChange()
    {
        Assert.IsTrue(true);
    }
}
