using System.Collections.Generic;
using System.Dynamic;
using NUnit.Framework;
using NUnit.Framework.Internal;
using UnityEngine;

public class MovementRangeCalculatorTests_OneMovementPoint
{
    GridNode currentNode;
    MovementRangeCalculator movementCalculator;
    Dictionary<Vector3Int, GridNode> grid;
    TestGridProvider gridProvider;
    List<Vector3Int> excludedNodes;
    Unit occupyingUnit;

    [SetUp]
    public void SetUp()
    {
        grid = new Dictionary<Vector3Int, GridNode>();

        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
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

        Vector3Int currentPosition = new Vector3Int(1, 1, 0);
        excludedNodes = new List<Vector3Int>{currentPosition};
        currentNode = grid[currentPosition];

        movementCalculator = new MovementRangeCalculator();

        gridProvider = new TestGridProvider(grid);
        movementCalculator.setGridProvider(gridProvider);
    }

    [Test]
    public void GetReachableNodes_ZeroMovementPoints()
    {
        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 0);
        Assert.IsEmpty(reachableNodes);
    }

    [Test]
    public void GetReachableNodes_OneMovementPoint_SimpleGrassland()
    {
        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 1);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [Test]
    public void GetReachableNodes_OneMovementPoint_OneNeighborNull()
    {
        Vector3Int nullPosition = new Vector3Int(0, 0, 0);

        grid[nullPosition] = null;
        excludedNodes.Add(nullPosition);

        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 1);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [Test]
    public void GetReachableNodes_OneMovementPoint_OneNeighborUnwalkable()
    {
        // Test-specific setup
        Vector3Int unwalkablePosition = new Vector3Int(1, 0, 0);
        grid[unwalkablePosition].setWalkable(false);
        excludedNodes.Add(unwalkablePosition);

        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 1);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [Test]
    public void GetReachableNodes_OneMovementPoint_OneNeighborOccupied()
    {
        // Test-specific setup
        Vector3Int occupiedPosition = new Vector3Int(0, 1, 0);
        GridNode occupiedNode = grid[occupiedPosition];

        occupyingUnit = new Unit(Unit.UnitTypeEnum.Swordsman, occupiedNode);
        occupiedNode.setOccupyingUnit(occupyingUnit);
        excludedNodes.Add(occupiedPosition);

        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 1);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [Test]
    public void GetReachableNodes_OneMovementPoint_OneNeighborCostsTwo()
    {
        Vector3Int desertPosition = new Vector3Int(2, 0, 0);
        grid[desertPosition] = new GridNode(
            desertPosition.x, 
            desertPosition.y, 
            new Vector3(desertPosition.x, desertPosition.y, 0), 
            TerrainType.Desert
        );
        excludedNodes.Add(desertPosition);

        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 1);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);

        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [TearDown]
    public void TearDown()
    {
    }

    private HashSet<GridNode> GetExpectedReachableNodes_Excluding(List<Vector3Int> excludedNodes)
    {
        HashSet<GridNode> expectedReachableNodes = new HashSet<GridNode>();

        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);

                if (excludedNodes.Contains(position))
                {
                    continue;
                }

                expectedReachableNodes.Add(grid[position]);
            }
        }

        return expectedReachableNodes;
    }
}

public class MovementRangeCalculatorTests_TwoMovementPoints
{
    Vector3Int currentPosition;
    GridNode currentNode;
    MovementRangeCalculator movementCalculator;
    Dictionary<Vector3Int, GridNode> grid;
    TestGridProvider gridProvider;
    List<Vector3Int> excludedNodes;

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

        currentPosition = new Vector3Int(2, 2, 0);
        excludedNodes = new List<Vector3Int>{currentPosition};
        currentNode = grid[currentPosition];

        movementCalculator = new MovementRangeCalculator();

        gridProvider = new TestGridProvider(grid);
        movementCalculator.setGridProvider(gridProvider);
    }

    [Test]
    public void GetReachableNodes_TwoMovementPoints_SimpleGrassland()
    {
        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 2);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [Test]
    public void GetReachableNodes_TwoMovementPoints_MixedTerrain()
    {
        // desert updates
        Vector3Int[] desertPositions = 
        {
            new Vector3Int(1, 3, 0), 
            new Vector3Int(3, 1, 0)
        };
        foreach (Vector3Int desert in desertPositions)
        {
            grid[desert] = new GridNode(
                desert.x, 
                desert.y,
                desert,
                TerrainType.Desert
            );
        }

        // mountain updates
        Vector3Int mountainPosition = new Vector3Int(1, 1, 0);
        grid[mountainPosition] = new GridNode(
            mountainPosition.x,
            mountainPosition.y,
            mountainPosition,
            TerrainType.Mountain
        );
        excludedNodes.Add(mountainPosition);

        // water updates
        Vector3Int waterPosition = new Vector3Int(3, 3, 0);
        grid[waterPosition] = new GridNode(
            waterPosition.x,
            waterPosition.y,
            waterPosition,
            TerrainType.Water
        );
        excludedNodes.Add(waterPosition);

        // corner updates
        Vector3Int[] cornerPositions =
        {
            new Vector3Int(0, 0, 0), // bottom left
            new Vector3Int(4, 0, 0), // bottom right
            new Vector3Int(0, 4, 0), // top left
            new Vector3Int(4, 4, 0) // top right 
        };
        foreach (Vector3Int corner in cornerPositions)
        {
            excludedNodes.Add(corner);
        }

        // tests
        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 2);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [TearDown]
    public void TearDown()
    {
        
    }

    private HashSet<GridNode> GetExpectedReachableNodes_Excluding(List<Vector3Int> excludedNodes)
    {
        HashSet<GridNode> expectedReachableNodes = new HashSet<GridNode>();

        for (int x = 0; x < 5; x++)
        {
            for (int y = 0; y < 5; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);

                if (excludedNodes.Contains(position))
                {
                    continue;
                }

                expectedReachableNodes.Add(grid[position]);
            }
        }

        return expectedReachableNodes;
    }
}

[TestFixture]
public class MovementRangeCalculator_FourMovementPoints
{
    Vector3Int currentPosition;
    GridNode currentNode;
    MovementRangeCalculator movementCalculator;
    Dictionary<Vector3Int, GridNode> grid;
    TestGridProvider gridProvider;
    List<Vector3Int> excludedNodes;

    [SetUp]
    public void SetUp()
    {
        grid = new Dictionary<Vector3Int, GridNode>();

        for (int x = 0; x < 9; x++)
        {
            for (int y = 0; y < 9; y++)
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

        currentPosition = new Vector3Int(4, 4, 0);
        excludedNodes = new List<Vector3Int>{currentPosition};
        currentNode = grid[currentPosition];

        movementCalculator = new MovementRangeCalculator();

        gridProvider = new TestGridProvider(grid);
        movementCalculator.setGridProvider(gridProvider);
    }

    [Test]
    public void GetReachableNodes_FourMovementPoints_SimpleGrassland()
    {
        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 4);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [Test]
    public void GetReachableNodes_FourMovementPoints_MovementBudgetExceeded()
    {
        int movementPoints = 3;

        for(int x = 0; x < 9; x++)
        {
            excludedNodes.Add(new Vector3Int(x, 0, 0));
            excludedNodes.Add(new Vector3Int(x, 8, 0));
        }

        for (int y = 1; y < 8; y++)
        {
            excludedNodes.Add(new Vector3Int(0, y, 0));
            excludedNodes.Add(new Vector3Int(8, y, 0));
        }

        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, movementPoints);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [Test]
    public void GetReachableNodes_FourMovementPoints_MixedTerrain()
    {
        Vector3Int[] mountainPositions = 
        {
            new Vector3Int(3, 3, 0),
            new Vector3Int(6, 3, 0),
            new Vector3Int(3, 6, 0),
            new Vector3Int(6, 6, 0)
        };
        foreach(Vector3Int pos in mountainPositions)
        {
            grid[pos] = new GridNode(pos.x, pos.y, pos, TerrainType.Mountain);
            excludedNodes.Add(pos);
        }

        Vector3Int[] waterPositions =
        {
            new Vector3Int(2, 2, 0),
            new Vector3Int(5, 2, 0),
            new Vector3Int(2, 5, 0),
            new Vector3Int(5, 5, 0)
        };
        foreach(Vector3Int pos in waterPositions)
        {
            grid[pos] = new GridNode(pos.x, pos.y, pos, TerrainType.Water);
            excludedNodes.Add(pos);
        }

        Vector3Int[] desertPositions =
        {
            new Vector3Int(3, 1, 0), new Vector3Int(5, 1, 0),
            new Vector3Int(3, 2, 0), new Vector3Int(6, 2, 0),
            new Vector3Int(1, 3, 0), new Vector3Int(2, 3, 0), new Vector3Int(5, 3, 0), new Vector3Int(7, 3, 0),
            new Vector3Int(1, 5, 0), new Vector3Int(3, 5, 0), new Vector3Int(6, 5, 0), new Vector3Int(7, 5, 0),
            new Vector3Int(2, 6, 0), new Vector3Int(5, 6, 0),
            new Vector3Int(3, 7, 0), new Vector3Int(5, 7, 0)
        };
        foreach(Vector3Int pos in desertPositions)
        {
            grid[pos] = new GridNode(pos.x, pos.y, pos, TerrainType.Desert);
        }

        Vector3Int[] additionalUnreachablePositions =
        {
            new Vector3Int(0, 0, 0), new Vector3Int(1, 0, 0), new Vector3Int(2, 0, 0), new Vector3Int(6, 0, 0), new Vector3Int(7, 0, 0), new Vector3Int(8, 0, 0),
            new Vector3Int(0, 1, 0), new Vector3Int(1, 1, 0), new Vector3Int(6, 1, 0), new Vector3Int(7, 1, 0), new Vector3Int(8, 1, 0),
            new Vector3Int(0, 2, 0), new Vector3Int(7, 2, 0), new Vector3Int(8, 2, 0),
            new Vector3Int(0, 6, 0), new Vector3Int(1, 6, 0), new Vector3Int(8, 6, 0),
            new Vector3Int(0, 7, 0), new Vector3Int(1, 7, 0), new Vector3Int(2, 7, 0), new Vector3Int(7, 7, 0), new Vector3Int(8, 7, 0),
            new Vector3Int(0, 8, 0), new Vector3Int(1, 8, 0), new Vector3Int(2, 8, 0), new Vector3Int(6, 8, 0), new Vector3Int(7, 8, 0), new Vector3Int(8, 8, 0)
        };
        foreach (Vector3Int pos in additionalUnreachablePositions)
        {
            excludedNodes.Add(pos);
        }

        HashSet<GridNode> reachableNodes = movementCalculator.GetReachableNodes(currentNode, 4);
        HashSet<GridNode> expectedReachableNodes = GetExpectedReachableNodes_Excluding(excludedNodes);
        Assert.IsTrue(expectedReachableNodes.SetEquals(reachableNodes));
    }

    [TearDown]
    public void TearDown()
    {
        
    }

    private HashSet<GridNode> GetExpectedReachableNodes_Excluding(List<Vector3Int> excludedNodes)
    {
        HashSet<GridNode> expectedReachableNodes = new HashSet<GridNode>();

        for (int x = 0; x < 9; x++)
        {
            for (int y = 0; y < 9; y++)
            {
                Vector3Int position = new Vector3Int(x, y, 0);

                if (excludedNodes.Contains(position))
                {
                    continue;
                }

                expectedReachableNodes.Add(grid[position]);
            }
        }

        return expectedReachableNodes;
    }    
}

internal class TestGridProvider : IGridProvider
{
    private Dictionary<Vector3Int, GridNode> nodes;

    public TestGridProvider(Dictionary<Vector3Int, GridNode> nodes) {
        this.nodes = nodes;
    }

    public GridNode GetNodeFromPosition(Vector3Int position)
    {
        if (nodes.TryGetValue(position, out GridNode node))
        {
            return node;
        }

        return null;
    }
}
