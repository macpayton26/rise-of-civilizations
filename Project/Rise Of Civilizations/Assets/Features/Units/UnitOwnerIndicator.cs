using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class UnitOwnerIndicator : MonoBehaviour
{
    [SerializeField] private Color player1Color = Color.blue;
    [SerializeField] private Color player2Color = Color.red;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetOnwer(int playerId)
    {
        switch (playerId)
        {
            case 1:
                spriteRenderer.color = player1Color;
                break;
            case 2:
                spriteRenderer.color = player2Color;
                break;
            default:
                Debug.LogError($"Unknown player ID: {playerId}");
                break;
        }
    }
}
