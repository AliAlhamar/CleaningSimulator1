using UnityEngine;

public class CleaningSimulatorGame : MonoBehaviour
{
    public static float TotalProgress { get; private set; }
    public static int CleanedPatches { get; private set; }

    private void Awake()
    {
        TotalProgress = 0;
        CleanedPatches = 0;
    }

    public static void RegisterCleaning(float amount)
    {
        TotalProgress = Mathf.Clamp(TotalProgress + amount / 400f, 0, 1);
    }

    private void Update()
    {
        var patches = FindObjectsOfType<CleaningSimulatorDirt>();
        int remaining = 0;
        foreach (var patch in patches)
            if (patch != null && !patch.IsClean) remaining++;
        CleanedPatches = 4 - remaining;
    }
}
