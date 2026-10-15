using UnityEngine;

public class GridPlacement : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private GameObject unitPrefab;

    internal void setGridGenerator(GridGenerator generator)
    {
        this.gridGenerator = generator;
    }

    public void PlaceInitialUnits()
    {
        PlaceUnit(Unit.UnitTypeEnum.Swordsman, 2, 4);
    }

    internal bool PlaceUnit(Unit.UnitTypeEnum newUnitType, int x, int y)
    {
        GridNode placementNode = getPlacementNode(x, y);
        return PlaceUnit(newUnitType, placementNode);
    }

    internal bool PlaceUnit(Unit.UnitTypeEnum newUnitType, GridNode placementNode)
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

        /* Unit newUnit = Instantiate(
            unitPrefab,
            placementNode.WorldPosition,
            Quaternion.identity
        ); */

        //this.newUnit = newUnit;
        Unit newUnit = new Unit(newUnitType, placementNode);

        //newUnit.initializeUnit(placementNode, gridGenerator);
        GameObject unitObject = Instantiate(
            this.unitPrefab,
            placementNode.WorldPosition,
            Quaternion.identity
        );

        MoveUnit moveUnit = unitObject.GetComponent<MoveUnit>();
        moveUnit.setUnit(newUnit);
        newUnit.setMoveUnit(moveUnit);

        placementNode.setOccupyingUnit(newUnit);
        moveUnit.setGridGenerator(gridGenerator);

        return true;
    }

    private GridNode getPlacementNode(int x, int y)
    {
        Vector3Int placementCell = new Vector3Int(x, y, 0);
        GridNode placementNode = gridGenerator.GetNodeFromPosition(placementCell);
        
        return placementNode;
    }

}
