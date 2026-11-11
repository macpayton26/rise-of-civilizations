using NUnit.Framework;
using UnityEngine;

[TestFixture]
public class Unit_SwordsmanInitializationTests
{
    private Unit swordsman;
    private GridNode node;

    [OneTimeSetUp]
    public void oneTimeSetUp()
    {
        node = new GridNode(1, 1, new Vector3(1.0f, 1.0f, 0.0f), TerrainType.Grass);
        swordsman = new Unit(Unit.UnitTypeEnum.Swordsman, node);
    }

    [Test]
    public void Swordsman_CurrentNode()
    {
        Assert.AreSame(node, swordsman.getCurrentNode());
    }

    [Test]
    public void Swordsman_TotalMovementPoints()
    {
        Assert.AreEqual(2, swordsman.getTotalMovementPoints());
    }

    [Test]
    public void Swordsman_TotalHealth()
    {
        Assert.AreEqual(5, swordsman.getTotalHealth());
    }

    [Test]
    public void Swordsman_AttackRangePoints()
    {
        Assert.AreEqual(1, swordsman.getAttackRangePoints().min);
        Assert.AreEqual(1, swordsman.getAttackRangePoints().max);
    }

    [Test]
    public void Swordsman_AttackStrengthPoints()
    {
        Assert.AreEqual(1, swordsman.getAttackStrengthPoints());
    }

    [Test]
    public void Swordsman_UnitTypeString()
    {
        Assert.AreEqual("Swordsman", swordsman.getUnitTypeString());
    }

    [Test]
    public void Swordsman_UnitTypeEnum()
    {
        Assert.AreEqual(Unit.UnitTypeEnum.Swordsman, swordsman.getUnitType());
    }

    [Test]
    public void Swordsman_ActiveMovementPoints()
    {
        Assert.AreEqual(2, swordsman.getActiveMovementPoints());
    }

    [Test]
    public void Swordsman_CurrentHealth()
    {
        Assert.AreEqual(5, swordsman.getCurrentHealth());
    }
}

public class Unit_ArcherInitializationTests
{
    private Unit archer;
    private GridNode node;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        node = new GridNode(1, 1, new Vector3(1.0f, 1.0f, 0.0f), TerrainType.Grass);
        archer = new Unit(Unit.UnitTypeEnum.Archer, node);
    }

    [Test]
    public void Archer_CurrentNode()
    {
        Assert.AreSame(node, archer.getCurrentNode());
    }

    [Test]
    public void Archer_TotalMovementPoints()
    {
        Assert.AreEqual(2, archer.getTotalMovementPoints());
    }

    [Test]
    public void Archer_TotalHealth()
    {
        Assert.AreEqual(3, archer.getTotalHealth());
    }

    [Test]
    public void Archer_AttackRangePoints()
    {
        Assert.AreEqual(2, archer.getAttackRangePoints().min);
        Assert.AreEqual(2, archer.getAttackRangePoints().max);
    }

    [Test]
    public void Archer_AttackStrengthPoints()
    {
        Assert.AreEqual(2, archer.getAttackStrengthPoints());
    }

    [Test]
    public void Archer_UnitTypeString()
    {
        Assert.AreEqual("Archer", archer.getUnitTypeString());
    }

    [Test]
    public void Archer_UnitTypeEnum()
    {
        Assert.AreEqual(Unit.UnitTypeEnum.Archer, archer.getUnitType());
    }

    [Test]
    public void Archer_ActiveMovementPoints()
    {
        Assert.AreEqual(2, archer.getActiveMovementPoints());
    }

    [Test]
    public void Archer_CurrentHealth()
    {
        Assert.AreEqual(3, archer.getCurrentHealth());
    }
}

public class Unit_CavalryInitializationTests
{
    private Unit cavalry;
    private GridNode node;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        node = new GridNode(1, 1, new Vector3(1.0f, 1.0f, 0.0f), TerrainType.Grass);
        cavalry = new Unit(Unit.UnitTypeEnum.Cavalry, node);
    }

    [Test]
    public void Cavalry_CurrentNode()
    {
        Assert.AreSame(node, cavalry.getCurrentNode());
    }

    [Test]
    public void Cavalry_TotalMovementPoints()
    {
        Assert.AreEqual(4, cavalry.getTotalMovementPoints());
    }

    [Test]
    public void Cavalry_TotalHealth()
    {
        Assert.AreEqual(7, cavalry.getTotalHealth());
    }

    [Test]
    public void Cavalry_AttackRangePoints()
    {
        Assert.AreEqual(1, cavalry.getAttackRangePoints().min);
        Assert.AreEqual(1, cavalry.getAttackRangePoints().max);
    }

    [Test]
    public void Cavalry_AttackStrengthPoints()
    {
        Assert.AreEqual(3, cavalry.getAttackStrengthPoints());
    }

    [Test]
    public void Cavalry_UnitTypeString()
    {
        Assert.AreEqual("Horsey Dude", cavalry.getUnitTypeString());
    }

    [Test]
    public void Cavalry_UnitTypeEnum()
    {
        Assert.AreEqual(Unit.UnitTypeEnum.Cavalry, cavalry.getUnitType());
    }

    [Test]
    public void Cavalry_ActiveMovementPoints()
    {
        Assert.AreEqual(4, cavalry.getActiveMovementPoints());
    }

    [Test]
    public void Cavalry_CurrentHealth()
    {
        Assert.AreEqual(7, cavalry.getCurrentHealth());
    }
}

[TestFixture]
public class UnitFunctionTests
{
    private Unit unit;
    private GridNode node;

    [SetUp]
    public void SetUp()
    {
        node = new GridNode(1, 1, new Vector3(1.0f, 1.0f, 0.0f), TerrainType.Grass);
        unit = new Unit(Unit.UnitTypeEnum.Cavalry, node);
    }

    [Test]
    public void decreaseActiveMovementPointsTest()
    {
        unit.decreaseActiveMovementPoints(2);
        Assert.AreEqual(2, unit.getActiveMovementPoints());
    }

    [Test]
    public void resetActiveMovementPointsTest()
    {
        unit.decreaseActiveMovementPoints(2);
        Assert.AreEqual(2, unit.getActiveMovementPoints());

        unit.resetActiveMovementPoints();
        Assert.AreEqual(4, unit.getActiveMovementPoints());        
    }

    [Test]
    public void decreaseActiveMovementPoints_PastZero()
    {
        unit.decreaseActiveMovementPoints(5);
        Assert.AreEqual(0, unit.getActiveMovementPoints());
    }

    [Test]
    public void isAliveTest()
    {
        Assert.IsTrue(unit.isAlive);
    }

    [Test]
    public void decreaseCurrentHealthTest()
    {
        unit.decreaseCurrentHealth(3);
        Assert.AreEqual(4, unit.getCurrentHealth());
        Assert.IsTrue(unit.isAlive);
    }

    [Test]
    public void resetCurrentHealthTest()
    {
        unit.decreaseCurrentHealth(3);
        Assert.AreEqual(4, unit.getCurrentHealth());
        Assert.IsTrue(unit.isAlive);

        unit.resetCurrentHealth();
        Assert.AreEqual(7, unit.getCurrentHealth());
        Assert.IsTrue(unit.isAlive);
    }

    [Test]
    public void decreaseCurrentHealth_PastZero()
    {
        unit.decreaseCurrentHealth(8);
        Assert.AreEqual(0, unit.getCurrentHealth());
        Assert.IsFalse(unit.isAlive);
    }
}