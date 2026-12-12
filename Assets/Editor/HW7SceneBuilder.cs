using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

// 選單 HW7 > Build Scene：自動建立材質、Prefab、角色、產生器、UI 與場景
public static class HW7SceneBuilder
{
    [MenuItem("HW7/Build Scene")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        MakeFolder("Materials");
        MakeFolder("Prefabs");
        MakeFolder("Scenes");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 攝影機與燈光
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 4f, -12f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.8f, 0.95f);

        var lightGo = new GameObject("Directional Light");
        var sun = lightGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        lightGo.transform.rotation = Quaternion.Euler(40f, -25f, 0f);

        // 地面（放在金幣後方，金幣掉出畫面前都看得到）
        Part("Ground", PrimitiveType.Cube, null, new Vector3(0f, -2f, 2f),
             new Vector3(40f, 4f, 1f), Mat("Grass", new Color(0.35f, 0.65f, 0.25f)));

        // 金幣 Prefab
        CoinItem gold = CoinPrefab("GoldCoin", 1000, 1.2f, new Color(1f, 0.8f, 0.1f), font);
        CoinItem silver = CoinPrefab("SilverCoin", 100, 1f, new Color(0.8f, 0.82f, 0.85f), font);
        CoinItem bronze = CoinPrefab("BronzeCoin", 10, 0.85f, new Color(0.75f, 0.45f, 0.2f), font);

        // 3D 角色
        var player = new GameObject("Player");
        Material shirt = Mat("Shirt", new Color(0.85f, 0.2f, 0.2f));
        Material skin = Mat("Skin", new Color(1f, 0.8f, 0.65f));
        Material dark = Mat("Dark", new Color(0.12f, 0.12f, 0.15f));
        Material basket = Mat("Basket", new Color(0.5f, 0.3f, 0.1f));
        Transform t = player.transform;
        Part("Body", PrimitiveType.Capsule, t, new Vector3(0f, 0.8f, 0f), new Vector3(0.9f, 0.6f, 0.9f), shirt);
        Part("Head", PrimitiveType.Sphere, t, new Vector3(0f, 1.75f, 0f), Vector3.one * 0.75f, skin);
        Part("EyeL", PrimitiveType.Sphere, t, new Vector3(-0.15f, 1.82f, -0.34f), Vector3.one * 0.12f, dark);
        Part("EyeR", PrimitiveType.Sphere, t, new Vector3(0.15f, 1.82f, -0.34f), Vector3.one * 0.12f, dark);
        Part("LegL", PrimitiveType.Cube, t, new Vector3(-0.22f, 0.15f, 0f), new Vector3(0.25f, 0.3f, 0.3f), dark);
        Part("LegR", PrimitiveType.Cube, t, new Vector3(0.22f, 0.15f, 0f), new Vector3(0.25f, 0.3f, 0.3f), dark);
        Part("Basket", PrimitiveType.Cube, t, new Vector3(0f, 2.35f, 0f), new Vector3(1.8f, 0.3f, 1f), basket);

        var body = player.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        var box = player.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(0f, 1.4f, 0f);
        box.size = new Vector3(1.8f, 2.4f, 1f);
        var controller = player.AddComponent<PlayerController>();

        // 產生器
        var factory = new GameObject("CoinFactory").AddComponent<CoinFactory>();
        factory.goldPrefab = gold;
        factory.silverPrefab = silver;
        factory.bronzePrefab = bronze;

        // UI
        var canvasGo = new GameObject("Canvas");
        canvasGo.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        // 導演
        var director = new GameObject("GameDirector").AddComponent<GameDirector>();
        director.moneyText = Label("MoneyText", canvasGo.transform, font, new Vector2(0f, 1f),
                                   new Vector2(40f, -30f), TextAnchor.UpperLeft, 56);
        director.timerText = Label("TimerText", canvasGo.transform, font, new Vector2(1f, 1f),
                                   new Vector2(-40f, -30f), TextAnchor.UpperRight, 56);
        director.resultText = Label("ResultText", canvasGo.transform, font, new Vector2(0.5f, 0.5f),
                                    Vector2.zero, TextAnchor.MiddleCenter, 80);
        director.factory = factory;
        controller.director = director;

        string path = "Assets/Scenes/HW7Main.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("HW7 場景建立完成，按 Play 開始遊戲。");
    }

    static void MakeFolder(string name)
    {
        if (!AssetDatabase.IsValidFolder("Assets/" + name))
            AssetDatabase.CreateFolder("Assets", name);
    }

    static Material Mat(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            var pipeline = GraphicsSettings.currentRenderPipeline;
            Shader shader = pipeline != null ? pipeline.defaultShader : Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = color;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static GameObject Part(string name, PrimitiveType type, Transform parent,
                           Vector3 position, Vector3 scale, Material mat)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static CoinItem CoinPrefab(string name, int value, float size, Color color, Font font)
    {
        var root = new GameObject(name);
        var disc = Part("Disc", PrimitiveType.Cylinder, root.transform, Vector3.zero,
                        new Vector3(size, 0.08f, size), Mat(name, color));
        disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        var label = new GameObject("Value");
        label.transform.SetParent(root.transform, false);
        label.transform.localPosition = new Vector3(0f, 0f, -0.1f);
        var text = label.AddComponent<TextMesh>();
        text.text = value.ToString();
        text.font = font;
        text.fontSize = 64;
        text.characterSize = 0.045f;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = Color.black;
        label.GetComponent<MeshRenderer>().sharedMaterial = font.material;

        var sphere = root.AddComponent<SphereCollider>();
        sphere.isTrigger = true;
        sphere.radius = size * 0.5f;
        root.AddComponent<CoinItem>().value = value;

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/" + name + ".prefab");
        Object.DestroyImmediate(root);
        return prefab.GetComponent<CoinItem>();
    }

    static Text Label(string name, Transform parent, Font font, Vector2 anchor,
                      Vector2 offset, TextAnchor align, int size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = align;
        text.color = Color.black;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        var rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = offset;
        rect.sizeDelta = new Vector2(600f, 120f);
        return text;
    }
}
