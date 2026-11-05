using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

[TestFixture]
public class UnitAttackTests
{
    private Unit attacker;
    private Unit defender;

    private GridNode attackerNode;
    private GridNode defenderNode;

    private GameObject moveUnitObject;
    private MoveUnit moveUnit;

    [SetUp]
    public void SetUp()
    {
        attackerNode = new GridNode(1, 1, new Vector3(1.5f, 1.5f, 0), TerrainType.Grass);
        defenderNode = new GridNode(2, 1, new Vector3(2.5f, 1.5f, 0), TerrainType.Grass);

        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, attackerNode);
        defender = new Unit(Unit.UnitTypeEnum.Archer, defenderNode);

        attackerNode.setOccupyingUnit(attacker);
        defenderNode.setOccupyingUnit(defender);

        moveUnitObject = new GameObject("Test MoveUnit object");
        moveUnit = moveUnitObject.AddComponent<MoveUnit>();

        attacker.setMoveUnit(moveUnit);
        defender.setMoveUnit(moveUnit);
    }

    [Test]
    public void BasicAttack()
    {
        //Assert.IsTrue(UnitAttack.Attack(attacker, defender));
        Assert.AreEqual(2, defender.getCurrentHealth());

        // need to update to work with existing UnitAttack.Attack()
        Assert.IsTrue(false);
    }

    [Test]
    public void KillingBlow()
    {
        for (int i = 1; i <= defender.getTotalHealth(); i++)
        {
            //Assert.IsTrue(UnitAttack.Attack(attacker, defender));
        }
        
        Assert.AreEqual(0, defender.getCurrentHealth());
        Assert.IsFalse(defender.isAlive);
        Assert.IsNull(defender.getCurrentNode());
        Assert.IsNull(defenderNode.getOccupyingUnit());

        // need to update to work with existing UnitAttack.Attack()
        Assert.IsTrue(false);
    }

    [Test]
    public void Overkill()
    {
        for (int i = 1; i <= defender.getTotalHealth(); i++)
        {
            //Assert.IsTrue(UnitAttack.Attack(attacker, defender));
        }

        Assert.AreEqual(0, defender.getCurrentHealth());
        Assert.IsFalse(defender.isAlive);
        Assert.IsNull(defender.getCurrentNode());
        Assert.IsNull(defenderNode.getOccupyingUnit());

        //Assert.IsFalse(UnitAttack.Attack(attacker, defender));

        // need to update to work with existing UnitAttack.Attack()
        Assert.IsTrue(false);
    }

    [TearDown]
    public void TearDown()
    {
        if(moveUnitObject != null)
        {
            Object.DestroyImmediate(moveUnitObject);
        }
    }
}