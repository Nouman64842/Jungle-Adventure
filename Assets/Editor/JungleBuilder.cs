// ONE-TIME SETUP TOOL (runs only in the Unity Editor, it is NOT part of the game).
// Menu: Jungle Adventure > 1. Create Game  -> makes materials, prefabs, animations and scenes.
// After that, edit the scenes and prefabs normally in the Editor.
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build.Reporting;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

public static class JungleBuilder
{
    static readonly string[] ScenePaths =
        { "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Gameplay.unity", "Assets/Scenes/Result.unity" };

    [MenuItem("Jungle Adventure/1. Create Game")]
    public static void CreateGame()
    {
        if (EditorApplication.isPlaying) return;
        if (File.Exists(ScenePaths[1]) && !EditorUtility.DisplayDialog("Overwrite?",
            "This replaces the scenes, prefabs and materials, including YOUR changes.", "Overwrite", "Cancel")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
#if !ENABLE_INPUT_SYSTEM
        EditorUtility.DisplayDialog("Turn on the Input System",
            "Set Edit > Project Settings > Player > Active Input Handling to 'Input System Package (New)', " +
            "let Unity restart, then run this menu again.", "OK");
        return;
#endif

        foreach (string f in new[] { "Scenes", "Prefabs", "Materials", "Models", "Animations" })
            Directory.CreateDirectory("Assets/" + f);
        AssetDatabase.Refresh();

        CreateMaterials();
        CreateMeshes();
        CreateAnimator();
        CreatePrefabs();
        AssetDatabase.SaveAssets();

        CreateMainMenu();
        CreateGameplay();
        CreateResult();

        EditorBuildSettings.scenes = System.Array.ConvertAll(ScenePaths, p => new EditorBuildSettingsScene(p, true));
        PlayerSettings.productName = "Jungle Adventure Treasure Hunt";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(ScenePaths[0]);
        Debug.Log("Jungle Adventure created. Press Play.");
    }

    [MenuItem("Jungle Adventure/2. Build Windows EXE")]
    public static void BuildWindows()
    {
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = ScenePaths,
            locationPathName = "Builds/Windows/JungleAdventure.exe",
            target = BuildTarget.StandaloneWindows64
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Windows build: " + report.summary.result);
    }

    // ---------------------------------------------------------------- materials and meshes
    static void CreateMaterials()
    {
        NewMat("Grass", "3E8E41"); NewMat("Path", "B98B55"); NewMat("Wood", "7A4A24");
        NewMat("Leaf", "2F7D32"); NewMat("LeafLight", "66B045"); NewMat("Rock", "7C8085");
        NewMat("Water", "2A9DB5", 0.8f); NewMat("Spike", "C9CDD2", 0.6f); NewMat("Skin", "E8B48A");
        NewMat("Shirt", "D9A441"); NewMat("Pants", "4E5D36"); NewMat("Hat", "6B3E1F");
        NewMat("Backpack", "A83F32"); NewMat("Dark", "222222"); NewMat("Boar", "8A4B3A");
        NewMat("Gem", "22E0FF", 0.9f, true); NewMat("Gold", "FFC933", 0.8f, true);
        NewMat("Heart", "FF3B58", 0.7f, true); NewMat("EyeRed", "FF2A1A", 0.5f, true);
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }

    static void NewMat(string name, string hex, float smooth = 0.1f, bool glow = false)
    {
        string shader = GraphicsSettings.currentRenderPipeline != null ? "Universal Render Pipeline/Lit" : "Standard";
        Material m = new Material(Shader.Find(shader));
        m.color = Hex(hex);
        m.SetFloat("_Glossiness", smooth);
        m.SetFloat("_Smoothness", smooth);
        if (glow)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.SetColor("_EmissionColor", Hex(hex) * 0.55f);
        }
        AssetDatabase.CreateAsset(m, "Assets/Materials/" + name + ".mat");
    }

    static Material Mat(string name) => AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + name + ".mat");

    static void CreateMeshes()
    {
        SaveMesh("Gem", 4, 0.5f, 0.65f, -0.65f);
        SaveMesh("Cone", 8, 0.5f, 1f, 0f);
    }

    // A pointed low-poly shape: a ring of "sides" points, a top tip and a bottom tip
    static void SaveMesh(string name, int sides, float radius, float top, float bottom)
    {
        var v = new System.Collections.Generic.List<Vector3>();
        Vector3 center = new Vector3(0, (top + bottom) * 0.4f, 0);
        for (int i = 0; i < sides; i++)
        {
            float a = i * Mathf.PI * 2 / sides, b = (i + 1) * Mathf.PI * 2 / sides;
            Vector3 p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * radius;
            Vector3 q = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * radius;
            Triangle(v, p, q, new Vector3(0, top, 0), center);
            Triangle(v, p, q, new Vector3(0, bottom, 0), center);
        }
        Mesh mesh = new Mesh { name = name };
        mesh.SetVertices(v);
        int[] indices = new int[v.Count];
        for (int i = 0; i < indices.Length; i++) indices[i] = i;
        mesh.triangles = indices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, "Assets/Models/" + name + ".asset");
    }

    static void Triangle(System.Collections.Generic.List<Vector3> v, Vector3 a, Vector3 b, Vector3 c, Vector3 center)
    {
        bool inward = Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3 - center) < 0;
        v.Add(a); v.Add(inward ? c : b); v.Add(inward ? b : c);
    }

    // ---------------------------------------------------------------- small helpers
    static GameObject Empty(string name, Transform parent = null, Vector3 pos = default)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        return g;
    }

    // A coloured primitive. solid = keep its collider
    static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale,
                            string mat, bool solid = false)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = Mat(mat);
        if (!solid) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    static GameObject MeshObject(string mesh, string name, Transform parent, Vector3 pos, Vector3 scale, string mat)
    {
        GameObject g = Empty(name, parent, pos);
        g.transform.localScale = scale;
        g.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Models/" + mesh + ".asset");
        g.AddComponent<MeshRenderer>().sharedMaterial = Mat(mat);
        return g;
    }

    static BoxCollider Box(GameObject g, Vector3 center, Vector3 size, bool trigger)
    {
        BoxCollider box = g.AddComponent<BoxCollider>();
        box.center = center;
        box.size = size;
        box.isTrigger = trigger;
        return box;
    }

    // ---------------------------------------------------------------- animations
    static void CreateAnimator()
    {
        AnimationClip idle = Clip("Idle", true);
        Move(idle, "Hips", new[] { 0f, 0.8f, 1.6f }, new[] { 0.8f, 0.83f, 0.8f });
        Turn(idle, "Hips/ArmLeft", "z", new[] { 0f, 0.8f, 1.6f }, new[] { -5f, -10f, -5f });
        Turn(idle, "Hips/ArmRight", "z", new[] { 0f, 0.8f, 1.6f }, new[] { 5f, 10f, 5f });

        AnimationClip run = Clip("Run", true);
        float[] t = { 0f, 0.25f, 0.5f };
        Turn(run, "Hips/LegLeft", "x", t, new[] { 40f, -40f, 40f });
        Turn(run, "Hips/LegRight", "x", t, new[] { -40f, 40f, -40f });
        Turn(run, "Hips/ArmLeft", "x", t, new[] { -45f, 45f, -45f });
        Turn(run, "Hips/ArmRight", "x", t, new[] { 45f, -45f, 45f });

        AnimationClip jump = Clip("Jump", false);
        float[] j = { 0f, 0.2f };
        Turn(jump, "Hips/ArmLeft", "z", j, new[] { 0f, -140f });
        Turn(jump, "Hips/ArmRight", "z", j, new[] { 0f, 140f });
        Turn(jump, "Hips/LegLeft", "x", j, new[] { 0f, -35f });
        Turn(jump, "Hips/LegRight", "x", j, new[] { 0f, 25f });

        AnimationClip hurt = Clip("Hurt", false);
        Turn(hurt, "Hips", "x", new[] { 0f, 0.12f, 0.4f }, new[] { 0f, -25f, 0f });

        AnimationClip die = Clip("Die", false);
        Turn(die, "Hips", "x", new[] { 0f, 0.7f }, new[] { 0f, -90f });
        Move(die, "Hips", new[] { 0f, 0.7f }, new[] { 0.8f, 0.25f });

        AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath("Assets/Animations/Adventurer.controller");
        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        c.AddParameter(new AnimatorControllerParameter
            { name = "IsGrounded", type = AnimatorControllerParameterType.Bool, defaultBool = true });
        c.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine sm = c.layers[0].stateMachine;
        AnimatorState sIdle = State(sm, idle), sRun = State(sm, run), sJump = State(sm, jump);
        AnimatorState sHurt = State(sm, hurt), sDie = State(sm, die);
        sm.defaultState = sIdle;

        Link(sIdle.AddTransition(sRun), AnimatorConditionMode.Greater, 0.1f, "Speed");
        Link(sRun.AddTransition(sIdle), AnimatorConditionMode.Less, 0.1f, "Speed");
        Link(sIdle.AddTransition(sJump), AnimatorConditionMode.IfNot, 0, "IsGrounded");
        Link(sRun.AddTransition(sJump), AnimatorConditionMode.IfNot, 0, "IsGrounded");
        Link(sJump.AddTransition(sIdle), AnimatorConditionMode.If, 0, "IsGrounded");
        Link(sm.AddAnyStateTransition(sHurt), AnimatorConditionMode.If, 0, "Hurt");
        Link(sm.AddAnyStateTransition(sDie), AnimatorConditionMode.If, 0, "Die");
        AnimatorStateTransition back = sHurt.AddTransition(sIdle);
        back.hasExitTime = true;
        back.exitTime = 1f;
        back.duration = 0.1f;
    }

    static AnimationClip Clip(string name, bool loop)
    {
        AnimationClip clip = new AnimationClip { name = name };
        AssetDatabase.CreateAsset(clip, "Assets/Animations/" + name + ".anim");
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        return clip;
    }

    static void Curve(AnimationClip clip, string path, string property, float[] times, float[] values)
    {
        AnimationCurve curve = new AnimationCurve();
        for (int i = 0; i < times.Length; i++) curve.AddKey(times[i], values[i]);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), property), curve);
    }

    static void Turn(AnimationClip clip, string path, string axis, float[] times, float[] angles)
    {
        foreach (string a in new[] { "x", "y", "z" })
            Curve(clip, path, "localEulerAnglesRaw." + a, times, a == axis ? angles : new float[times.Length]);
    }

    static void Move(AnimationClip clip, string path, float[] times, float[] heights)
    {
        Curve(clip, path, "m_LocalPosition.x", times, new float[times.Length]);
        Curve(clip, path, "m_LocalPosition.y", times, heights);
        Curve(clip, path, "m_LocalPosition.z", times, new float[times.Length]);
    }

    static AnimatorState State(AnimatorStateMachine sm, AnimationClip clip)
    {
        AnimatorState s = sm.AddState(clip.name);
        s.motion = clip;
        return s;
    }

    static void Link(AnimatorStateTransition t, AnimatorConditionMode mode, float value, string parameter)
    {
        t.hasExitTime = false;
        t.duration = 0.1f;
        t.canTransitionToSelf = false;
        t.AddCondition(mode, value, parameter);
    }

    // ---------------------------------------------------------------- prefabs
    static void SavePrefab(GameObject g)
    {
        PrefabUtility.SaveAsPrefabAsset(g, "Assets/Prefabs/" + g.name + ".prefab");
        Object.DestroyImmediate(g);
    }

    static GameObject Spawn(string prefab, Transform parent, string name, Vector3 pos)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/" + prefab + ".prefab");
        GameObject g = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.name = name;
        return g;
    }

    static void CreatePrefabs()
    {
        GameObject g = Empty("Treasure");
        MeshObject("Gem", "Gem Model", g.transform, Vector3.zero, Vector3.one * 0.7f, "Gem");
        g.AddComponent<SphereCollider>().isTrigger = true;
        g.AddComponent<Treasure>();
        SavePrefab(g);

        g = Empty("HealthPickup");
        Shape(PrimitiveType.Cube, "Cross Vertical", g.transform, Vector3.zero, new Vector3(0.25f, 0.75f, 0.25f), "Heart");
        Shape(PrimitiveType.Cube, "Cross Horizontal", g.transform, Vector3.zero, new Vector3(0.75f, 0.25f, 0.25f), "Heart");
        Box(g, Vector3.zero, Vector3.one * 0.9f, true);
        g.AddComponent<HealthPickup>();
        SavePrefab(g);

        g = Empty("Rock");
        Shape(PrimitiveType.Sphere, "Rock Large", g.transform, new Vector3(0, 0.45f, 0), new Vector3(1.6f, 1.1f, 1.4f), "Rock");
        Shape(PrimitiveType.Sphere, "Rock Small", g.transform, new Vector3(0.6f, 0.25f, 0.3f), Vector3.one * 0.7f, "Rock");
        Box(g, new Vector3(0, 0.45f, 0), new Vector3(1.4f, 0.9f, 1.2f), false);
        g.AddComponent<Obstacle>();
        SavePrefab(g);

        g = Empty("WoodenBarrier");
        for (int x = -1; x <= 1; x++)
            Shape(PrimitiveType.Cylinder, "Post " + (x + 2), g.transform, new Vector3(x * 1.6f, 0.5f, 0), new Vector3(0.3f, 0.5f, 0.3f), "Wood");
        Shape(PrimitiveType.Cube, "Rail Top", g.transform, new Vector3(0, 0.75f, 0), new Vector3(3.8f, 0.22f, 0.2f), "Path");
        Shape(PrimitiveType.Cube, "Rail Bottom", g.transform, new Vector3(0, 0.35f, 0), new Vector3(3.8f, 0.22f, 0.2f), "Path");
        Box(g, new Vector3(0, 0.45f, 0), new Vector3(3.8f, 0.9f, 0.3f), false);
        g.AddComponent<Obstacle>();
        SavePrefab(g);

        g = Empty("SpikeTrap");
        Shape(PrimitiveType.Cube, "Trap Base", g.transform, new Vector3(0, 0.04f, 0), new Vector3(2.4f, 0.08f, 1.8f), "Dark");
        for (int x = -2; x <= 2; x++)
            for (int z = -1; z <= 1; z += 2)
                MeshObject("Cone", "Spike " + (x + 3) + (z < 0 ? "A" : "B"), g.transform,
                           new Vector3(x * 0.45f, 0.08f, z * 0.4f), new Vector3(0.35f, 0.5f, 0.35f), "Spike");
        Box(g, new Vector3(0, 0.3f, 0), new Vector3(2.3f, 0.5f, 1.6f), true);
        g.AddComponent<Obstacle>();
        SavePrefab(g);

        g = Empty("JungleEnemy");   // a wild boar, facing +Z
        Transform e = g.transform;
        Shape(PrimitiveType.Cube, "Body", e, new Vector3(0, 0.5f, 0), new Vector3(0.8f, 0.6f, 1.1f), "Boar");
        Shape(PrimitiveType.Cube, "Head", e, new Vector3(0, 0.55f, 0.7f), new Vector3(0.6f, 0.5f, 0.4f), "Boar");
        Shape(PrimitiveType.Cube, "Snout", e, new Vector3(0, 0.45f, 0.95f), new Vector3(0.3f, 0.22f, 0.15f), "Skin");
        for (int x = -1; x <= 1; x += 2)
        {
            string side = x < 0 ? " Left" : " Right";
            Shape(PrimitiveType.Sphere, "Eye" + side, e, new Vector3(x * 0.17f, 0.68f, 0.9f), Vector3.one * 0.13f, "EyeRed");
            Shape(PrimitiveType.Cube, "Front Leg" + side, e, new Vector3(x * 0.27f, 0.12f, 0.35f), new Vector3(0.2f, 0.26f, 0.2f), "Dark");
            Shape(PrimitiveType.Cube, "Back Leg" + side, e, new Vector3(x * 0.27f, 0.12f, -0.35f), new Vector3(0.2f, 0.26f, 0.2f), "Dark");
        }
        Box(g, new Vector3(0, 0.45f, 0.1f), new Vector3(0.9f, 0.9f, 1.5f), true);
        g.AddComponent<Rigidbody>().isKinematic = true;
        g.AddComponent<EnemyPatrol>();
        SavePrefab(g);

        g = Empty("Tree");
        Shape(PrimitiveType.Cylinder, "Trunk", g.transform, new Vector3(0, 1.5f, 0), new Vector3(0.6f, 1.5f, 0.6f), "Wood");
        MeshObject("Cone", "Leaves Low", g.transform, new Vector3(0, 2.2f, 0), new Vector3(3.6f, 2.2f, 3.6f), "Leaf");
        MeshObject("Cone", "Leaves High", g.transform, new Vector3(0, 3.4f, 0), new Vector3(2.7f, 2f, 2.7f), "LeafLight");
        SavePrefab(g);

        g = Empty("Bush");
        Shape(PrimitiveType.Sphere, "Bush Center", g.transform, new Vector3(0, 0.35f, 0), new Vector3(1.2f, 0.9f, 1.1f), "LeafLight");
        Shape(PrimitiveType.Sphere, "Bush Side", g.transform, new Vector3(0.55f, 0.25f, 0.2f), Vector3.one * 0.7f, "Leaf");
        SavePrefab(g);
    }

    // ---------------------------------------------------------------- scene basics
    static Camera NewScene(Vector3 camPos, Vector3 camAngle)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera cam = Empty("Main Camera", Empty("Cameras").transform, camPos).AddComponent<Camera>();
        cam.gameObject.tag = "MainCamera";
        cam.gameObject.AddComponent<AudioListener>();
        cam.transform.eulerAngles = camAngle;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Hex("A9DDE8");

        Light sun = Empty("Sun Light", Empty("Lighting").transform).AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = Hex("FFF0CF");
        sun.intensity = 1.15f;
        sun.shadows = LightShadows.Soft;
        sun.transform.eulerAngles = new Vector3(50, -35, 0);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Hex("7F9486");
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Hex("A9DDE8");
        RenderSettings.fogStartDistance = 25;
        RenderSettings.fogEndDistance = 70;
        return cam;
    }

    static void Forest(Transform parent, float from, float to)
    {
        Transform trees = Empty("Trees", parent).transform;
        Transform bushes = Empty("Bushes", parent).transform;
        Random.InitState(7);   // same forest every time
        int n = 1;
        for (float z = from; z < to; z += 3.5f)
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject tree = Spawn("Tree", trees, "Tree " + n, new Vector3(side * Random.Range(8.5f, 11f), 0, z));
                tree.transform.localScale = Vector3.one * Random.Range(0.8f, 1.3f);
                Spawn("Tree", trees, "Back Tree " + n, new Vector3(side * Random.Range(13f, 17f), 0, z + 1.7f));
                Spawn("Bush", bushes, "Bush " + n, new Vector3(side * Random.Range(6.2f, 7.5f), 0, z + 1f));
                n++;
            }
    }

    static void Ground(Transform parent, string name, float from, float to)
    {
        Transform g = Empty(name, parent).transform;
        float mid = (from + to) / 2, length = to - from;
        Shape(PrimitiveType.Cube, "Grass Floor", g, new Vector3(0, -1, mid), new Vector3(40, 2, length), "Grass", true);
        Shape(PrimitiveType.Cube, "Dirt Path", g, new Vector3(0, 0.005f, mid), new Vector3(4, 0.02f, length), "Path");
    }

    // ---------------------------------------------------------------- gameplay scene
    static void CreateGameplay()
    {
        Camera cam = NewScene(new Vector3(0, 6, -8), new Vector3(28, 0, 0));

        Transform env = Empty("Environment").transform;
        Ground(env, "Ground Start", -14, 40);
        Ground(env, "Ground End", 50, 120);
        Forest(env, -10, 118);

        Transform bridge = Empty("Wooden Bridge", env).transform;
        Box(Empty("Bridge Deck Collider", bridge), new Vector3(0, -0.15f, 45), new Vector3(3.2f, 0.3f, 10), false);
        for (int i = 0; i < 12; i++)
            Shape(PrimitiveType.Cube, "Plank " + (i + 1), bridge, new Vector3(0, -0.12f, 40.42f + i * 0.833f), new Vector3(3.2f, 0.25f, 0.72f), "Wood");
        for (int x = -1; x <= 1; x += 2)
            for (int i = 0; i < 4; i++)
                Shape(PrimitiveType.Cylinder, "Bridge Post " + (x < 0 ? "L" : "R") + (i + 1), bridge,
                      new Vector3(x * 1.65f, 0.3f, 40.3f + i * 3.13f), new Vector3(0.2f, 0.5f, 0.2f), "Wood");

        Transform walls = Empty("Boundary Walls (invisible)", env).transform;
        Box(Empty("Wall Left", walls), new Vector3(-6, 3, 53), new Vector3(0.5f, 12, 134), false);
        Box(Empty("Wall Right", walls), new Vector3(6, 3, 53), new Vector3(0.5f, 12, 134), false);
        Box(Empty("Wall Back", walls), new Vector3(0, 3, -6), new Vector3(12, 12, 0.5f), false);
        Box(Empty("Wall Front", walls), new Vector3(0, 3, 112), new Vector3(12, 12, 0.5f), false);

        // ----- player -----
        Transform playerParent = Empty("Player").transform;
        GameObject player = Empty("Adventurer", playerParent, new Vector3(0, 0.05f, -2));
        player.tag = "Player";
        Rigidbody body = player.AddComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.Continuous;
        CapsuleCollider capsule = player.AddComponent<CapsuleCollider>();
        capsule.center = new Vector3(0, 0.9f, 0);
        capsule.height = 1.8f;
        capsule.radius = 0.35f;
        PhysicsMaterial slippery = new PhysicsMaterial("NoFriction")
            { dynamicFriction = 0, staticFriction = 0, frictionCombine = PhysicsMaterialCombine.Minimum };
        AssetDatabase.CreateAsset(slippery, "Assets/Materials/NoFriction.physicMaterial");
        capsule.sharedMaterial = slippery;

        Transform feet = Empty("Feet", player.transform, new Vector3(0, 0.05f, 0)).transform;
        Transform model = Empty("Model", player.transform).transform;
        Transform rig = Empty("Rig", model).transform;
        Animator animator = rig.gameObject.AddComponent<Animator>();
        animator.runtimeAnimatorController =
            AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Adventurer.controller");
        Transform hips = Empty("Hips", rig, new Vector3(0, 0.8f, 0)).transform;
        Shape(PrimitiveType.Cube, "Torso", hips, new Vector3(0, 0.35f, 0), new Vector3(0.55f, 0.7f, 0.3f), "Shirt");
        Shape(PrimitiveType.Cube, "Backpack", hips, new Vector3(0, 0.38f, -0.25f), new Vector3(0.42f, 0.5f, 0.22f), "Backpack");
        Shape(PrimitiveType.Sphere, "Head", hips, new Vector3(0, 0.95f, 0), Vector3.one * 0.45f, "Skin");
        Shape(PrimitiveType.Cylinder, "Hat Brim", hips, new Vector3(0, 1.12f, 0), new Vector3(0.7f, 0.03f, 0.7f), "Hat");
        Shape(PrimitiveType.Cylinder, "Hat Top", hips, new Vector3(0, 1.23f, 0), new Vector3(0.4f, 0.1f, 0.4f), "Hat");
        for (int x = -1; x <= 1; x += 2)
        {
            string side = x < 0 ? "Left" : "Right";
            Shape(PrimitiveType.Sphere, "Eye " + side, hips, new Vector3(x * 0.09f, 0.98f, 0.21f), Vector3.one * 0.07f, "Dark");
            Transform arm = Empty("Arm" + side, hips, new Vector3(x * 0.38f, 0.65f, 0)).transform;
            Shape(PrimitiveType.Cube, "Arm Model", arm, new Vector3(0, -0.3f, 0), new Vector3(0.18f, 0.65f, 0.18f), "Skin");
            Transform leg = Empty("Leg" + side, hips, new Vector3(x * 0.16f, 0, 0)).transform;
            Shape(PrimitiveType.Cube, "Leg Model", leg, new Vector3(0, -0.4f, 0), new Vector3(0.23f, 0.8f, 0.25f), "Pants");
        }

        PlayerController controller = player.AddComponent<PlayerController>();
        controller.body = body;
        controller.animator = animator;
        controller.model = model;
        controller.feet = feet;
        HealthManager health = player.AddComponent<HealthManager>();
        health.player = controller;
        health.animator = animator;
        cam.gameObject.AddComponent<CameraFollow>().target = player.transform;

        // ----- gameplay objects -----
        Transform objects = Empty("Gameplay Objects").transform;
        Transform gems = Empty("Treasures", objects).transform;
        Vector3[] gemSpots =
        {
            new Vector3(0,1,4), new Vector3(-3,1,9), new Vector3(3,1,14), new Vector3(0,2.4f,22), new Vector3(-3,1,28),
            new Vector3(3,1,34), new Vector3(0,1,43), new Vector3(0,1,47), new Vector3(-3,1,56), new Vector3(3,1,62),
            new Vector3(0,2.4f,68), new Vector3(-4,1,76), new Vector3(4,1,83), new Vector3(0,1,90), new Vector3(0,1,98)
        };
        for (int i = 0; i < gemSpots.Length; i++) Spawn("Treasure", gems, "Gem " + (i + 1), gemSpots[i]);

        Transform pickups = Empty("Health Pickups", objects).transform;
        Spawn("HealthPickup", pickups, "Health Pickup 1", new Vector3(4, 1, 38));
        Spawn("HealthPickup", pickups, "Health Pickup 2", new Vector3(-4, 1, 72));

        Transform obstacles = Empty("Obstacles", objects).transform;
        Vector3[] rocks = { new Vector3(0,0,11), new Vector3(-3,0,18), new Vector3(3,0,31), new Vector3(-2,0,60), new Vector3(2,0,86) };
        for (int i = 0; i < rocks.Length; i++) Spawn("Rock", obstacles, "Rock " + (i + 1), rocks[i]);
        Vector3[] barriers = { new Vector3(0,0,22), new Vector3(0,0,68), new Vector3(-2,0,94) };
        for (int i = 0; i < barriers.Length; i++) Spawn("WoodenBarrier", obstacles, "Wooden Barrier " + (i + 1), barriers[i]);
        Vector3[] spikes = { new Vector3(2,0,26), new Vector3(0,0,56), new Vector3(3,0,94) };
        for (int i = 0; i < spikes.Length; i++) Spawn("SpikeTrap", obstacles, "Spike Trap " + (i + 1), spikes[i]);

        Transform respawn = Empty("River Respawn Point", objects, new Vector3(0, 0.1f, 37)).transform;
        GameObject river = Empty("River", objects, new Vector3(0, -1.5f, 45));
        Shape(PrimitiveType.Cube, "Water Surface", river.transform, new Vector3(0, 0.3f, 0), new Vector3(40, 0.2f, 10), "Water");
        Box(river, Vector3.zero, new Vector3(40, 1, 10), true);
        river.AddComponent<Obstacle>().respawnPoint = respawn;

        GameObject exit = Empty("Jungle Exit", objects, new Vector3(0, 0, 104));
        Box(exit, new Vector3(0, 3, 0), new Vector3(12, 8, 1), true);
        exit.AddComponent<ExitGate>();
        Shape(PrimitiveType.Cylinder, "Gate Post Left", exit.transform, new Vector3(-3, 2, 0), new Vector3(0.7f, 2, 0.7f), "Wood", true);
        Shape(PrimitiveType.Cylinder, "Gate Post Right", exit.transform, new Vector3(3, 2, 0), new Vector3(0.7f, 2, 0.7f), "Wood", true);
        Shape(PrimitiveType.Cube, "Gate Beam", exit.transform, new Vector3(0, 4.2f, 0), new Vector3(7.2f, 0.6f, 0.8f), "Wood");
        MeshObject("Gem", "Gate Jewel", exit.transform, new Vector3(0, 5.1f, 0), Vector3.one, "Gold");
        Transform chest = Empty("Treasure Chest", exit.transform, new Vector3(0, 0, 4)).transform;
        Shape(PrimitiveType.Cube, "Chest Box", chest, new Vector3(0, 0.5f, 0), new Vector3(2, 1, 1.2f), "Hat", true);
        Shape(PrimitiveType.Cube, "Chest Gold Band", chest, new Vector3(0, 1.02f, 0), new Vector3(2.1f, 0.12f, 1.3f), "Gold");
        Shape(PrimitiveType.Sphere, "Chest Coins", chest, new Vector3(0, 1.1f, 0), new Vector3(1.4f, 0.5f, 0.8f), "Gold");

        Transform enemies = Empty("Enemies").transform;
        Vector3[] boars = { new Vector3(0,0,30), new Vector3(0,0,64), new Vector3(0,0,80), new Vector3(0,0,99) };
        for (int i = 0; i < boars.Length; i++) Spawn("JungleEnemy", enemies, "Wild Boar " + (i + 1), boars[i]);

        Transform managers = Empty("Game Managers").transform;
        Empty("Game Manager", managers).AddComponent<GameManager>();
        CreateAudio();

        // ----- UI -----
        RectTransform canvas = CreateCanvas(managers);
        UIManager ui = canvas.gameObject.AddComponent<UIManager>();
        RectTransform hud = Stretch("HUD", canvas);

        Image stats = Panel("Stats Box", hud, "0F2E1CDD");
        Place(stats.rectTransform, new Vector2(0, 1), new Vector2(30, -30), new Vector2(440, 220));
        ui.scoreText = Label("Score Text", stats.transform, "Score: 0", 40, "FFD866", 70);
        ui.treasureText = Label("Treasure Text", stats.transform, "Gems: 0 / 10", 40, "7CF0FF", 15);
        ui.healthText = Label("Health Text", stats.transform, "Health: 5 / 5", 32, "FFFFFF", -40);
        Image barBack = Panel("Health Bar Background", stats.transform, "3A1414FF");
        Place(barBack.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -82), new Vector2(370, 24));
        ui.healthBar = Panel("Health Bar Fill", barBack.transform, "FF4D5EFF");
        Fill(ui.healthBar.rectTransform);

        ui.messageText = Label("Message Text", hud, "", 46, "FFF4C2", 330, 1300);
        Button pause = UIButton("Pause Button", hud, "Pause", Vector2.zero, ui.Pause);
        Place((RectTransform)pause.transform, new Vector2(1, 1), new Vector2(-30, -30), new Vector2(220, 80));
        Label("Controls Hint", hud, "WASD / Arrows: Move    Space: Jump    Esc / P: Pause", 30, "FFFFFF", -490, 1300);

        RectTransform pausePanel = Overlay("Pause Panel", canvas);
        Label("Pause Title", pausePanel, "PAUSED", 90, "FFD866", 240);
        UIButton("Resume Button", pausePanel, "Resume", new Vector2(0, 60), ui.Resume);
        UIButton("Restart Button", pausePanel, "Restart", new Vector2(0, -70), ui.Restart);
        UIButton("Main Menu Button", pausePanel, "Main Menu", new Vector2(0, -200), ui.GoToMainMenu);
        ui.pausePanel = pausePanel.gameObject;
        pausePanel.gameObject.SetActive(false);

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePaths[1]);
    }

    static void CreateAudio()
    {
        GameObject g = Empty("Audio Manager", Empty("Audio").transform);
        AudioManager a = g.AddComponent<AudioManager>();
        a.source = g.AddComponent<AudioSource>();
        a.source.playOnAwake = false;
        a.collectSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Collect.wav");
        a.jumpSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Jump.wav");
        a.hurtSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Hurt.wav");
        a.winSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Win.wav");
    }

    // ---------------------------------------------------------------- menu and result scenes
    static void MenuBackground()
    {
        NewScene(new Vector3(0, 3.5f, -6), new Vector3(10, 0, 0));
        Transform env = Empty("Environment").transform;
        Ground(env, "Ground", -10, 60);
        Forest(env, 0, 55);
        MeshObject("Gem", "Display Gem Left", env, new Vector3(-4.5f, 2, 3), Vector3.one, "Gem");
        MeshObject("Gem", "Display Gem Right", env, new Vector3(4.5f, 2, 3), Vector3.one, "Gold");
    }

    static void CreateMainMenu()
    {
        MenuBackground();
        RectTransform canvas = CreateCanvas(Empty("Game Managers").transform);
        MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();

        RectTransform main = Overlay("Menu Panel", canvas, "08200F99");
        Label("Title Text", main, "JUNGLE ADVENTURE", 110, "FFD866", 300, 1600);
        Label("Subtitle Text", main, "Treasure Hunt", 60, "BFF5A0", 190);
        UIButton("Play Button", main, "Play", new Vector2(0, 40), menu.Play);
        UIButton("Instructions Button", main, "Instructions", new Vector2(0, -90), menu.ShowInstructions);
        UIButton("Exit Button", main, "Exit", new Vector2(0, -220), menu.ExitGame);

        RectTransform help = Overlay("Instructions Panel", canvas);
        Label("Instructions Title", help, "HOW TO PLAY", 80, "FFD866", 330);
        Text body = Label("Instructions Text", help,
            "Move: W A S D or Arrow keys\nJump: Space\nPause: Esc or P\n\n" +
            "Collect at least 10 gems, then walk through the jungle exit.\n" +
            "Jump over rocks, fences and spikes. Do not fall into the river.\n" +
            "Jump on a boar to defeat it. Red crosses restore health.", 42, "FFFFFF", 0, 1500);
        body.rectTransform.sizeDelta = new Vector2(1500, 460);
        UIButton("Back Button", help, "Back", new Vector2(0, -330), menu.ShowMenu);

        menu.menuPanel = main.gameObject;
        menu.instructionsPanel = help.gameObject;
        help.gameObject.SetActive(false);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePaths[0]);
    }

    static void CreateResult()
    {
        MenuBackground();
        RectTransform canvas = CreateCanvas(Empty("Game Managers").transform);
        ResultScreen result = canvas.gameObject.AddComponent<ResultScreen>();
        RectTransform panel = Overlay("Result Panel", canvas, "08200FBB");
        result.titleText = Label("Result Title Text", panel, "RESULT", 120, "FFD866", 260, 1600);
        result.detailsText = Label("Result Details Text", panel, "Score: 0", 50, "FFFFFF", 90);
        result.detailsText.rectTransform.sizeDelta = new Vector2(900, 160);
        UIButton("Restart Button", panel, "Play Again", new Vector2(0, -90), result.Restart);
        UIButton("Main Menu Button", panel, "Main Menu", new Vector2(0, -220), result.GoToMainMenu);
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePaths[2]);
    }

    // ---------------------------------------------------------------- UI helpers
    static RectTransform CreateCanvas(Transform managers)
    {
        GameObject g = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        g.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = g.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject events = Empty("Event System", managers);
        events.AddComponent<EventSystem>();
        events.AddComponent<InputSystemUIInputModule>();
        return (RectTransform)g.transform;
    }

    static void Fill(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }

    static void Place(RectTransform r, Vector2 anchor, Vector2 position, Vector2 size)
    {
        r.anchorMin = r.anchorMax = r.pivot = anchor;
        r.anchoredPosition = position;
        r.sizeDelta = size;
    }

    static RectTransform Stretch(string name, Transform parent)
    {
        RectTransform r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        Fill(r);
        return r;
    }

    static Image Panel(string name, Transform parent, string hex)
    {
        Image image = Stretch(name, parent).gameObject.AddComponent<Image>();
        image.color = Hex(hex);
        return image;
    }

    // A full-screen panel that fades in
    static RectTransform Overlay(string name, Transform parent, string hex = "08200FE6")
    {
        Image image = Panel(name, parent, hex);
        FadeIn fade = image.gameObject.AddComponent<FadeIn>();
        fade.group = image.gameObject.AddComponent<CanvasGroup>();
        return image.rectTransform;
    }

    static Text Label(string name, Transform parent, string content, int size, string hex, float y, float width = 800)
    {
        Text text = Stretch(name, parent).gameObject.AddComponent<Text>();
        Place(text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, y), new Vector2(width, size * 1.5f));
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = content;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Hex(hex);
        text.raycastTarget = false;
        text.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(3, -3);
        return text;
    }

    static Button UIButton(string name, Transform parent, string content, Vector2 position, UnityAction action)
    {
        Image image = Panel(name, parent, "FFFFFFFF");
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;
        Place(image.rectTransform, new Vector2(0.5f, 0.5f), position, new Vector2(420, 105));

        Button button = image.gameObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = Hex("E08A1E");
        colors.highlightedColor = Hex("FFB23F");
        colors.pressedColor = Hex("A65F0C");
        colors.selectedColor = Hex("E08A1E");
        button.colors = colors;
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        UnityEventTools.AddPersistentListener(button.onClick, action);   // visible in the Inspector

        Label("Button Text", image.transform, content, 42, "FFFFFF", 0, 400);
        return button;
    }
}
