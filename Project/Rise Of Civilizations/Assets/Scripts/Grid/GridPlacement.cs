using System;
using UnityEngine;

public class GridPlacement : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private Unit unitPrefab;

    public void PlaceInitialUnits()
    {
        PlaceUnit(unitPrefab, 2, 4);
    }

    internal void PlaceUnit(Unit unitPrefab, int x, int y)
    {
        GridNode placementNode = getPlacementNode(x, y);

        if (placementNode == null)
        {
            Debug.LogError($"Cannot place unit at ({x}, {y}): GridNode does not exist.");
            return;
        }

        if (!placementNode.isWalkable)
        {
            Debug.LogError($"Cannot place unit at ({x}, {y}): GridNode is not walkable.");
            return;
        }

        if (placementNode.hasUnit)
        {
            Debug.LogError($"Cannot place unit at ({x}, {y}): GridNode is occupied by another unit.");
            return;
        }

        Unit newUnit = Instantiate(
            unitPrefab,
            placementNode.WorldPosition,
            Quaternion.identity
        );

        newUnit.initializeUnit(placementNode, gridGenerator);
    }

    private GridNode getPlacementNode(int x, int y)
    {
        Vector3Int placementCell = new Vector3Int(x, y, 0);
        GridNode placementNode = gridGenerator.GetNodeFromPosition(placementCell);
        
        return placementNode;
    }

}
