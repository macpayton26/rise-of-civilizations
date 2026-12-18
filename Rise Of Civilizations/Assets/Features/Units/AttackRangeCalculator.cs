using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackRangeCalculator
{
    private GridNode attackerNode;
    private IGridProvider gridProvider;
    private Unit attacker;
    private (int min, int max) attackerRange;

    internal void setGridProvider(GridGenerator gridGenerator)
    {
        this.gridProvider = new GridGeneratorProvider(gridGenerator);
    }

    internal void setGridProvider(IGridProvider gridProvider)
    {
        this.gridProvider = gridProvider;
    }


    public HashSet<GridNode> GetAttackableNodes(GridNode attackerNode)
    {
        this.attackerNode = attackerNode;

        HashSet<GridNode> attackableNodes = new HashSet<GridNode>();

        this.attacker = attackerNode.getOccupyingUnit();
        this.attackerRange = attacker.getAttackRangePoints();

        (int left, int right) offsetX = (attackerNode.X - attackerRange.max, attackerNode.X + attackerRange.max);
        (int down, int up) offsetY = (attackerNode.Y - attackerRange.max, attackerNode.Y + attackerRange.max);

        for (int x = offsetX.left; x <= offsetX.right; x++)
        {
            for(int y = offsetY.down; y <= offsetY.up; y++)
            {
                if ((Math.Abs(attackerNode.X - x) < attackerRange.min) && (Math.Abs(attackerNode.Y - y) < attackerRange.min))
                {
                    continue;
                }

                GridNode targetNode = gridProvider.GetNodeFromPosition(new Vector3Int(x, y, 0));

                if (CanAttack(targetNode))
                {
                    attackableNodes.Add(targetNode);
                }
            }
        }

        return attackableNodes;
    }

    private bool CanAttack(GridNode targetNode)
    {
        if (targetNode == null)
        {
            return false;
        }

        if (!targetNode.isWalkable) 
        {
            return false;
        }

        if ((attackerRange.max > 1) && !LineOfSight(targetNode))
        {
            return false;
        }
        
        return true;
    }

    private bool LineOfSight(GridNode targetNode)
    {
        int xDiff = targetNode.X - attackerNode.X;
        int yDiff = targetNode.Y - attackerNode.Y;

        int xInter = (xDiff / 2) + attackerNode.X;
        int yInter = (yDiff / 2) + attackerNode.Y;

        List<GridNode> intermediateNodes = new List<GridNode>();
        intermediateNodes.Add(gridProvider.GetNodeFromPosition(new Vector3Int(xInter, yInter, 0)));

        if (!(xDiff % 2 == 0))
        {
            int sign = xDiff > 0 ? 1 : -1;

            intermediateNodes.Add(gridProvider.GetNodeFromPosition(new Vector3Int(xInter + sign, yInter, 0)));
        }
        else if (!(yDiff % 2 == 0))
        {
            int sign = yDiff > 0 ? 1 : -1;
            intermediateNodes.Add(gridProvider.GetNodeFromPosition(new Vector3Int(xInter, yInter + sign, 0)));
        }

        foreach (GridNode node in intermediateNodes)
        {
            if (node.getTerrainType() == "Mountain")
            {
                return false;
            }            
        }

        return true;
    }

}
