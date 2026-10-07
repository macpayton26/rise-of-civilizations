using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic; // Required for Unity 6 New Input System


public class MovementRangeHighlightController : MonoBehaviour
{
    [SerializeField] private GameObject movementHighlightPrefab;
    private List<GameObject> activeHighlights = new List<GameObject>();

    // Does this need anything about the unit? It really just needs to know what nodes to highlight; we've already calculated it.

    // Piping: TileSelectionManager passes reachableNodes; MovementRangeHighlightController just takes those nodes and the current map and highlights them.

    internal void ShowHighlight(HashSet<GridNode> reachableNodes)
    {
        ClearHighlight();

        foreach (GridNode node in reachableNodes)
        {
            GameObject highlight = Instantiate(
                movementHighlightPrefab,
                node.WorldPosition,
                Quaternion.identity
            );

            activeHighlights.Add(highlight);
        }
    }

    internal void ClearHighlight()
    {
        foreach (GameObject highlight in activeHighlights)
        {
            Destroy(highlight);
        }

        activeHighlights.Clear();
    }
}