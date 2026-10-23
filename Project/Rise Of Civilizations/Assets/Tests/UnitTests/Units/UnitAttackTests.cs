using NUnit.Framework;
using UnityEngine;

[TestFixture]
public class UnitAttackTests
{
    private Unit attacker;
    private Unit defender;

    private GridNode attackerNode;
    private GridNode defenderNode;

    [SetUp]
    public void SetUp()
    {
        attackerNode = new GridNode(1, 1, new Vector3(1.5f, 1.5f, 0), TerrainType.Grass);
        defenderNode = new GridNode(2, 1, new Vector3(2.5f, 1.5f, 0), TerrainType.Grass);

        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, attackerNode);
        defender = new Unit(Unit.UnitTypeEnum.Archer, defenderNode);
    }

    [Test]
    public void BasicAttack()
    {
        Assert.IsTrue(UnitAttack.Attack(attacker, defender));
        Assert.AreEqual(2, defender.getCurrentHealth());
    }

    [Test]
    public void KillingBlow()
    {
        for (int i = 1; i <= defender.getTotalHealth(); i++)
        {
            Assert.IsTrue(UnitAttack.Attack(attacker, defender));
        }
        
        Assert.AreEqual(0, defender.getCurrentHealth());
        Assert.IsFalse(defender.isAlive());
    }

    [Test]
    public void Overkill()
    {
        for (int i = 1; i <= defender.getTotalHealth()+1; i++)
        {
            Assert.IsTrue(UnitAttack.Attack(attacker, defender));
        }
        
        Assert.AreEqual(0, defender.getCurrentHealth());
        Assert.IsFalse(defender.isAlive());
    }
}