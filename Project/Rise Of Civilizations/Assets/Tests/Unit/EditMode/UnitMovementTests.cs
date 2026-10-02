using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

public class CanMoveTests
{

    private MoveUnit moveUnit;

    //private GameObject generatorObject;
    //private GridGenerator gridGenerator;

    private GameObject unitObject;
    private Unit unit;

    private GridNode destinationNode;

    // Testing valid moves
    [SetUp]
    public void SetUp()
    {
        //generatorObject = new GameObject("Test GridGenerator");
        //gridGenerator = generatorObject.AddComponent<GridGenerator>();

        unitObject = new GameObject("Test Unit");
        //unit = unitObject.AddComponent<Unit>();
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
        //Object.DestroyImmediate(generatorObject);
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
        bool tryMove = moveUnit.TryMove(destinationNode);
        Assert.IsTrue(tryMove);
        Assert.IsFalse(oldNode.getHasUnit());
    }

    [Test]
    public void OldNodeOccupyingUnitIsNull()
    {
        bool tryMove = moveUnit.TryMove(destinationNode);
        Assert.IsTrue(tryMove);
        Assert.IsNull(oldNode.getOccupyingUnit());
    }

    [Test]
    public void NewCurrentNodeIsOccupied()
    {
        bool tryMove = moveUnit.TryMove(destinationNode);
        Assert.IsTrue(tryMove);
        Assert.IsTrue(destinationNode.getHasUnit());
    }

    [Test]
    public void MovedUnitOccupiesNewCurrentNode()
    {
        bool tryMove = moveUnit.TryMove(destinationNode);
        Assert.IsTrue(tryMove);
        Assert.AreSame(unitObject, destinationNode.getOccupyingUnit());
    }

    [Test]
    public void DestinationNodeBecomesCurrent()
    {
        bool tryMove = moveUnit.TryMove(destinationNode);
        Assert.IsTrue(tryMove);
        Assert.AreSame(unit.getCurrentNode(), destinationNode);
    }

    [Test]
    public void TransformMovesToDestinationWorldPosition()
    {
        bool tryMove = moveUnit.TryMove(destinationNode);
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
        bool tryMove = moveUnit.TryMove(null);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.getHasUnit());
        Assert.AreSame(unitObject, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.AreEqual(moveUnit.transform.position, oldNode.WorldPosition);
    }

    [Test]
    public void InvalidMovementState_DestinationUnwalkable()
    {
        destinationNode.setWalkable(false);
        bool tryMove = moveUnit.TryMove(destinationNode);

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

        bool tryMove = moveUnit.TryMove(destinationNode);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.getHasUnit());
        Assert.AreSame(unitObject, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.IsTrue(destinationNode.getHasUnit());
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

public class SingleSquareMovementTests
{
    private Vector2 moveInput;
    
    private static readonly Vector3Int UP = new Vector3Int(0, 1, 0);
    private static readonly Vector3Int UP_RIGHT = new Vector3Int(1, 1, 0);
    private static readonly Vector3Int RIGHT = new Vector3Int(1, 0, 0);
    private static readonly Vector3Int DOWN_RIGHT = new Vector3Int(1, -1, 0);
    private static readonly Vector3Int DOWN = new Vector3Int(0, -1, 0);
    private static readonly Vector3Int DOWN_LEFT = new Vector3Int(-1, -1, 0);
    private static readonly Vector3Int LEFT = new Vector3Int(-1, 0, 0);
    private static readonly Vector3Int UP_LEFT = new Vector3Int(-1, 1, 0);

    private GameObject unitObject;
    private MoveUnit moveUnit;

    [SetUp]
    public void SetUp()
    {
        unitObject = new GameObject("Unit");
        moveUnit = unitObject.AddComponent<MoveUnit>();
    }

    [Test]
    public void MoveOneSquare_Up()
    {
        moveInput = new Vector2(0.0f, 1.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), UP);
    }

    [Test]
    public void MoveOneSquare_UpRight()
    {
        moveInput = new Vector2(1.0f, 1.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), UP_RIGHT);
    }

    [Test]
    public void MoveOneSquare_Right()
    {
        moveInput = new Vector2(1.0f, 0.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), RIGHT);
    }

    [Test]
    public void MoveOneSquare_DownRight()
    {
        moveInput = new Vector2(1.0f, -1.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), DOWN_RIGHT);
    }

    [Test]
    public void MoveOneSquare_Down()
    {
        moveInput = new Vector2(0.0f, -1.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), DOWN);
    }

    [Test]
    public void MoveOneSquare_DownLeft()
    {
        moveInput = new Vector2(-1.0f, -1.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), DOWN_LEFT);
    }

    [Test]
    public void MoveOneSquare_Left()
    {
        moveInput = new Vector2(-1.0f, 0.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), LEFT);
    }

    [Test]
    public void MoveOneSquare_UpLeft()
    {
        moveInput = new Vector2(-1.0f, 1.0f);
        Assert.AreEqual(moveUnit.GetDirection(moveInput), UP_LEFT);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(unitObject);
    }
}