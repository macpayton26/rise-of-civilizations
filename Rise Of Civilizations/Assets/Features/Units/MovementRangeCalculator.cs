using System.Collections.Generic;
using UnityEngine;

public class MovementRangeCalculator
{
    private const float DiagonalTieBreakCost = 1.41421356f;

    private static readonly Vector2Int[] NeighborOffsets =
    {
        // Cardinal (straight) directions first
        new Vector2Int(0, 1),
        new Vector2Int(1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0),
        // Diagonal directions second
        new Vector2Int(1, 1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(-1, -1)
    };

    private GameObject unitObject;
    private Unit unit;
    private MoveUnit moveUnit;
    private IGridProvider gridProvider;
    private Dictionary<GridNode, int> cheapestCostToNode;
    private Dictionary<GridNode, float> tieBreakDistanceToNode;
    private Dictionary<GridNode, GridNode> cameFrom;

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
        List<GridNode> nodesStillToExplore = new List<GridNode> { currentNode };
        cheapestCostToNode = new Dictionary<GridNode, int> { { currentNode, 0 } };
        tieBreakDistanceToNode = new Dictionary<GridNode, float> { { currentNode, 0f } };
        cameFrom = new Dictionary<GridNode, GridNode>();

        while (nodesStillToExplore.Count > 0)
        {
            GridNode cheapestNode = nodesStillToExplore[0];

            foreach (GridNode node in nodesStillToExplore)
            {
                int nodeCost = cheapestCostToNode[node];
                int bestCost = cheapestCostToNode[cheapestNode];

                if (nodeCost < bestCost ||
                    (nodeCost == bestCost && tieBreakDistanceToNode[node] < tieBreakDistanceToNode[cheapestNode]))
                {
                    cheapestNode = node;
                }
            }
            nodesStillToExplore.Remove(cheapestNode);
            int currentCost = cheapestCostToNode[cheapestNode];
            float currentTieBreak = tieBreakDistanceToNode[cheapestNode];

            IEnumerable<GridNode> neighbors = GetNeighbors(cheapestNode);

            foreach (GridNode neighbor in neighbors)
            {
                if (!MoveUnit.CanMove(neighbor)) { continue; }

                int newCost = currentCost + neighbor.movementCost;
                if (newCost > availableMovementPoints) { continue; }

                bool isDiagonal = neighbor.X != cheapestNode.X && neighbor.Y != cheapestNode.Y;
                float newTieBreak = currentTieBreak + (isDiagonal ? DiagonalTieBreakCost : 1f);

                if (!cheapestCostToNode.ContainsKey(neighbor))
                {
                    cheapestCostToNode.Add(neighbor, newCost);
                    tieBreakDistanceToNode.Add(neighbor, newTieBreak);
                    cameFrom[neighbor] = cheapestNode;
                    nodesStillToExplore.Add(neighbor);
                    reachableNodes.Add(neighbor);
                }
                else if (newCost < cheapestCostToNode[neighbor] ||
                         (newCost == cheapestCostToNode[neighbor] && newTieBreak < tieBreakDistanceToNode[neighbor] - 0.0001f))
                {
                    cheapestCostToNode[neighbor] = newCost;
                    tieBreakDistanceToNode[neighbor] = newTieBreak;
                    cameFrom[neighbor] = cheapestNode;

                    if (!nodesStillToExplore.Contains(neighbor))
                    {
                        nodesStillToExplore.Add(neighbor);
                    }
                }
            }
        }

        return reachableNodes;
    }

    internal IEnumerable<GridNode> GetNeighbors(GridNode node)
    {
        List<GridNode> neighbors = new List<GridNode>();

        foreach (Vector2Int offset in NeighborOffsets)
        {
            int neighborX = node.X + offset.x;
            int neighborY = node.Y + offset.y;

            GridNode neighborNode = gridProvider.GetNodeFromPosition(new Vector3Int(neighborX, neighborY, 0));

            if (neighborNode == null)
            {
                continue;
            }

            neighbors.Add(neighborNode);
        }
        return neighbors;
    }

    internal int GetMovementCostToNode(GridNode node)
    {
        return cheapestCostToNode[node];
    }

    internal List<GridNode> GetPathToNode(GridNode destination)
    {
        if (destination == null || cameFrom == null || !cameFrom.ContainsKey(destination))
        {
            return null;
        }

        List<GridNode> path = new List<GridNode>();
        GridNode current = destination;

        while (current != null && cameFrom.TryGetValue(current, out GridNode previous))
        {
            path.Add(current);
            current = previous;
        }

        path.Reverse();
        return path;
    }
}