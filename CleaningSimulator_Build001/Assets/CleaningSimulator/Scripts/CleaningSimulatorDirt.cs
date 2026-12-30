using UnityEngine;

public class CleaningSimulatorDirt : MonoBehaviour
{
    [SerializeField] private float dirtAmount = 100f;
    private Renderer cachedRenderer;
    private Color originalColor;

    public float DirtAmount => dirtAmount;
    public bool IsClean => dirtAmount <= 0f;

    private void Awake()
    {
        cachedRenderer = GetComponent<Renderer>();
        if (cachedRenderer != null) originalColor = cachedRenderer.material.color;
    }

    public void SetInitialDirt(float amount) => dirtAmount = Mathf.Clamp(amount, 0, 100);

    public void Clean(float amount)
    {
        if (IsClean) return;
        dirtAmount = Mathf.Max(0, dirtAmount - amount);
        if (cachedRenderer != null)
        {
            float remaining = dirtAmount / 100f;
            cachedRenderer.material.color = Color.Lerp(new Color(0.72f, 0.70f, 0.63f), originalColor, remaining);
        }
        if (IsClean) gameObject.SetActive(false);
        CleaningSimulatorGame.RegisterCleaning(amount);
    }
}
