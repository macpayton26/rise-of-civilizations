using UnityEngine;

public class UnitPlacement : MonoBehaviour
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
        // Player 1
        PlaceUnit(Unit.UnitTypeEnum.Swordsman, 2, 4, 1);
        PlaceUnit(Unit.UnitTypeEnum.Cavalry, 3, 5, 1);
        PlaceUnit(Unit.UnitTypeEnum.Archer, 4, 7, 1);

        // Player 2
        PlaceUnit(Unit.UnitTypeEnum.Swordsman, 11, 14, 2);
        PlaceUnit(Unit.UnitTypeEnum.Cavalry, 13, 12, 2);
        PlaceUnit(Unit.UnitTypeEnum.Archer, 15, 15, 2);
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

        if (placementNode.isUnitPresent)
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

    internal bool PlaceUnit(Unit.UnitTypeEnum newUnitType, GridNode placementNode, int playerID)
    {
        bool wasPlaced = PlaceUnit(newUnitType, placementNode);

        if(!wasPlaced) {return false;}

        Unit placedUnit = placementNode.getOccupyingUnit();

        if (placedUnit != null) 
        {
            placedUnit.setOwnerId(playerID);
            PlayerManager.GetPlayerByID(playerID)?.RegisterUnit(placedUnit);

            UnitOwnerIndicator indicator = placedUnit.getMoveUnit().GetComponentInChildren<UnitOwnerIndicator>(true);

            if (indicator != null)
            {
                indicator.SetOnwer(playerID);
                indicator.BindUnit(placedUnit);
            }
            else
            {
                Debug.LogWarning($"Unit prefab is missing an owner indicator: {newUnitType}");
            }
        }

        return true;
    }

    internal bool PlaceUnit(Unit.UnitTypeEnum newUnitType, int x, int y, int playerID)
    {
        GridNode placementNode = getPlacementNode(x, y);
        return PlaceUnit(newUnitType, placementNode, playerID);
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

    internal static void RemoveUnit(Unit unit)
    {
        GridNode currentNode = unit.getCurrentNode();
        MoveUnit moveUnit = unit.getMoveUnit();

        if (currentNode == null)
        {
            Debug.LogError("Error: Unit does not belong to a node.");
            return;
        }
        if (moveUnit == null)
        {
            Debug.LogError("Error: Unit does not have a MoveUnit component.");
            return;
        }
        if (!Object.ReferenceEquals(unit, currentNode.getOccupyingUnit()))
        {
            Debug.LogError("Error: Node contains a different unit.");
            return;
        }

        PlayerManager.GetPlayerByID(unit.getOwnerId())?.UnregisterUnit(unit);

        currentNode.setOccupyingUnit(null);
        unit.setCurrentNode(null);
        unit.setMoveUnit(null);

        // if/else needed for testing
        if (Application.isPlaying)
        {
            Object.Destroy(moveUnit.gameObject);
        }
        else
        {
            Object.DestroyImmediate(moveUnit.gameObject);
        }
    }
}
