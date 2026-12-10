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

        ImportIcons();
        CreateMaterials();
        CreateMeshes();
        CreateAnimator();
        CreatePrefabs();
        AssetDatabase.SaveAssets();

        CreateMainMenu();
        CreateGameplay();
        CreateResult();

        EditorBuildSettings.scenes = System.Array.ConvertAll(ScenePaths, p => new EditorBuildSettingsScene(p, true));
        PlayerSettings.productName = "Jungle Adventure The Lost Treasure";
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
        NewMat("Stone", "A8977A"); NewMat("StoneDark", "5E5648"); NewMat("DarkGrass", "2E5E3A");
        NewMat("Lava", "FF5A14", 0.4f, true); NewMat("Red", "E53935", 0.6f, true); NewMat("Green", "38D14A", 0.6f, true);
        NewMat("Blue", "2F7BFF", 0.6f, true); NewMat("Gem", "22E0FF", 0.9f, true); NewMat("Gold", "FFC933", 0.8f, true);
        NewMat("Heart", "FF3B58", 0.7f, true); NewMat("EyeRed", "FF2A1A", 0.5f, true);
    }

    static void ImportIcons()
    {
        foreach (string name in new[] { "Heart", "Coin", "Gem", "Key" })
        {
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath("Assets/UI/" + name + ".png");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.SaveAndReimport();
        }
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

        AnimationClip walk = Clip("Walk", true);
        float[] w = { 0f, 0.4f, 0.8f };
        Turn(walk, "Hips/LegLeft", "x", w, new[] { 25f, -25f, 25f });
        Turn(walk, "Hips/LegRight", "x", w, new[] { -25f, 25f, -25f });
        Turn(walk, "Hips/ArmLeft", "x", w, new[] { -22f, 22f, -22f });
        Turn(walk, "Hips/ArmRight", "x", w, new[] { 22f, -22f, 22f });

        AnimationClip run = Clip("Run", true);
        float[] t = { 0f, 0.2f, 0.4f };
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
        c.AddParameter("Revive", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine sm = c.layers[0].stateMachine;
        AnimatorState sIdle = State(sm, idle), sRun = State(sm, run), sJump = State(sm, jump);
        AnimatorState sHurt = State(sm, hurt), sDie = State(sm, die);
        AnimatorState sWalk = State(sm, walk);
        sm.defaultState = sIdle;

        Link(sIdle.AddTransition(sWalk), AnimatorConditionMode.Greater, 0.1f, "Speed");
        Link(sWalk.AddTransition(sIdle), AnimatorConditionMode.Less, 0.1f, "Speed");
        Link(sWalk.AddTransition(sRun), AnimatorConditionMode.Greater, 1.5f, "Speed");
        Link(sRun.AddTransition(sWalk), AnimatorConditionMode.Less, 1.5f, "Speed");
        Link(sWalk.AddTransition(sJump), AnimatorConditionMode.IfNot, 0, "IsGrounded");
        Link(sDie.AddTransition(sIdle), AnimatorConditionMode.If, 0, "Revive");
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
        GameObject g = Empty("Gem");
        MeshObject("Gem", "Gem Model", g.transform, Vector3.zero, Vector3.one * 0.7f, "Gem");
        g.AddComponent<SphereCollider>().isTrigger = true;
        TreasureCollectible gem = g.AddComponent<TreasureCollectible>();
        gem.isGem = true;
        gem.value = 25;
        SavePrefab(g);

        g = Empty("Coin");
        Shape(PrimitiveType.Cylinder, "Coin Model", g.transform, Vector3.zero, new Vector3(0.65f, 0.05f, 0.65f), "Gold")
            .transform.localEulerAngles = new Vector3(90, 0, 0);
        g.AddComponent<SphereCollider>().isTrigger = true;
        g.AddComponent<TreasureCollectible>();
        SavePrefab(g);

        g = Empty("HealthPickup");
        Shape(PrimitiveType.Cube, "Cross Vertical", g.transform, Vector3.zero, new Vector3(0.25f, 0.75f, 0.25f), "Heart");
        Shape(PrimitiveType.Cube, "Cross Horizontal", g.transform, Vector3.zero, new Vector3(0.75f, 0.25f, 0.25f), "Heart");
        Box(g, Vector3.zero, Vector3.one * 0.9f, true);
        g.AddComponent<HealthPickup>();
        SavePrefab(g);

        g = Empty("Key");
        Shape(PrimitiveType.Cylinder, "Key Ring", g.transform, new Vector3(-0.3f, 0, 0), new Vector3(0.55f, 0.08f, 0.55f), "Gold")
            .transform.localEulerAngles = new Vector3(90, 0, 0);
        Shape(PrimitiveType.Cube, "Key Shaft", g.transform, new Vector3(0.2f, 0, 0), new Vector3(0.7f, 0.15f, 0.15f), "Gold");
        Shape(PrimitiveType.Cube, "Key Tooth", g.transform, new Vector3(0.45f, -0.18f, 0), new Vector3(0.18f, 0.28f, 0.15f), "Gold");
        Box(g, Vector3.zero, new Vector3(1.2f, 1, 1), true);
        g.AddComponent<KeyPickup>();
        SavePrefab(g);

        g = Empty("Rock");
        Shape(PrimitiveType.Sphere, "Rock Large", g.transform, new Vector3(0, 0.45f, 0), new Vector3(1.6f, 1.1f, 1.4f), "Rock");
        Shape(PrimitiveType.Sphere, "Rock Small", g.transform, new Vector3(0.6f, 0.25f, 0.3f), Vector3.one * 0.7f, "Rock");
        Box(g, new Vector3(0, 0.45f, 0), new Vector3(1.4f, 0.9f, 1.2f), false);
        g.AddComponent<TrapController>();
        SavePrefab(g);

        g = Empty("WoodenBarrier");
        for (int x = -1; x <= 1; x++)
            Shape(PrimitiveType.Cylinder, "Post " + (x + 2), g.transform, new Vector3(x * 1.6f, 0.5f, 0), new Vector3(0.3f, 0.5f, 0.3f), "Wood");
        Shape(PrimitiveType.Cube, "Rail Top", g.transform, new Vector3(0, 0.75f, 0), new Vector3(3.8f, 0.22f, 0.2f), "Path");
        Shape(PrimitiveType.Cube, "Rail Bottom", g.transform, new Vector3(0, 0.35f, 0), new Vector3(3.8f, 0.22f, 0.2f), "Path");
        Box(g, new Vector3(0, 0.45f, 0), new Vector3(3.8f, 0.9f, 0.3f), false);
        g.AddComponent<TrapController>();
        SavePrefab(g);

        g = Empty("SpikeTrap");
        Shape(PrimitiveType.Cube, "Trap Base", g.transform, new Vector3(0, 0.04f, 0), new Vector3(2.4f, 0.08f, 1.8f), "Dark");
        for (int x = -2; x <= 2; x++)
            for (int z = -1; z <= 1; z += 2)
                MeshObject("Cone", "Spike " + (x + 3) + (z < 0 ? "A" : "B"), g.transform,
                           new Vector3(x * 0.45f, 0.08f, z * 0.4f), new Vector3(0.35f, 0.5f, 0.35f), "Spike");
        Box(g, new Vector3(0, 0.3f, 0), new Vector3(2.3f, 0.5f, 1.6f), true);
        g.AddComponent<TrapController>();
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

        g = Empty("TempleGuardian");   // a stone golem, same script as the boar
        e = g.transform;
        Shape(PrimitiveType.Cube, "Body", e, new Vector3(0, 0.7f, 0), new Vector3(0.9f, 0.9f, 0.7f), "StoneDark");
        Shape(PrimitiveType.Cube, "Head", e, new Vector3(0, 1.4f, 0), new Vector3(0.55f, 0.45f, 0.5f), "Stone");
        for (int x = -1; x <= 1; x += 2)
        {
            string side = x < 0 ? " Left" : " Right";
            Shape(PrimitiveType.Sphere, "Eye" + side, e, new Vector3(x * 0.13f, 1.43f, 0.26f), Vector3.one * 0.13f, "EyeRed");
            Shape(PrimitiveType.Cube, "Arm" + side, e, new Vector3(x * 0.62f, 0.7f, 0), new Vector3(0.28f, 0.9f, 0.3f), "Stone");
            Shape(PrimitiveType.Cube, "Leg" + side, e, new Vector3(x * 0.25f, 0.15f, 0), new Vector3(0.3f, 0.3f, 0.4f), "Stone");
        }
        Box(g, new Vector3(0, 0.7f, 0), new Vector3(1.3f, 1.4f, 0.8f), true);
        g.AddComponent<Rigidbody>().isKinematic = true;
        g.AddComponent<EnemyPatrol>();
        SavePrefab(g);

        g = Empty("SwingingLog");
        Shape(PrimitiveType.Cylinder, "Log", g.transform, Vector3.zero, new Vector3(0.9f, 1.4f, 0.9f), "Wood")
            .transform.localEulerAngles = new Vector3(0, 0, 90);
        for (int x = -1; x <= 1; x++)
            Shape(PrimitiveType.Cylinder, "Iron Band " + (x + 2), g.transform, new Vector3(x, 0, 0), new Vector3(1f, 0.08f, 1f), "Spike")
                .transform.localEulerAngles = new Vector3(0, 0, 90);
        Box(g, Vector3.zero, new Vector3(2.8f, 0.9f, 0.9f), true);
        g.AddComponent<Rigidbody>().isKinematic = true;
        g.AddComponent<TrapController>();
        g.AddComponent<MovingObstacle>();
        SavePrefab(g);

        g = Empty("Checkpoint");
        Shape(PrimitiveType.Cylinder, "Flag Pole", g.transform, new Vector3(-4.5f, 1.4f, 0), new Vector3(0.15f, 1.4f, 0.15f), "Wood");
        Checkpoint point = g.AddComponent<Checkpoint>();
        point.flag = Shape(PrimitiveType.Cube, "Flag Cloth", g.transform, new Vector3(-3.9f, 2.4f, 0), new Vector3(1.1f, 0.7f, 0.08f), "Red")
            .GetComponent<Renderer>();
        point.spawnPoint = Empty("Spawn Point", g.transform, new Vector3(0, 0.1f, 0)).transform;
        point.activeMaterial = Mat("Green");
        Box(g, new Vector3(0, 2, 0), new Vector3(12, 4, 1.5f), true);
        SavePrefab(g);

        g = Empty("Door");
        DoorController door = g.AddComponent<DoorController>();
        door.panel = Empty("Door Panel", g.transform).transform;
        Shape(PrimitiveType.Cube, "Door Slab", door.panel, new Vector3(0, 2, 0), new Vector3(6, 4, 0.6f), "Wood", true);
        for (int i = -2; i <= 2; i++)
            Shape(PrimitiveType.Cube, "Door Bar " + (i + 3), door.panel, new Vector3(i * 1.1f, 2, -0.33f), new Vector3(0.2f, 4, 0.1f), "Dark");
        for (int x = -1; x <= 1; x += 2)
            Shape(PrimitiveType.Cube, x < 0 ? "Wall Left" : "Wall Right", g.transform, new Vector3(x * 4.75f, 2, 0), new Vector3(3.5f, 4, 1), "Stone", true);
        Box(g, new Vector3(0, 1.5f, -1.5f), new Vector3(6, 3, 2.4f), true);
        SavePrefab(g);

        g = Empty("TreasureChest");
        ChestController chest = g.AddComponent<ChestController>();
        Shape(PrimitiveType.Cube, "Chest Box", g.transform, new Vector3(0, 0.45f, 0), new Vector3(1.8f, 0.9f, 1.1f), "Hat", true);
        Shape(PrimitiveType.Cube, "Chest Lock", g.transform, new Vector3(0, 0.7f, -0.58f), new Vector3(0.3f, 0.35f, 0.08f), "Gold");
        chest.lid = Empty("Lid Hinge", g.transform, new Vector3(0, 0.9f, 0.55f)).transform;
        Shape(PrimitiveType.Cube, "Lid", chest.lid, new Vector3(0, 0.15f, -0.55f), new Vector3(1.9f, 0.3f, 1.15f), "Wood");
        Shape(PrimitiveType.Cube, "Lid Band", chest.lid, new Vector3(0, 0.32f, -0.55f), new Vector3(0.25f, 0.08f, 1.18f), "Gold");
        GameObject loot = Empty("Treasure Inside", g.transform, new Vector3(0, 0.3f, 0));
        Shape(PrimitiveType.Sphere, "Gold Pile", loot.transform, new Vector3(0, 0.4f, 0), new Vector3(1.3f, 0.5f, 0.8f), "Gold");
        MeshObject("Gem", "Big Jewel", loot.transform, new Vector3(0, 0.9f, 0), Vector3.one * 0.7f, "Gem");
        chest.treasure = loot;
        loot.SetActive(false);
        Box(g, new Vector3(0, 1, -1), new Vector3(3, 2, 2.5f), true);
        SavePrefab(g);

        g = Empty("Lever");
        Lever lever = g.AddComponent<Lever>();
        Shape(PrimitiveType.Cube, "Lever Base", g.transform, new Vector3(0, 0.2f, 0), new Vector3(0.9f, 0.4f, 0.9f), "StoneDark", true);
        lever.handle = Empty("Handle", g.transform, new Vector3(0, 0.4f, 0)).transform;
        lever.handle.localEulerAngles = new Vector3(-40, 0, 0);
        Shape(PrimitiveType.Cylinder, "Handle Rod", lever.handle, new Vector3(0, 0.55f, 0), new Vector3(0.12f, 0.55f, 0.12f), "Spike");
        Shape(PrimitiveType.Sphere, "Handle Knob", lever.handle, new Vector3(0, 1.15f, 0), Vector3.one * 0.35f, "Red");
        Box(g, new Vector3(0, 1, 0), new Vector3(2.2f, 2, 2.2f), true);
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
                if (z > 97 && z < 115 && to > 100) continue;   // no trees floating on the river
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

    // Spawns one prefab at each position and numbers them
    static void SpawnMany(string prefab, Transform parent, string name, params Vector3[] spots)
    {
        for (int i = 0; i < spots.Length; i++)
            Spawn(prefab, parent, name + " " + (parent.childCount + 1), spots[i]);
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    static void Floor(Transform parent, string name, float from, float to, string floorMat, string pathMat)
    {
        Ground(parent, name, from, to);
        Transform g = parent.Find(name);
        g.Find("Grass Floor").GetComponent<Renderer>().sharedMaterial = Mat(floorMat);
        g.Find("Dirt Path").GetComponent<Renderer>().sharedMaterial = Mat(pathMat);
    }

    // River or lava: water you fall into
    static void Hazard(Transform parent, string name, float from, float to, string mat)
    {
        float length = to - from;
        GameObject g = Empty(name, parent, V(0, -1.5f, (from + to) / 2));
        Shape(PrimitiveType.Cube, "Surface", g.transform, V(0, 0.3f, 0), V(40, 0.2f, length), mat);
        Box(g, Vector3.zero, V(40, 1, length), true);
        g.AddComponent<TrapController>().sendToCheckpoint = true;
    }

    static void BuildTemple(Transform env)
    {
        Transform temple = Empty("Ancient Temple", env).transform;
        int n = 1;
        for (float z = 154; z < 240; z += 8, n++)
            for (int x = -1; x <= 1; x += 2)
            {
                string name = (x < 0 ? " L" : " R") + n;
                Shape(PrimitiveType.Cylinder, "Pillar" + name, temple, V(x * 7.2f, 3, z), V(1.2f, 3, 1.2f), "Stone");
                Shape(PrimitiveType.Cube, "Pillar Cap" + name, temple, V(x * 7.2f, 6.2f, z), V(1.8f, 0.5f, 1.8f), "StoneDark");
                Shape(PrimitiveType.Cube, "Temple Wall" + name, temple, V(x * 8.5f, 2, z + 4), V(1, 4, 8), "StoneDark");
                Shape(PrimitiveType.Sphere, "Torch Flame" + name, temple, V(x * 6.4f, 3.2f, z), V(0.35f, 0.6f, 0.35f), "Lava");
                if (n % 2 == 1)
                {
                    Light torch = Empty("Torch Light" + name, temple, V(x * 5.8f, 3.2f, z)).AddComponent<Light>();
                    torch.color = Hex("FF9A3C");
                    torch.range = 9;
                    torch.intensity = 2;
                }
            }
        for (int step = 0; step < 4; step++)   // stepped pyramid behind the final chest
            Shape(PrimitiveType.Cube, "Pyramid Step " + (step + 1), temple, V(0, 1 + step * 2, 246), V(22 - step * 5, 2, 10 - step * 2), "Stone");
    }

    static void CaveArch(Transform parent, string name, float z)
    {
        Transform arch = Empty(name, parent, V(0, 0, z)).transform;
        for (int x = -1; x <= 1; x += 2)
            Shape(PrimitiveType.Sphere, x < 0 ? "Boulder Left" : "Boulder Right", arch, V(x * 8, 2.5f, 0), V(4, 8, 5), "Rock");
        Shape(PrimitiveType.Sphere, "Boulder Top", arch, V(0, 9, 0), V(19, 3, 5), "Rock");
    }

    // ---------------------------------------------------------------- gameplay scene
    static void CreateGameplay()
    {
        Camera cam = NewScene(new Vector3(0, 7, -8), new Vector3(32, 0, 0));

        Transform env = Empty("Environment").transform;
        Floor(env, "Area 1 Ground", -14, 70, "Grass", "Path");
        Floor(env, "Area 2 Ground South", 70, 100, "DarkGrass", "Path");
        Floor(env, "Area 2 Ground North", 114, 150, "DarkGrass", "Path");
        Floor(env, "Area 3 Floor South", 150, 196, "StoneDark", "Stone");
        Floor(env, "Area 3 Floor North", 208, 260, "StoneDark", "Stone");
        Forest(env, -10, 148);
        BuildTemple(env);
        CaveArch(env, "Cave Entrance", 142);

        Transform bridge = Empty("Wooden Bridge", env).transform;
        Box(Empty("Bridge Deck Collider", bridge), V(0, -0.15f, 107), V(3, 0.3f, 14), false);
        for (int i = 0; i < 17; i++)
            Shape(PrimitiveType.Cube, "Plank " + (i + 1), bridge, V(0, -0.12f, 100.42f + i * 0.823f), V(3, 0.25f, 0.72f), "Wood");

        Transform stones = Empty("Stepping Stones", env).transform;
        float[] stoneX = { 0, 1.5f, -0.5f };
        for (int i = 0; i < 3; i++)
            Shape(PrimitiveType.Cube, "Stepping Stone " + (i + 1), stones, V(stoneX[i], -1, 198.2f + i * 3.8f), V(3, 2, 2.4f), "Stone", true);

        Transform walls = Empty("Boundary Walls (invisible)", env).transform;
        Box(Empty("Wall Left", walls), V(-6.5f, 3, 115), V(0.5f, 14, 250), false);
        Box(Empty("Wall Right", walls), V(6.5f, 3, 115), V(0.5f, 14, 250), false);
        Box(Empty("Wall Back", walls), V(0, 3, -6), V(13, 14, 0.5f), false);
        Box(Empty("Wall Front", walls), V(0, 3, 238), V(13, 14, 0.5f), false);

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
        PlayerHealth health = player.AddComponent<PlayerHealth>();
        health.animator = animator;
        CameraFollow follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;
        follow.offset = V(0, 7, -8);

        // ----- collectibles -----
        Transform items = Empty("Collectibles").transform;
        Transform coins = Empty("Coins", items).transform;
        foreach (float start in new[] { 3f, 28f, 50f, 78f, 122f, 156f, 212f })
            for (int i = 0; i < 4; i++)
                SpawnMany("Coin", coins, "Coin", V(start % 3 - 1, 0.9f, start + i * 1.8f));
        Transform gems = Empty("Gems", items).transform;
        SpawnMany("Gem", gems, "Gem", V(-4,1,14), V(0,2.4f,24), V(4,1,40), V(-4,1,58), V(4,1,84), V(0,1,104),
                  V(0,1,110), V(-4,1,130), V(4,1,141), V(-4,1,164), V(4,1,190), V(1.5f,1.4f,202), V(-4,1,220), V(4,1,224));
        Transform keys = Empty("Keys", items).transform;
        SpawnMany("Key", keys, "Key", V(4.2f,2.3f,48), V(-4,1,138), V(0,1,222));
        Shape(PrimitiveType.Cube, "Key Ledge", env, V(4.2f, 0.5f, 48), V(2.5f, 1, 2.5f), "Rock", true);
        Transform health2 = Empty("Health Pickups", items).transform;
        SpawnMany("HealthPickup", health2, "Health Pickup", V(-4,1,92), V(4,1,118), V(-4,1,188));

        // ----- obstacles -----
        Transform obstacles = Empty("Obstacles").transform;
        SpawnMany("Rock", obstacles, "Rock", V(0,0,12), V(-3,0,20), V(2,0,44), V(-2,0,88), V(3,0,126));
        SpawnMany("WoodenBarrier", obstacles, "Wooden Barrier", V(0,0,24), V(2,0,55), V(-2,0,124));
        SpawnMany("SpikeTrap", obstacles, "Spike Trap", V(0,0,36), V(-2,0,80), V(2,0,96), V(0,0,132), V(-3,0,193), V(3,0,193), V(0,0,216));
        SpawnMany("SwingingLog", obstacles, "Swinging Log", V(0,0.7f,86), V(0,0.7f,128), V(0,0.7f,213), V(0,0.7f,219));
        Hazard(obstacles, "River", 100, 114, "Water");
        Hazard(obstacles, "Lava Pit", 196, 208, "Lava");

        // ----- enemies -----
        Transform enemies = Empty("Enemies").transform;
        SpawnMany("JungleEnemy", enemies, "Wild Boar", V(0,0,32), V(0,0,76), V(0,0,94), V(-1,0,136));
        SpawnMany("TempleGuardian", enemies, "Temple Guardian", V(0,0,160), V(0,0,192), V(0,0,225));

        // ----- interactables -----
        Transform interactables = Empty("Interactables").transform;
        Door(interactables, "Gate 1 Jungle", 66, 1, false);
        Door(interactables, "Gate 2 Temple", 148, 2, false);
        DoorController puzzleDoor = Door(interactables, "Gate 3 Puzzle", 182, 0, true);

        LeverPuzzle puzzle = Empty("Lever Puzzle", interactables).AddComponent<LeverPuzzle>();
        puzzle.door = puzzleDoor;
        puzzle.levers = new Lever[3];
        string[] colors = { "Red", "Green", "Blue" };
        for (int i = 0; i < 3; i++)
        {
            Lever lever = Spawn("Lever", puzzle.transform, colors[i] + " Lever", V((i - 1) * 3.8f, 0, 173)).GetComponent<Lever>();
            lever.leverNumber = i + 1;
            lever.puzzle = puzzle;
            lever.handle.Find("Handle Knob").GetComponent<Renderer>().sharedMaterial = Mat(colors[i]);
            puzzle.levers[i] = lever;
        }
        // The clue: jewels above the gate, left to right, match correctOrder {2,1,3}
        string[] clue = { "Green", "Red", "Blue" };
        for (int i = 0; i < 3; i++)
            MeshObject("Gem", "Clue Jewel " + (i + 1), puzzle.transform, V((i - 1) * 1.6f, 4.9f, 182), Vector3.one * 0.9f, clue[i]);

        ChestController bonus = Spawn("TreasureChest", interactables, "Bonus Chest", V(-4, 0, 62)).GetComponent<ChestController>();
        bonus.requiredKeys = 1;
        ChestController final = Spawn("TreasureChest", interactables, "Lost Treasure Chest", V(0, 0, 232)).GetComponent<ChestController>();
        final.requiredKeys = 3;
        final.requiredGems = 8;
        final.reward = 500;
        final.isFinalChest = true;
        final.transform.localScale = Vector3.one * 1.4f;

        // ----- checkpoints -----
        Transform checkpoints = Empty("Checkpoints").transform;
        Point(checkpoints, "Checkpoint 1 Dangerous Jungle", 71, "Cross the river and find the Temple Key (2nd key)");
        Point(checkpoints, "Checkpoint 2 River", 117, "Find the Temple Key past the boars, then open the temple gate");
        Point(checkpoints, "Checkpoint 3 Temple", 153, "Solve the lever puzzle: copy the jewel colours, left to right");
        Point(checkpoints, "Checkpoint 4 Inner Temple", 185, "Get the last key. Open the Lost Treasure (3 keys, 8 gems)");

        // ----- managers -----
        Transform managers = Empty("Game Managers").transform;
        Empty("Game Manager", managers).AddComponent<GameManager>();
        CheckpointManager respawns = Empty("Checkpoint Manager", managers).AddComponent<CheckpointManager>();
        respawns.player = controller;
        respawns.health = health;
        respawns.animator = animator;
        CreateAudio();

        // ----- UI -----
        RectTransform canvas = CreateCanvas(managers);
        UIManager ui = canvas.gameObject.AddComponent<UIManager>();
        RectTransform hud = Stretch("HUD", canvas);

        Image stats = Panel("Stats Box", hud, "0F2E1CDD");
        Place(stats.rectTransform, new Vector2(0, 1), new Vector2(25, -25), new Vector2(390, 230));
        ui.hearts = new Image[8];
        for (int i = 0; i < 8; i++)
            ui.hearts[i] = Icon("Heart " + (i + 1), stats.transform, "Heart", new Vector2(18 + i * 45, -14), 42);
        ui.livesText = HudText("Lives Text", stats.transform, "Lives: 3", new Vector2(20, -62), "FFFFFF");
        ui.scoreText = HudText("Score Text", stats.transform, "Score: 0", new Vector2(20, -112), "FFD866");
        Icon("Coin Icon", stats.transform, "Coin", new Vector2(18, -172), 40);
        ui.coinText = HudText("Coin Text", stats.transform, "0", new Vector2(66, -168), "FFFFFF");
        Icon("Gem Icon", stats.transform, "Gem", new Vector2(142, -172), 40);
        ui.gemText = HudText("Gem Text", stats.transform, "0", new Vector2(190, -168), "FFFFFF");
        Icon("Key Icon", stats.transform, "Key", new Vector2(252, -172), 40);
        ui.keyText = HudText("Key Text", stats.transform, "0 / 3", new Vector2(300, -168), "FFFFFF");

        Image goal = Panel("Objective Box", hud, "0F2E1CDD");
        Place(goal.rectTransform, new Vector2(0.5f, 1), new Vector2(60, -25), new Vector2(980, 70));
        ui.objectiveText = Label("Objective Text", goal.transform, "Find the key on the rock, then open the gate (E)", 30, "BFF5A0", 0, 960);

        ui.messageText = Label("Message Text", hud, "", 46, "FFF4C2", 300, 1500);
        ui.promptText = Label("Prompt Text", hud, "", 42, "FFFFFF", -300, 1200);
        Button pause = UIButton("Pause Button", hud, "Pause", Vector2.zero, ui.Pause);
        Place((RectTransform)pause.transform, new Vector2(1, 1), new Vector2(-25, -25), new Vector2(220, 70));
        Label("Controls Hint", hud, "WASD: Move   Shift: Sprint   Space: Jump   E: Interact   Esc: Pause", 28, "FFFFFF", -500, 1400);

        RectTransform pausePanel = Overlay("Pause Panel", canvas);
        Label("Pause Title", pausePanel, "PAUSED", 90, "FFD866", 240);
        UIButton("Resume Button", pausePanel, "Resume", new Vector2(0, 60), ui.Resume);
        UIButton("Restart Button", pausePanel, "Restart", new Vector2(0, -70), ui.Restart);
        UIButton("Main Menu Button", pausePanel, "Main Menu", new Vector2(0, -200), ui.GoToMainMenu);
        ui.pausePanel = pausePanel.gameObject;
        pausePanel.gameObject.SetActive(false);

        Save(1);
    }

    static DoorController Door(Transform parent, string name, float z, int keys, bool byPuzzle)
    {
        DoorController door = Spawn("Door", parent, name, V(0, 0, z)).GetComponent<DoorController>();
        door.requiredKeys = keys;
        door.openedByPuzzle = byPuzzle;
        return door;
    }

    static void Point(Transform parent, string name, float z, string objective)
    {
        Spawn("Checkpoint", parent, name, V(0, 0, z)).GetComponent<Checkpoint>().objective = objective;
    }

    static Image Icon(string name, Transform parent, string sprite, Vector2 position, float size)
    {
        Image image = Panel(name, parent, "FFFFFFFF");
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/" + sprite + ".png");
        Place(image.rectTransform, new Vector2(0, 1), position, new Vector2(size, size));
        return image;
    }

    static Text HudText(string name, Transform parent, string content, Vector2 position, string hex)
    {
        Text text = Label(name, parent, content, 34, hex, 0);
        Place(text.rectTransform, new Vector2(0, 1), position, new Vector2(content.Length > 5 ? 340 : 90, 48));
        text.alignment = TextAnchor.MiddleLeft;
        return text;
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
        a.doorSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Door.wav");
        a.checkpointSound = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Checkpoint.wav");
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
        Label("Subtitle Text", main, "The Lost Treasure", 60, "BFF5A0", 190);
        UIButton("Play Button", main, "Play", new Vector2(0, 40), menu.Play);
        UIButton("Instructions Button", main, "Instructions", new Vector2(0, -90), menu.ShowInstructions);
        UIButton("Exit Button", main, "Exit", new Vector2(0, -220), menu.ExitGame);

        RectTransform help = Overlay("Instructions Panel", canvas);
        Label("Instructions Title", help, "HOW TO PLAY", 80, "FFD866", 330);
        Text body = Label("Instructions Text", help,
            "W / S: Forward / Backward     A / D: Left / Right\n" +
            "Space: Jump     Left Shift: Sprint\nE: Interact (gates, chests, levers)     Esc: Pause / Resume\n\n" +
            "Collect keys to open gates. Flags save your progress.\n" +
            "Avoid spikes, logs, the river and lava. Jump on enemies to defeat them.\n" +
            "Find 3 keys and 8 gems to open the Lost Treasure.", 38, "FFFFFF", 0, 1500);
        body.rectTransform.sizeDelta = new Vector2(1500, 460);
        UIButton("Back Button", help, "Back", new Vector2(0, -330), menu.ShowMenu);

        menu.menuPanel = main.gameObject;
        menu.instructionsPanel = help.gameObject;
        help.gameObject.SetActive(false);
        Save(0);
    }

    static void CreateResult()
    {
        MenuBackground();
        RectTransform canvas = CreateCanvas(Empty("Game Managers").transform);
        ResultScreen result = canvas.gameObject.AddComponent<ResultScreen>();
        RectTransform panel = Overlay("Result Panel", canvas, "08200FBB");
        result.titleText = Label("Result Title Text", panel, "RESULT", 96, "FFD866", 260, 1600);
        result.detailsText = Label("Result Details Text", panel, "Score: 0", 50, "FFFFFF", 90);
        result.detailsText.rectTransform.sizeDelta = new Vector2(1300, 240);
        result.restartButtonText = UIButton("Restart Button", panel, "Play Again", new Vector2(0, -100), result.Restart)
            .GetComponentInChildren<Text>();
        UIButton("Main Menu Button", panel, "Main Menu", new Vector2(0, -230), result.GoToMainMenu);
        Save(2);
    }

    // Keeps the changes made to prefab copies, then saves the scene
    static void Save(int index)
    {
        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (!PrefabUtility.IsPartOfPrefabInstance(t)) continue;
                PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);
                foreach (Component c in t.GetComponents<Component>())
                    PrefabUtility.RecordPrefabInstancePropertyModifications(c);
            }
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePaths[index]);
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
