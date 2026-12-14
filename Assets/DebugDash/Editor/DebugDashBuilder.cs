using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Constrói o projeto automaticamente: configura os sprites, cria as animações (Animator) e as cenas (Menu + 3 fases).
public static class DebugDashBuilder
{
    const string SPRITES = "Assets/DebugDash/Resources/Sprites";
    const string ANIM = "Assets/DebugDash/Resources/Animations";
    const string SCENES = "Assets/DebugDash/Scenes";

    [MenuItem("Debug Dash/1 - Construir Jogo")]
    public static void Build()
    {
        Directory.CreateDirectory(ANIM);
        Directory.CreateDirectory(SCENES);
        AssetDatabase.Refresh();

        ConfigureSprites();
        CreateAnimations();
        CreateScenes();
        ConfigurePlayerSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(SCENES + "/Menu.unity");
        EditorUtility.DisplayDialog("Debug Dash", "Jogo construído com sucesso!\n\nAgora clique no menu: Debug Dash > 2 - Jogar", "OK");
    }

    [MenuItem("Debug Dash/2 - Jogar")]
    public static void Play()
    {
        if (!File.Exists(SCENES + "/Menu.unity"))
        {
            EditorUtility.DisplayDialog("Debug Dash", "Primeiro use: Debug Dash > 1 - Construir Jogo", "OK");
            return;
        }
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        EditorSceneManager.OpenScene(SCENES + "/Menu.unity");
        EditorApplication.isPlaying = true;
    }

    // ---------- Sprites ----------
    static void ConfigureSprites()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new string[] { SPRITES });
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) continue;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 32;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            TextureImporterSettings s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            imp.SetTextureSettings(s);
            imp.SaveAndReimport();
        }
    }

    static Sprite LoadSprite(string name)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES + "/" + name + ".png");
        if (s == null) Debug.LogError("Sprite não encontrado: " + name);
        return s;
    }

    // ---------- Animações ----------
    static AnimationClip MakeClip(string name, string[] frames, float fps, bool loop)
    {
        string path = ANIM + "/" + name + ".anim";
        AssetDatabase.DeleteAsset(path);
        AnimationClip clip = new AnimationClip();
        clip.name = name;
        clip.frameRate = fps;

        EditorCurveBinding binding = new EditorCurveBinding();
        binding.type = typeof(SpriteRenderer);
        binding.path = "";
        binding.propertyName = "m_Sprite";

        int extra = loop ? 1 : 0;
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length + extra];
        for (int i = 0; i < frames.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe();
            keys[i].time = i / fps;
            keys[i].value = LoadSprite(frames[i]);
        }
        if (loop)
        {
            keys[frames.Length] = new ObjectReferenceKeyframe();
            keys[frames.Length].time = frames.Length / fps;
            keys[frames.Length].value = LoadSprite(frames[0]);
        }
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static AnimatorState AddState(AnimatorStateMachine sm, string name, AnimationClip clip)
    {
        AnimatorState st = sm.AddState(name);
        st.motion = clip;
        return st;
    }

    static AnimatorStateTransition AnyTo(AnimatorStateMachine sm, AnimatorState to)
    {
        AnimatorStateTransition t = sm.AddAnyStateTransition(to);
        t.hasExitTime = false;
        t.hasFixedDuration = true;
        t.duration = 0f;
        t.canTransitionToSelf = false;
        return t;
    }

    static void CreateAnimations()
    {
        AnimationClip idle = MakeClip("Player_Idle", new string[] { "player_idle0", "player_idle1" }, 2f, true);
        AnimationClip run = MakeClip("Player_Run", new string[] { "player_run0", "player_run1", "player_run2", "player_run3" }, 10f, true);
        AnimationClip jump = MakeClip("Player_Jump", new string[] { "player_jump0" }, 1f, false);
        AnimationClip climb = MakeClip("Player_Climb", new string[] { "player_climb0", "player_climb1" }, 6f, true);
        AnimationClip walk = MakeClip("Enemy_Walk", new string[] { "enemy_walk0", "enemy_walk1" }, 4f, true);

        // Controlador do jogador
        string pPath = ANIM + "/Player.controller";
        AssetDatabase.DeleteAsset(pPath);
        AnimatorController pc = AnimatorController.CreateAnimatorControllerAtPath(pPath);
        pc.AddParameter("Speed", AnimatorControllerParameterType.Float);
        pc.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        pc.AddParameter("Climbing", AnimatorControllerParameterType.Bool);
        AnimatorStateMachine sm = pc.layers[0].stateMachine;
        AnimatorState sIdle = AddState(sm, "Idle", idle);
        AnimatorState sRun = AddState(sm, "Run", run);
        AnimatorState sJump = AddState(sm, "Jump", jump);
        AnimatorState sClimb = AddState(sm, "Climb", climb);
        sm.defaultState = sIdle;

        AnimatorStateTransition t = AnyTo(sm, sClimb);
        t.AddCondition(AnimatorConditionMode.If, 0f, "Climbing");

        t = AnyTo(sm, sJump);
        t.AddCondition(AnimatorConditionMode.IfNot, 0f, "Climbing");
        t.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");

        t = AnyTo(sm, sRun);
        t.AddCondition(AnimatorConditionMode.IfNot, 0f, "Climbing");
        t.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        t.AddCondition(AnimatorConditionMode.Greater, 0.3f, "Speed");

        t = AnyTo(sm, sIdle);
        t.AddCondition(AnimatorConditionMode.IfNot, 0f, "Climbing");
        t.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        t.AddCondition(AnimatorConditionMode.Less, 0.3f, "Speed");

        // Controlador do inimigo
        string ePath = ANIM + "/Enemy.controller";
        AssetDatabase.DeleteAsset(ePath);
        AnimatorController ec = AnimatorController.CreateAnimatorControllerAtPath(ePath);
        AnimatorStateMachine esm = ec.layers[0].stateMachine;
        AnimatorState sWalk = AddState(esm, "Walk", walk);
        esm.defaultState = sWalk;

        EditorUtility.SetDirty(pc);
        EditorUtility.SetDirty(ec);
        AssetDatabase.SaveAssets();
    }

    // ---------- Cenas ----------
    static GameObject MakeCamera()
    {
        GameObject cg = new GameObject("Main Camera");
        cg.tag = "MainCamera";
        Camera cam = cg.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.11f);
        cg.AddComponent<AudioListener>();
        cg.transform.position = new Vector3(0f, 0f, -10f);
        return cg;
    }

    static void CreateScenes()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        MakeCamera();
        new GameObject("Menu").AddComponent<MenuController>();
        EditorSceneManager.SaveScene(scene, SCENES + "/Menu.unity");

        for (int i = 1; i <= 3; i++)
        {
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MakeCamera();
            GameObject lv = new GameObject("LevelBuilder");
            LevelBuilder lb = lv.AddComponent<LevelBuilder>();
            lb.levelIndex = i;
            EditorSceneManager.SaveScene(scene, SCENES + "/Level" + i + ".unity");
        }

        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(SCENES + "/Menu.unity", true),
            new EditorBuildSettingsScene(SCENES + "/Level1.unity", true),
            new EditorBuildSettingsScene(SCENES + "/Level2.unity", true),
            new EditorBuildSettingsScene(SCENES + "/Level3.unity", true)
        };
    }

    static void ConfigurePlayerSettings()
    {
        PlayerSettings.productName = "Debug Dash";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
    }
}
