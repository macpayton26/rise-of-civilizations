using System.Collections.Generic;
using UnityEngine;

public class MovementRangeCalculator
{
    private GameObject unitObject;
    private Unit unit;
    private MoveUnit moveUnit;
    private IGridProvider gridProvider;

    internal void setGridProvider(GridGenerator gridGenerator)
    {
        this.gridProvider = new GridGeneratorProvider(gridGenerator);
    }

    internal void setGridProvider(IGridProvider gridProvider)
    {
        this.gridProvider = gridProvider;
    }

    public HashSet<GridNode> GetReachableNodes(GridNode currentNode, int availableMovementPoints)
    {
        HashSet<GridNode> reachableNodes = new HashSet<GridNode>();

        // if availableMovementPoints > 0
        //      get neighbors
        //      iterate through: for each neighbor,
        //          if moveUnit.canMove, 
        //              decrease availableMovementPoints
        //              reachableNodes.add(GetReachableNodes(neighbor, availableMovementPoints))

        return reachableNodes;
    }

    internal IEnumerable<GridNode> GetNeighbors(GridNode node)
    {
        List<GridNode> neighbors = new List<GridNode>();

        for(int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                {
                    continue; // don't need to add original node
                }

                int neighborX = node.X + x;
                int neighborY = node.Y + y;

                GridNode neighborNode = gridProvider.GetNodeFromPosition(new Vector3Int(neighborX, neighborY, 0));

                if (neighborNode == null)
                {
                    continue;
                }

                neighbors.Add(neighborNode);
            }
        }
        return neighbors;
    }
}