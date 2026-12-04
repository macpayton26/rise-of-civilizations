using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class UnitOwnerIndicator : MonoBehaviour
{
    [Header("Fallback Colors (used if PlayerManager has no entry)")]
    [SerializeField] private Color player1Color = Color.blue;
    [SerializeField] private Color player2Color = Color.red;

    [Header("Exhaustion Visuals")]
    [SerializeField] private SpriteRenderer unitSpriteRenderer;
    [SerializeField] private Color readyUnitTint = Color.white;
    [SerializeField] private Color exhaustedUnitTint = new Color(0.55f, 0.55f, 0.55f, 0.9f);
    [SerializeField, Range(0.1f, 1f)] private float exhaustedIndicatorAlpha = 0.45f;

    private SpriteRenderer spriteRenderer;
    private Color baseOwnerColor = Color.white;
    private Unit boundUnit;
    private GridGenerator gridGenerator;

    private void Awake()
    {
        EnsureRenderers();
    }

    private void EnsureRenderers()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (unitSpriteRenderer == null && transform.parent != null)
            unitSpriteRenderer = transform.parent.GetComponent<SpriteRenderer>();

        // Never let the unit tint overwrite the indicator's own SpriteRenderer
        if (unitSpriteRenderer == spriteRenderer)
            unitSpriteRenderer = null;

        if (gridGenerator == null)
            gridGenerator = FindAnyObjectByType<GridGenerator>();
    }

    public void SetOnwer(int playerId)
    {
        EnsureRenderers();

        Player owner = PlayerManager.GetPlayerByID(playerId);
        if (owner != null)
        {
            baseOwnerColor = owner.GetPlayerColor();
        }
        else
        {
            baseOwnerColor = playerId switch
            {
                1 => player1Color,
                2 => player2Color,
                _ => Color.white
            };
        }

        ApplyColors(boundUnit == null || boundUnit.CanAct);
    }

    public void BindUnit(Unit unit)
    {
        EnsureRenderers();

        if (boundUnit != null)
            boundUnit.ActionStateChanged -= UpdateActionVisuals;

        boundUnit = unit;

        if (boundUnit != null)
        {
            boundUnit.ActionStateChanged += UpdateActionVisuals;
            UpdateActionVisuals(boundUnit);
        }
    }

    private void UpdateActionVisuals(Unit unit)
    {
        if (unit == null)
        {
            ApplyColors(true);
            return;
        }

        bool hasMovesLeft = unit.getActiveMovementPoints() > 0;
        bool canStillAttackSomething = unit.CanAttack && unit.HasValidTargetInRange(gridGenerator);
        bool showAsReady = unit.isAlive && (hasMovesLeft || canStillAttackSomething);

        ApplyColors(showAsReady);
    }

    private void ApplyColors(bool canAct)
    {
        EnsureRenderers();

        if (unitSpriteRenderer != null)
            unitSpriteRenderer.color = canAct ? readyUnitTint : exhaustedUnitTint;

        if (spriteRenderer != null)
        {
            Color c = baseOwnerColor;
            c.a = canAct ? 1f : exhaustedIndicatorAlpha;
            spriteRenderer.color = c;
        }
    }

    private void OnDestroy()
    {
        if (boundUnit != null)
            boundUnit.ActionStateChanged -= UpdateActionVisuals;
    }
}