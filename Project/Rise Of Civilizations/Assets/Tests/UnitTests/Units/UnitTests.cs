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
        Assert.AreEqual(1, swordsman.getAttackRangePoints());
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
        Assert.AreEqual(2, archer.getAttackRangePoints());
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
        Assert.AreEqual(1, cavalry.getAttackRangePoints());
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

    [Test]
    public void resetActiveMovementPointsTest()
    {
        unit.resetActiveMovementPoints();
        Assert.IsTrue(false);
    }

    // decrease activeMovementPoints;
    // decreaseCurrentHealth / resetCurrentHealth / isAlive
}