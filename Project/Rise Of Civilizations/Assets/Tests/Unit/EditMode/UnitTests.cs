using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UnitTests
{
    [Test]
    public void InitializeUnit_AssignsNodeAndOccupiesIt()
    {
        GameObject unitObject = new GameObject("Test Unit");

        Unit unit = unitObject.AddComponent<Unit>();
        unitObject.AddComponent<MoveUnit>();

        GameObject generatorObject = new GameObject("Test GridGenerator");
        GridGenerator gridGenerator = generatorObject.AddComponent<GridGenerator>();

        GridNode node = new GridNode(
            5,
            5,
            new Vector3(5.5f, 4.5f, 0),
            TerrainType.Grass
        );

        unit.initializeUnit(node, gridGenerator);

        Assert.AreSame(node, unit.getCurrentNode());
        Assert.IsTrue(node.getHasUnit());
        Assert.AreSame(unitObject, node.getOccupyingUnit());

        Object.DestroyImmediate(unitObject);
        Object.DestroyImmediate(generatorObject);
    }
}
