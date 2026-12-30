using UnityEngine;

public class CleaningSimulatorHUD : MonoBehaviour
{
    private GUIStyle titleStyle;
    private GUIStyle infoStyle;
    private GUIStyle centerStyle;

    private void OnGUI()
    {
        if (titleStyle == null)
        {
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            infoStyle = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            centerStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
        }

        GUI.Label(new Rect(20, 18, 400, 35), "CLEANING SIMULATOR  |  PROTOTYPE", titleStyle);
        GUI.Label(new Rect(20, 55, 500, 28), "WASD Move  •  Mouse Look  •  Shift Sprint  •  Space Jump", infoStyle);
        GUI.Label(new Rect(20, 80, 500, 28), "Aim at dirt and HOLD E to clean", infoStyle);

        GUI.Label(new Rect(Screen.width / 2f - 20, Screen.height / 2f - 22, 40, 40), "+", centerStyle);

        float progress = CleaningSimulatorGame.TotalProgress;
        GUI.Box(new Rect(20, Screen.height - 55, 260, 22), "");
        GUI.Box(new Rect(22, Screen.height - 53, 256 * progress, 18), "");
        GUI.Label(new Rect(20, Screen.height - 82, 300, 25),
            "Cleaning progress: " + Mathf.RoundToInt(progress * 100) + "%", infoStyle);

        GUI.Label(new Rect(Screen.width - 190, 20, 170, 28),
            "Patches cleaned: " + CleaningSimulatorGame.CleanedPatches + "/4", infoStyle);
    }
}
