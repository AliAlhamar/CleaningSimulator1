using UnityEngine;

public class CleaningSimulatorBootstrap : MonoBehaviour
{
    [SerializeField] private bool buildOnStart = true;

    private void Start()
    {
        if (buildOnStart) Build();
    }

    [ContextMenu("Build Prototype")]
    public void Build()
    {
        if (FindObjectOfType<CleaningSimulatorGame>() != null) return;

        CreateRoom();
        CreatePlayer();
        CreateDirtPatches();
        var manager = new GameObject("CleaningSimulatorGame");
        manager.AddComponent<CleaningSimulatorGame>();
        var hud = new GameObject("PrototypeHUD");
        hud.AddComponent<CleaningSimulatorHUD>();
    }

    private void CreateRoom()
    {
        Material floor = MakeMaterial(new Color(0.48f, 0.48f, 0.45f));
        Material wall = MakeMaterial(new Color(0.78f, 0.77f, 0.72f));
        Material trim = MakeMaterial(new Color(0.25f, 0.28f, 0.30f));

        Cube("Floor", new Vector3(0, -0.15f, 0), new Vector3(12, 0.3f, 12), floor);
        Cube("Back Wall", new Vector3(0, 1.5f, 6), new Vector3(12, 3, 0.2f), wall);
        Cube("Front Wall", new Vector3(0, 1.5f, -6), new Vector3(12, 3, 0.2f), wall);
        Cube("Left Wall", new Vector3(-6, 1.5f, 0), new Vector3(0.2f, 3, 12), wall);
        Cube("Right Wall", new Vector3(6, 1.5f, 0), new Vector3(0.2f, 3, 12), wall);

        Cube("Counter", new Vector3(-3.7f, 0.65f, 2.2f), new Vector3(2.8f, 1.3f, 0.8f), trim);
        Cube("Sofa", new Vector3(3.2f, 0.45f, 2.7f), new Vector3(2.5f, 0.9f, 1.1f), trim);
        Cube("Table", new Vector3(2.2f, 0.45f, -1.6f), new Vector3(2.2f, 0.15f, 1.2f), wall);

        RenderSettings.ambientLight = new Color(0.65f, 0.65f, 0.65f);
        var lightObject = new GameObject("Room Light");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
    }

    private void CreatePlayer()
    {
        var player = new GameObject("Player");
        player.transform.position = new Vector3(0, 0.1f, -4);
        var controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.32f;
        controller.center = new Vector3(0, 0.9f, 0);

        var cameraObject = new GameObject("PlayerCamera");
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0, 1.6f, 0);
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        var movement = player.AddComponent<CleaningSimulatorPlayer>();
        movement.SetCamera(cameraObject.transform);
    }

    private void CreateDirtPatches()
    {
        Vector3[] positions =
        {
            new Vector3(-2.5f, 0.02f, -1.5f),
            new Vector3(0.7f, 0.02f, 1.2f),
            new Vector3(3.7f, 0.02f, -3.4f),
            new Vector3(-3.8f, 0.02f, 4.0f)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            var dirt = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            dirt.name = "Dirt Patch " + (i + 1);
            dirt.transform.position = positions[i];
            dirt.transform.localScale = new Vector3(0.85f, 0.018f, 0.65f);
            var renderer = dirt.GetComponent<Renderer>();
            renderer.material = MakeMaterial(new Color(0.20f, 0.12f, 0.07f));
            var patch = dirt.AddComponent<CleaningSimulatorDirt>();
            patch.SetInitialDirt(100f);
        }
    }

    private static GameObject Cube(string name, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material = material;
        return go;
    }

    private static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        return material;
    }
}
