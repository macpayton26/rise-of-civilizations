using UnityEngine;

public class UnitHealthBar : MonoBehaviour
{
    [SerializeField] private Transform healthFill;

    private float fullWidth;
    private Vector3 originalPosition;

    private void Awake()
    {
        fullWidth = healthFill.localScale.x;
        originalPosition = healthFill.localPosition;
    }

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        if (maxHealth <= 0) return;

        float healthPercent = Mathf.Clamp01(
            (float)currentHealth / maxHealth
        );

        Vector3 newScale = healthFill.localScale;
        newScale.x = fullWidth * healthPercent;
        healthFill.localScale = newScale;

        // Keep the left edge stationary as the bar shrinks.
        Vector3 newPosition = originalPosition;
        newPosition.x -= (fullWidth - newScale.x) / 2f;
        healthFill.localPosition = newPosition;
    }
}