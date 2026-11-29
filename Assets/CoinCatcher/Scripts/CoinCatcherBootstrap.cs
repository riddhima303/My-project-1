using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;

/// <summary>Builds the complete game world from built-in Unity primitives.</summary>
public class CoinCatcherBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureGameExists()
    {
        if (FindAnyObjectByType<CoinCatcherBootstrap>() == null)
            new GameObject("Coin Catcher Game").AddComponent<CoinCatcherBootstrap>();
    }

    private void Awake()
    {
        BuildWorld();
        GetComponent<CoinCatcherGame>().StartGame();
    }

    private void BuildWorld()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cam = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(0f, 10f, -17f);
        cam.transform.rotation = Quaternion.Euler(24f, 0f, 0f);
        cam.fieldOfView = 55f;
        cam.backgroundColor = new Color(0.10f, 0.17f, 0.30f);
        cam.clearFlags = CameraClearFlags.SolidColor;

        RenderSettings.ambientLight = new Color(0.72f, 0.76f, 0.9f);
        if (FindAnyObjectByType<Light>() == null)
        {
            GameObject sun = new GameObject("Sun");
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        Material groundMat = MakeMaterial(new Color(0.18f, 0.35f, 0.25f));
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, -0.25f, 0f);
        ground.transform.localScale = new Vector3(18f, 0.5f, 8f);
        ground.GetComponent<Renderer>().material = groundMat;

        GameObject basket = new GameObject("Player Basket");
        basket.transform.position = new Vector3(0f, 0.35f, -1f);
        Material basketMat = MakeMaterial(new Color(0.12f, 0.54f, 0.72f));
        AddPart(basket.transform, PrimitiveType.Cube, "Basket Base", new Vector3(0f, 0f, 0f), new Vector3(2.1f, 0.22f, 1.1f), basketMat);
        AddPart(basket.transform, PrimitiveType.Cube, "Left Rim", new Vector3(-0.95f, 0.3f, 0f), new Vector3(0.2f, 0.55f, 1.1f), basketMat);
        AddPart(basket.transform, PrimitiveType.Cube, "Right Rim", new Vector3(0.95f, 0.3f, 0f), new Vector3(0.2f, 0.55f, 1.1f), basketMat);
        AddPart(basket.transform, PrimitiveType.Cube, "Back Rim", new Vector3(0f, 0.3f, 0.45f), new Vector3(2.1f, 0.55f, 0.2f), basketMat);
        BoxCollider catchZone = basket.AddComponent<BoxCollider>();
        catchZone.isTrigger = true;
        catchZone.center = new Vector3(0f, 0.38f, 0f);
        catchZone.size = new Vector3(1.9f, 0.8f, 0.9f);
        Rigidbody basketBody = basket.AddComponent<Rigidbody>();
        basketBody.isKinematic = true;
        basket.AddComponent<CoinCatcherPlayer>();

        GameObject game = gameObject;
        CoinCatcherGame manager = game.AddComponent<CoinCatcherGame>();
        manager.SetBasket(basket);
        CreateUI(manager);
    }

    private void CreateUI(CoinCatcherGame manager)
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject events = new GameObject("EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }
        GameObject canvasObject = new GameObject("Game UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);

        Text score = MakeText(canvas.transform, "Score: 0", 32, new Vector2(0, 1), new Vector2(0, 1), new Vector2(24, -22), new Vector2(320, 56), TextAnchor.UpperLeft);
        Text misses = MakeText(canvas.transform, "Missed: 0 / 5", 24, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-24, -26), new Vector2(300, 50), TextAnchor.UpperRight);
        Text hint = MakeText(canvas.transform, "←  →   Move basket", 22, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(360, 44), TextAnchor.MiddleCenter);
        manager.SetHud(score, misses, hint, canvas.transform);
    }

    private static Text MakeText(Transform parent, string value, int size, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 dimensions, TextAnchor alignment)
    {
        GameObject obj = new GameObject(value, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        Text text = obj.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = Color.white;
        text.alignment = alignment;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    internal static GameObject AddPart(Transform parent, PrimitiveType type, string name, Vector3 localPosition, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        return part;
    }

    internal static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = color;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        return material;
    }
}
