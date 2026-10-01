using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

public class CanMoveTests
{

    private MoveUnit moveUnit;

    private GameObject generatorObject;
    private GridGenerator gridGenerator;

    private GameObject unitObject;
    private Unit unit;

    private GridNode destinationNode;

    // Testing valid moves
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
}

public class SingleSquareMovementTests
{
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
}

public class ValidMovementStateTests
{
    GridNode oldNode;
    GridNode destinationNode;

    private GameObject unitObject;
    private Unit unit;

    private MoveUnit moveUnit;

    [SetUp]
    public void SetUp()
    {
        unitObject = new GameObject("Test Unit");
        unit = unitObject.AddComponent<Unit>();
        moveUnit = unitObject.AddComponent<MoveUnit>();

        moveUnit.setUnit(unit);

        oldNode = new GridNode(
            5, 
            4, 
            new Vector3(5.5f, 4.5f, 0), 
            TerrainType.Grass
        );

        destinationNode = new GridNode(
            5,
            5,
            new Vector3(5.5f, 5.5f, 0),
            TerrainType.Grass
        );

        unit.setCurrentNode(oldNode);
        oldNode.setHasUnit(true);
        oldNode.setOccupyingUnit(unitObject);
        unitObject.transform.position = oldNode.WorldPosition;
    }

    [Test]
    public void OldNodeIsNoLongerOccupied()
    {
        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);
        Assert.IsTrue(tryMove);
        Assert.IsFalse(oldNode.getHasUnit());
    }

    [Test]
    public void OldNodeOccupyingUnitIsNull()
    {
        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);
        Assert.IsTrue(tryMove);
        Assert.IsNull(oldNode.getOccupyingUnit());
    }

    [Test]
    public void NewCurrentNodeIsOccupied()
    {
        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);
        Assert.IsTrue(tryMove);
        Assert.IsTrue(destinationNode.getHasUnit());
    }

    [Test]
    public void MovedUnitOccupiesNewCurrentNode()
    {
        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);
        Assert.IsTrue(tryMove);
        Assert.AreSame(unitObject, destinationNode.getOccupyingUnit());
    }

    [Test]
    public void DestinationNodeBecomesCurrent()
    {
        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);
        Assert.IsTrue(tryMove);
        Assert.AreSame(unit.getCurrentNode(), destinationNode);
    }

    [Test]
    public void TransformMovesToDestinationWorldPosition()
    {
        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);
        Assert.IsTrue(tryMove);
        Assert.AreEqual(moveUnit.transform.position, destinationNode.WorldPosition);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(unitObject);
    }
}

public class InvalidMovementStateTests
{
    GridNode oldNode;
    GridNode destinationNode;

    private GameObject unitObject;
    private Unit unit;

    private MoveUnit moveUnit;

    private GameObject occupyingUnitObject;

    [SetUp]
    public void SetUp()
    {
        unitObject = new GameObject("Test Unit");
        unit = unitObject.AddComponent<Unit>();
        moveUnit = unitObject.AddComponent<MoveUnit>();

        moveUnit.setUnit(unit);

        oldNode = new GridNode(
            5, 
            4, 
            new Vector3(5.5f, 4.5f, 0), 
            TerrainType.Grass
        );

        destinationNode = new GridNode(
            5,
            5,
            new Vector3(5.5f, 5.5f, 0),
            TerrainType.Grass
        );

        unit.setCurrentNode(oldNode);
        oldNode.setHasUnit(true);
        oldNode.setOccupyingUnit(unitObject);
        unitObject.transform.position = oldNode.WorldPosition;
    }

    [Test]
    public void InvalidMovementState_DestinationNull()
    {
        bool tryMove = moveUnit.TryMove(oldNode, null);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.getHasUnit());
        Assert.AreSame(unitObject, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.IsFalse(destinationNode.getHasUnit());
        Assert.IsNull(destinationNode.getOccupyingUnit());

        Assert.AreEqual(moveUnit.transform.position, oldNode.WorldPosition);
    }

    [Test]
    public void InvalidMovementState_DestinationUnwalkable()
    {
        destinationNode.setWalkable(false);
        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.getHasUnit());
        Assert.AreSame(unitObject, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.IsFalse(destinationNode.getHasUnit());
        Assert.IsNull(destinationNode.getOccupyingUnit());

        Assert.AreEqual(moveUnit.transform.position, oldNode.WorldPosition);    
    }

    [Test]
    public void InvalidMovementState_DestinationOccupied()
    {
        occupyingUnitObject = new GameObject("Occupying Unit Object");
        destinationNode.setOccupyingUnit(occupyingUnitObject);
        destinationNode.setHasUnit(true);

        bool tryMove = moveUnit.TryMove(oldNode, destinationNode);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.getHasUnit());
        Assert.AreSame(unitObject, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.IsFalse(destinationNode.getHasUnit());
        Assert.AreSame(occupyingUnitObject, destinationNode.getOccupyingUnit());

        Assert.AreEqual(moveUnit.transform.position, oldNode.WorldPosition);
    }

    [TearDown]
    public void TearDown()
    {
        if (occupyingUnitObject != null)
        {
            Object.DestroyImmediate(occupyingUnitObject);
        }

        Object.DestroyImmediate(unitObject);
    }
}