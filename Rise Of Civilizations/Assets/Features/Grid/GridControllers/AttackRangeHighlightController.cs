using System.Collections.Generic;
using UnityEngine;

public class AttackRangeHighlightController : MonoBehaviour
{
    [SerializeField] private GameObject attackRangeHighlightPrefab;
    private List<GameObject> activeHighlights = new List<GameObject>();

    internal void ShowHighlight(HashSet<GridNode> attackableNodes)
    {
        ClearHighlight();

        foreach (GridNode node in attackableNodes)
        {
            GameObject highlight = Instantiate(
                attackRangeHighlightPrefab,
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
