using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class MovementRangeCalculatorTests
{
    [SetUp]
    public void SetUp()
    {
        
    }

    [Test]
    public void STUB_GetReachableNodes_ZeroMovementPoints()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_GetReachableNodes_OneMovementPoint_SimpleGrassland()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_GetReachableNodes_OneMovementPoint_OneNeighborNull()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_GetReachableNodes_OneMovementPoint_OneNeighborUnwalkable()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_GetReachableNodes_OneMovementPoint_OneNeighborOccupied()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_GetReachableNodes_OneMovementPoint_OneNeighborCostsTwo()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_GetReachableNodes_TwoMovementPoints_SimpleGrassland()
    {
        Assert.IsTrue(true);
    }

    [Test]
    public void STUB_GetReachableNodes_TwoMovementPoints_MixedTerrain()
    {
        Assert.IsTrue(true);
    }

    [TearDown]
    public void TearDown()
    {
        
    }

    private class TestGridProvider : IGridProvider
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
}

