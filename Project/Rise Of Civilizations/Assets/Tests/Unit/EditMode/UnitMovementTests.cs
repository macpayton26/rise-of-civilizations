using NUnit.Framework;
using UnityEngine;

public class CanMoveTests
{
    private GridNode destinationNode;

    [SetUp]
    public void SetUp()
    {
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
        Assert.IsTrue(MoveUnit.CanMove(destinationNode));
    }

    [Test]
    public void CanMove_NullNode()
    {
        Assert.IsFalse(MoveUnit.CanMove(null));
    }

    [Test]
    public void CanMove_UnwalkableNode()
    {
        destinationNode.setWalkable(false);
        Assert.IsFalse(MoveUnit.CanMove(destinationNode));
    }

    [Test]
    public void CanMove_OccupiedNode()
    {
        Unit occupyingUnit = new Unit(Unit.UnitTypeEnum.Swordsman, destinationNode);
        destinationNode.setOccupyingUnit(occupyingUnit);
        Assert.IsFalse(MoveUnit.CanMove(destinationNode));
    }

    [TearDown]
    public void TearDown()
    {
    }
}

public class ValidMovementStateTests
{
    private GridNode oldNode;
    private GridNode destinationNode;

    private GameObject moveUnitObject;
    private Unit unit;

    private MoveUnit moveUnit;

    [SetUp]
    public void SetUp()
    {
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

        moveUnitObject = new GameObject("Test Unit for MoveUnit");
        moveUnitObject.transform.position = oldNode.WorldPosition;
        moveUnit = moveUnitObject.AddComponent<MoveUnit>();

        unit = new Unit(Unit.UnitTypeEnum.Swordsman, oldNode);

        moveUnit.setUnit(unit);
        unit.setMoveUnit(moveUnit);

        oldNode.setOccupyingUnit(unit);
    }

    [Test]
    public void OldNodeIsNoLongerOccupied()
    {
        bool tryMove = moveUnit.TryMove(destinationNode);
        Assert.IsTrue(tryMove);
        Assert.IsFalse(oldNode.isOccupied);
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
        Assert.IsTrue(destinationNode.isOccupied);
    }

    [Test]
    public void MovedUnitOccupiesNewCurrentNode()
    {
        bool tryMove = moveUnit.TryMove(destinationNode);
        Assert.IsTrue(tryMove);
        Assert.AreSame(unit, destinationNode.getOccupyingUnit());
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
        Object.DestroyImmediate(moveUnitObject);
    }
}

public class InvalidMovementStateTests
{
    private GridNode oldNode;
    private GridNode destinationNode;

    private GameObject moveUnitObject;
    private Unit unit;
    private MoveUnit moveUnit;

    private Unit occupyingUnit;

    [SetUp]
    public void SetUp()
    {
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

        moveUnitObject = new GameObject("Test Unit for MoveUnit");
        moveUnitObject.transform.position = oldNode.WorldPosition;
        moveUnit = moveUnitObject.AddComponent<MoveUnit>();

        unit = new Unit(Unit.UnitTypeEnum.Swordsman, oldNode);
        moveUnit.setUnit(unit);
        unit.setMoveUnit(moveUnit);

        oldNode.setOccupyingUnit(unit);
    }

    [Test]
    public void InvalidMovementState_DestinationNull()
    {
        bool tryMove = moveUnit.TryMove(null);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.isOccupied);
        Assert.AreSame(unit, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.AreEqual(moveUnit.transform.position, oldNode.WorldPosition);
    }

    [Test]
    public void InvalidMovementState_DestinationUnwalkable()
    {
        destinationNode.setWalkable(false);
        bool tryMove = moveUnit.TryMove(destinationNode);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.isOccupied);
        Assert.AreSame(unit, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.IsFalse(destinationNode.isOccupied);
        Assert.IsNull(destinationNode.getOccupyingUnit());

        Assert.AreEqual(moveUnit.transform.position, oldNode.WorldPosition);    
    }

    [Test]
    public void InvalidMovementState_DestinationOccupied()
    {
        occupyingUnit = new Unit(Unit.UnitTypeEnum.Swordsman, destinationNode);
        destinationNode.setOccupyingUnit(occupyingUnit);

        bool tryMove = moveUnit.TryMove(destinationNode);

        Assert.IsFalse(tryMove);

        Assert.IsTrue(oldNode.isOccupied);
        Assert.AreSame(unit, oldNode.getOccupyingUnit());
        Assert.AreSame(unit.getCurrentNode(), oldNode);

        Assert.IsTrue(destinationNode.isOccupied);
        Assert.AreSame(occupyingUnit, destinationNode.getOccupyingUnit());

        Assert.AreEqual(moveUnit.transform.position, oldNode.WorldPosition);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(moveUnitObject);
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

    private GameObject moveUnitObject;
    private MoveUnit moveUnit;

    [SetUp]
    public void SetUp()
    {
        moveUnitObject = new GameObject("Unit");
        moveUnit = moveUnitObject.AddComponent<MoveUnit>();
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
        Object.DestroyImmediate(moveUnitObject);
    }
}