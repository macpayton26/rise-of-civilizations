using UnityEngine;

public class GridPlacement : MonoBehaviour
{
    [SerializeField] private GridGenerator gridGenerator;
    [SerializeField] private GameObject swordsmanPrefab;
    [SerializeField] private GameObject archerPrefab;
    [SerializeField] private GameObject cavalryPrefab;

    internal void setGridGenerator(GridGenerator generator)
    {
        this.gridGenerator = generator;
    }

    public void PlaceInitialUnits()
    {
        PlaceUnit(Unit.UnitTypeEnum.Swordsman, 2, 4);
        PlaceUnit(Unit.UnitTypeEnum.Cavalry, 5, 5);
        PlaceUnit(Unit.UnitTypeEnum.Archer, 11, 10);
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

        Unit newUnit = new Unit(newUnitType, placementNode);
        GameObject unitPrefab = getPrefabForUnitType(newUnitType);

        if (unitPrefab == null)
        {
            Debug.LogError($"No prefab exists for unit type: {newUnitType}");
            return false;
        }

        GameObject unitObject = Instantiate(
            unitPrefab,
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

    internal void setUnitPrefab(Unit.UnitTypeEnum unitType, GameObject prefab)
    {
        switch(unitType)
        {
            case Unit.UnitTypeEnum.Swordsman:
                swordsmanPrefab = prefab;
                break;
            case Unit.UnitTypeEnum.Archer:
                archerPrefab = prefab;
                break;
            case Unit.UnitTypeEnum.Cavalry:
                cavalryPrefab = prefab;
                break;
        }
    }

    private GameObject getPrefabForUnitType(Unit.UnitTypeEnum unitType)
    {
        switch (unitType)
        {
            case Unit.UnitTypeEnum.Swordsman: return swordsmanPrefab;
            case Unit.UnitTypeEnum.Archer: return archerPrefab;
            case Unit.UnitTypeEnum.Cavalry: return cavalryPrefab;
            default:
                Debug.LogError($"Unknown unit type: {unitType}");
                return null;
        }
    }
}
