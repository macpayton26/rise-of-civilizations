using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.TestTools;

public class AttackRangeCalculatorTests
{
    private TestGridProvider gridProvider;
    private Dictionary<Vector3Int, GridNode> grid;
    private AttackRangeCalculator attackCalculator;
    private List<GridNode> includedNodes;
    List<GridNode> excludedNodes;
    Unit attacker;
    GridNode center;
    GridNode corner;
    GridNode edge;
    HashSet<GridNode> attackRange;

    [SetUp]
    public void SetUp()
    {
        grid = new Dictionary<Vector3Int, GridNode>();

        for (int x = 0; x < 5; x++)
        {
            for (int y = 0; y < 5; y++)
            {
                Vector3Int coordinates = new Vector3Int(x, y, 0);

                grid.Add(
                    coordinates, 
                    new GridNode(
                        x, 
                        y, 
                        new Vector3(x, y, 0), 
                        TerrainType.Grass
                    )
                );
            }
        }

        center = grid[new Vector3Int(2, 2, 0)];
        includedNodes = new List<GridNode>();
        excludedNodes = new List<GridNode>{center};

        attackCalculator = new AttackRangeCalculator();

        gridProvider = new TestGridProvider(grid);
        attackCalculator.setGridProvider(gridProvider);

        corner = grid[new Vector3Int(0, 4, 0)];
        edge = grid[new Vector3Int(0, 2, 0)];
    }

    [Test]
    public void AttackRange_Swordsman_Included()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, center);
        center.setOccupyingUnit(attacker);

        Assert.AreEqual((1, 1), attacker.getAttackRangePoints());

        for (int x = 1; x <= 3; x++)
        {
            for (int y = 1; y <= 3; y++)
            {
                if (x == 2 && y == 2)
                {
                    continue;
                }

                Vector3Int includedPos = new Vector3Int(x, y, 0);
                includedNodes.Add(gridProvider.GetNodeFromPosition(includedPos));
            }
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.That(includedNodes, Is.EquivalentTo(attackRange));
    }

    [Test]
    public void AttackRange_Swordsman_Excluded()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, center);
        center.setOccupyingUnit(attacker);

        Assert.AreEqual((1, 1), attacker.getAttackRangePoints());

        for (int x = 0; x <= 4; x++)
        {
            for (int y = 0; y <= 4; y++)
            {
                if ((x >= 1) && (x <=3))
                {
                    if ((y >= 1) && (y <= 3))
                    {
                        continue;                        
                    }
                }

                Vector3Int excludedPos = new Vector3Int(x, y, 0);
                excludedNodes.Add(grid[excludedPos]);
            }
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.IsFalse(attackRange.Overlaps(excludedNodes));
    }

    [Test]
    public void AttackRange_Cavalry_Included()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Cavalry, center);
        center.setOccupyingUnit(attacker);

        Assert.AreEqual((1, 1), attacker.getAttackRangePoints());

        for (int x = 1; x <= 3; x++)
        {
            for (int y = 1; y <= 3; y++)
            {
                if (x == 2 && y == 2)
                {
                    continue;
                }

                Vector3Int includedPos = new Vector3Int(x, y, 0);
                includedNodes.Add(gridProvider.GetNodeFromPosition(includedPos));
            }
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.That(includedNodes, Is.EquivalentTo(attackRange));
    }

    [Test]
    public void AttackRange_Cavalry_Excluded()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Cavalry, center);
        center.setOccupyingUnit(attacker);

        Assert.AreEqual((1, 1), attacker.getAttackRangePoints());

        for (int x = 0; x <= 4; x++)
        {
            for (int y = 0; y <= 4; y++)
            {
                if ((x >= 1) && (x <=3))
                {
                    if ((y >= 1) && (y <= 3))
                    {
                        continue;                        
                    }
                }

                Vector3Int excludedPos = new Vector3Int(x, y, 0);
                excludedNodes.Add(grid[excludedPos]);
            }
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.IsFalse(attackRange.Overlaps(excludedNodes));
    }

    [Test]
    public void AttackRange_Archer_Included()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Archer, center);
        center.setOccupyingUnit(attacker);

        Assert.AreEqual((2, 2), attacker.getAttackRangePoints());

        for (int x = 0; x <= 4; x++)
        {
            for (int y = 0; y <= 4; y++)
            {
                if ((x >= 1) && (x <=3))
                {
                    if ((y >= 1) && (y <= 3))
                    {
                        continue;                        
                    }
                }

                Vector3Int includedPos = new Vector3Int(x, y, 0);
                includedNodes.Add(grid[includedPos]);
            }
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.That(includedNodes, Is.EquivalentTo(attackRange));
    }

    [Test]
    public void AttackRange_Archer_Excluded()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Archer, center);
        center.setOccupyingUnit(attacker);

        for (int x = 1; x <= 3; x++)
        {
            for (int y = 1; y <= 3; y++)
            {
                Vector3Int excludedPos = new Vector3Int(x, y, 0);
                excludedNodes.Add(gridProvider.GetNodeFromPosition(excludedPos));
            }
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.IsFalse(attackRange.Overlaps(excludedNodes));
    }

    [Test] 
    public void AttackRange_TerrainVariation_OneSquare()
    {
        Vector3Int desertPos = new Vector3Int(1, 3, 0);
        Vector3Int waterPos = new Vector3Int(1, 1, 0);
        Vector3Int mountainPos = new Vector3Int(3, 1, 0);

        grid[desertPos] = new GridNode(desertPos.x, desertPos.y, desertPos, TerrainType.Desert);
        grid[waterPos] = new GridNode(waterPos.x, waterPos.y, waterPos, TerrainType.Water);
        grid[mountainPos] = new GridNode(mountainPos.x, mountainPos.y, mountainPos, TerrainType.Mountain);

        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, center);
        center.setOccupyingUnit(attacker);

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.IsTrue(attackRange.Contains(grid[desertPos]));
        Assert.IsFalse(attackRange.Contains(grid[waterPos]));
        Assert.IsFalse(attackRange.Contains(grid[mountainPos]));
    }

    [Test] 
    public void AttackRange_TerrainVariation_TwoSquares()
    {
        Vector3Int desertPos = new Vector3Int(0, 4, 0);
        Vector3Int waterPos = new Vector3Int(0, 0, 0);
        Vector3Int mountainPos = new Vector3Int(4, 0, 0);

        grid[desertPos] = new GridNode(desertPos.x, desertPos.y, desertPos, TerrainType.Desert);
        grid[waterPos] = new GridNode(waterPos.x, waterPos.y, waterPos, TerrainType.Water);
        grid[mountainPos] = new GridNode(mountainPos.x, mountainPos.y, mountainPos, TerrainType.Mountain);

        attacker = new Unit(Unit.UnitTypeEnum.Archer, center);
        center.setOccupyingUnit(attacker);

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.IsTrue(attackRange.Contains(grid[desertPos]));
        Assert.IsFalse(attackRange.Contains(grid[waterPos]));
        Assert.IsFalse(attackRange.Contains(grid[mountainPos]));
    }

    [Test]
    public void AttackRange_LineOfSight()
    {
        Vector3Int waterPos = new Vector3Int(1, 1, 0);
        Vector3Int mountainPos = new Vector3Int(3, 1, 0);

        grid[waterPos] = new GridNode(waterPos.x, waterPos.y, waterPos, TerrainType.Water);
        grid[mountainPos] = new GridNode(mountainPos.x, mountainPos.y, mountainPos, TerrainType.Mountain);

        Vector3Int[] excludedMountainPos =
        {
            new Vector3Int(3, 0, 0),
            new Vector3Int(4, 0, 0),
            new Vector3Int(4, 1, 0)
        };

        foreach (Vector3Int pos in excludedMountainPos)
        {
            excludedNodes.Add(grid[pos]);
        }

        Vector3Int[] includedPos =
        {
            // mountain
            new Vector3Int(4, 2, 0),
            new Vector3Int(2, 0, 0),

            // water
            new Vector3Int(1, 0, 0),
            new Vector3Int(0, 0, 0),
            new Vector3Int(0, 1, 0)
        };

        foreach (Vector3Int pos in includedPos)
        {
            includedNodes.Add(grid[pos]);
        }

        attacker = new Unit(Unit.UnitTypeEnum.Archer, center);
        center.setOccupyingUnit(attacker);

        attackRange = attackCalculator.GetAttackableNodes(center);

        foreach (GridNode node in includedNodes)
        {
            Assert.IsTrue(attackRange.Contains(node));
        }
        Assert.IsFalse(attackRange.Overlaps(excludedNodes));
    }

    [Test]
    public void AttackRange_SwordsmanAtCorner()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, corner);
        corner.setOccupyingUnit(attacker);

        Vector3Int[] rangePos =
        {
            new Vector3Int(1, 4, 0),
            new Vector3Int(1, 3, 0),
            new Vector3Int(0, 3, 0)
        };

        foreach (Vector3Int pos in rangePos)
        {
            includedNodes.Add(grid[pos]);
        }

        attackRange = attackCalculator.GetAttackableNodes(corner);

        Assert.That(includedNodes, Is.EquivalentTo(attackRange));
    }

    [Test]
    public void AttackRange_CavalryAtEdge()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Cavalry, edge);
        edge.setOccupyingUnit(attacker);

        Vector3Int[] rangePos =
        {
            new Vector3Int(0, 3, 0),
            new Vector3Int(1, 3, 0),
            new Vector3Int(1, 2, 0),
            new Vector3Int(1, 1, 0),
            new Vector3Int(0, 1, 0)
        };

        foreach (Vector3Int pos in rangePos)
        {
            includedNodes.Add(grid[pos]);
        }

        attackRange = attackCalculator.GetAttackableNodes(edge);

        Assert.That(includedNodes, Is.EquivalentTo(attackRange));
    }

    [Test]
    public void AttackRange_ArcherAtCorner()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Archer, corner);
        corner.setOccupyingUnit(attacker);

        Vector3Int[] rangePos =
        {
            new Vector3Int(2, 4, 0),
            new Vector3Int(2, 3, 0),
            new Vector3Int(2, 2, 0),
            new Vector3Int(1, 2, 0),
            new Vector3Int(0, 2, 0)
        };

        foreach(Vector3Int pos in rangePos)
        {
            includedNodes.Add(grid[pos]);
        }

        attackRange = attackCalculator.GetAttackableNodes(corner);

        Assert.That(includedNodes, Is.EquivalentTo(attackRange));
    }

    [Test]
    public void AttackRange_ArcherOnEdge()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Archer, edge);
        edge.setOccupyingUnit(attacker);

        Vector3Int[] rangePos =
        {
            new Vector3Int(0, 4, 0),
            new Vector3Int(1, 4, 0),
            new Vector3Int(2, 4, 0),
            new Vector3Int(2, 3, 0),
            new Vector3Int(2, 2, 0),
            new Vector3Int(2, 1, 0),
            new Vector3Int(2, 0, 0),
            new Vector3Int(1, 0, 0),
            new Vector3Int(0, 0, 0)
        };

        foreach (Vector3Int pos in rangePos)
        {
            includedNodes.Add(grid[pos]);
        }

        attackRange = attackCalculator.GetAttackableNodes(edge);

        Assert.That(includedNodes, Is.EquivalentTo(attackRange));
    }

    [Test]
    public void AttackRange_NoValidTargets_Swordsman()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Swordsman, center);
        center.setOccupyingUnit(attacker);

        Vector3Int[] mountainPos =
        {
            new Vector3Int(1, 3, 0),
            new Vector3Int(2, 3, 0),
            new Vector3Int(3, 3, 0),
            new Vector3Int(3, 2, 0),
            new Vector3Int(3, 1, 0),
            new Vector3Int(2, 1, 0),
            new Vector3Int(1, 1, 0),
            new Vector3Int(1, 2, 0)
        };

        foreach (Vector3Int pos in mountainPos)
        {
            grid[pos] = new GridNode(pos.x, pos.y, pos, TerrainType.Mountain);
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.IsEmpty(attackRange);
    }

    [Test]
    public void AttackRange_NoValidTargets_Archer()
    {
        attacker = new Unit(Unit.UnitTypeEnum.Archer, center);
        center.setOccupyingUnit(attacker);

        Vector3Int[] mountainPos =
        {
            new Vector3Int(0, 4, 0), new Vector3Int(1, 4, 0), new Vector3Int(2, 4, 0), new Vector3Int(3, 4, 0), new Vector3Int(4, 4, 0),
            new Vector3Int(4, 3, 0), new Vector3Int(4, 2, 0), new Vector3Int(4, 1, 0), new Vector3Int(4, 0, 0),
            new Vector3Int(3, 0, 0), new Vector3Int(2, 0, 0), new Vector3Int(1, 0, 0), new Vector3Int(0, 0, 0),
            new Vector3Int(0, 1, 0), new Vector3Int(0, 2, 0), new Vector3Int(0, 3, 0)
        };

        foreach (Vector3Int pos in mountainPos)
        {
            grid[pos] = new GridNode(pos.x, pos.y, pos, TerrainType.Mountain);
        }

        attackRange = attackCalculator.GetAttackableNodes(center);

        Assert.IsEmpty(attackRange);
    }

    [TearDown]
    public void TearDown()
    {
        
    }
}
