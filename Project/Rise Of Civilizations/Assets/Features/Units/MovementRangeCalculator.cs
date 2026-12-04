using System.Collections.Generic;
using UnityEngine;

public class MovementRangeCalculator
{
    private GameObject unitObject;
    private Unit unit;
    private MoveUnit moveUnit;
    private IGridProvider gridProvider;
    private Dictionary<GridNode, int> cheapestCostToNode;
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
        cameFrom = new Dictionary<GridNode, GridNode>();

        while (nodesStillToExplore.Count > 0)
        {
            GridNode cheapestNode = nodesStillToExplore[0];

            foreach (GridNode node in nodesStillToExplore)
            {
                if (cheapestCostToNode[node] < cheapestCostToNode[cheapestNode])
                {
                    cheapestNode = node;
                }
            }
            nodesStillToExplore.Remove(cheapestNode);
            int currentCost = cheapestCostToNode[cheapestNode];

            IEnumerable<GridNode> neighbors = GetNeighbors(cheapestNode);

            foreach (GridNode neighbor in neighbors)
            {
                if (!MoveUnit.CanMove(neighbor)) { continue; }

                int newCost = currentCost + neighbor.movementCost;
                if (newCost > availableMovementPoints) { continue; }

                if (!cheapestCostToNode.ContainsKey(neighbor))
                {
                    cheapestCostToNode.Add(neighbor, newCost);
                    cameFrom[neighbor] = cheapestNode;
                    nodesStillToExplore.Add(neighbor);
                    reachableNodes.Add(neighbor);
                }
                else if (newCost < cheapestCostToNode[neighbor])
                {
                    cheapestCostToNode[neighbor] = newCost;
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

        for (int x = -1; x <= 1; x++)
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