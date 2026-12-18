using UnityEngine;

public class GridGeneratorProvider : IGridProvider
{
    private GridGenerator gridGenerator;

    public GridGeneratorProvider(GridGenerator gridGenerator)
    {
        this.gridGenerator = gridGenerator;
    }

    public GridNode GetNodeFromPosition(Vector3Int position)
    {
        return gridGenerator.GetNodeFromPosition(position);
    }
}