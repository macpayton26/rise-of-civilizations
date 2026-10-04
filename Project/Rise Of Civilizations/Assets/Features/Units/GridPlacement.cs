using UnityEngine;

public class GridPlacement : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private Unit unitPrefab;

    internal void setGridGenerator(GridGenerator generator)
    {
        this.gridGenerator = generator;
    }

    public void PlaceInitialUnits()
    {
        PlaceUnit(unitPrefab, 2, 4);
    }

    internal bool PlaceUnit(Unit unitPrefab, int x, int y)
    {
        GridNode placementNode = getPlacementNode(x, y);
        return PlaceUnit(unitPrefab, placementNode);
    }

    internal bool PlaceUnit(Unit unitPrefab, GridNode placementNode)
    {
        if (placementNode == null)
        {
            Debug.LogError($"Cannot place unit: GridNode does not exist.");
            return false;
        }

        if (!placementNode.isWalkable)
        {
            Debug.LogError($"Cannot place unit at ({placementNode.X}, {placementNode.Y}): GridNode is not walkable.");
            return false;
        }

        if (placementNode.isOccupied)
        {
            Debug.LogError($"Cannot place unit at ({placementNode.X}, {placementNode.Y}): GridNode is occupied by another unit.");
            return false;
        }

        Unit newUnit = Instantiate(
            unitPrefab,
            placementNode.WorldPosition,
            Quaternion.identity
        );

        newUnit.initializeUnit(placementNode, gridGenerator);

        return true;
    }

    private GridNode getPlacementNode(int x, int y)
    {
        Vector3Int placementCell = new Vector3Int(x, y, 0);
        GridNode placementNode = gridGenerator.GetNodeFromPosition(placementCell);
        
        return placementNode;
    }

}
