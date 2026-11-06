using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[TestFixture]
public class UnitAttackTests
{
    private Unit attacker;
    private Unit defender;

    private GridNode attackerNode;
    private GridNode defenderNode;

    private GameObject moveUnitObject;
    private MoveUnit moveUnit;

    private GameObject gridGenObject;
    private GridGenerator gridGen;
    private UnityEngine.Tilemaps.Tile grassTile;

    [SetUp]
    public void SetUp()
    {
        gridGenObject = new GameObject("Test Grid Generator");
        gridGenObject.AddComponent<Grid>();

        GameObject tilemapObject = new GameObject("Test Tilemap");
        tilemapObject.transform.SetParent(gridGenObject.transform);
        Tilemap tilemap = tilemapObject.AddComponent<Tilemap>();

        gridGen = gridGenObject.AddComponent<GridGenerator>();
        gridGen.width = 4;
        gridGen.height = 4;
        gridGen.generationMode = GenerationMode.Grasslands;
        gridGen.terrainTilemap = tilemap;

        grassTile = ScriptableObject.CreateInstance<UnityEngine.Tilemaps.Tile>();

        gridGen.terrainVisuals = new List<TerrainVisualData>
        {
            new TerrainVisualData
            {
                type = TerrainType.Grass,
                baseTile = grassTile
            }
        };

        gridGen.InitializeGrid();

        attackerNode = gridGen.GetNodeFromPosition(new Vector3Int(1, 1, 0));
        defenderNode = gridGen.GetNodeFromPosition(new Vector3Int(2, 1, 0));

        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, attackerNode, 1);
        defender = new Unit(Unit.UnitTypeEnum.Archer, defenderNode, 2);

        attackerNode.setOccupyingUnit(attacker);
        defenderNode.setOccupyingUnit(defender);

        moveUnitObject = new GameObject("Test Move Unit");
        moveUnit = moveUnitObject.AddComponent<MoveUnit>();

        attacker.setMoveUnit(moveUnit);
        defender.setMoveUnit(moveUnit);
    }

    [Test]
    public void BasicAttack()
    {
        Assert.IsTrue(UnitAttack.Attack(attacker, defender, gridGen));
        Assert.AreEqual(2, defender.getCurrentHealth());
    }

    [Test]
    public void KillingBlow()
    {
        for (int i = 1; i <= defender.getTotalHealth(); i++)
        {
            Assert.IsTrue(UnitAttack.Attack(attacker, defender, gridGen));
        }
        
        Assert.AreEqual(0, defender.getCurrentHealth());
        Assert.IsFalse(defender.isAlive);
        Assert.IsNull(defender.getCurrentNode());
        Assert.IsNull(defenderNode.getOccupyingUnit());
    }

    [Test]
    public void Overkill()
    {
        for (int i = 1; i <= defender.getTotalHealth(); i++)
        {
            Assert.IsTrue(UnitAttack.Attack(attacker, defender, gridGen));
        }

        Assert.AreEqual(0, defender.getCurrentHealth());
        Assert.IsFalse(defender.isAlive);
        Assert.IsNull(defender.getCurrentNode());
        Assert.IsNull(defenderNode.getOccupyingUnit());

        LogAssert.Expect(
            LogType.Error,
            "The target node is null."
        );
        LogAssert.Expect(
            LogType.Error,
            "Invalid attack."
        );

        Assert.IsFalse(UnitAttack.Attack(attacker, defender, gridGen));
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gridGenObject);
        Object.DestroyImmediate(grassTile);
    }
}