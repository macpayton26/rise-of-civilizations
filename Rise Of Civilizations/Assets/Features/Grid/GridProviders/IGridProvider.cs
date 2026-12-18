using UnityEngine;

public interface IGridProvider
{
    GridNode GetNodeFromPosition(Vector3Int position);
}