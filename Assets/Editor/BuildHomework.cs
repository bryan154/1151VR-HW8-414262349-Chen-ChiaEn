using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Linq;

public static class BuildHomework
{
    const string Art = "Assets/Art/";
    static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");
    static GameObject Picture(string name, string art, float x, float y, int order)
    {
        var go = new GameObject(name, typeof(SpriteRenderer));
        go.transform.position = new Vector3(x, y, 0);
        var renderer = go.GetComponent<SpriteRenderer>();
        renderer.sprite = Sprite(art);
        renderer.sortingOrder = order;
        return go;
    }
    static ClimbCamera CameraRig()
    {
        var go = new GameObject("Main Camera", typeof(Camera), typeof(ClimbCamera));
        go.tag = "MainCamera";
        go.transform.position = new Vector3(0, 2.6f, -10);
        var camera = go.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.12f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.035f, 0.06f, 0.11f);
        return go.GetComponent<ClimbCamera>();
    }
    static AnimationClip Clip(string name, string[] frames)
    {
        var clip = new AnimationClip { frameRate = 9 };
        var keys = frames.Concat(new[] { frames[frames.Length-1] }).Select((s,i) =>
            new ObjectReferenceKeyframe { time = i/9f, value = Sprite(s) }).ToArray();
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, "Assets/Animation/" + name + ".anim");
        return clip;
    }
    public static void Create()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[]{Art.TrimEnd('/')}))
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        var controller = AnimatorController.CreateAnimatorControllerAtPath("Assets/Animation/Cat.controller");
        controller.AddParameter("Walking", AnimatorControllerParameterType.Bool);
        var idle = controller.AddMotion(Clip("Idle", new[]{"cat"}));
        var walk = controller.AddMotion(Clip("Walk", new[]{"cat_walk1","cat_walk2","cat_walk3"}));
        var move = idle.AddTransition(walk);
        move.hasExitTime = false; move.duration = 0;
        move.AddCondition(AnimatorConditionMode.If, 0, "Walking");
        var stop = walk.AddTransition(idle);
        stop.hasExitTime = false; stop.duration = 0;
        stop.AddCondition(AnimatorConditionMode.IfNot, 0, "Walking");

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var rig = CameraRig();
        var sky = Picture("Night sky","background",0,0,-10);
        sky.transform.SetParent(rig.transform, false);
        sky.transform.localPosition = new Vector3(0,0,14);
        rig.backdrop = sky.transform;
        var stars = Picture("Moon and constellations","night",0,0,-8);
        stars.transform.SetParent(rig.transform, false);
        stars.transform.localPosition = new Vector3(0,0,12);
        float[] xs = {0,1.32f,-0.48f,-1.65f,0.10f,1.62f};
        for (int i=0; i<xs.Length; i++)
        {
            var cloud = Picture("Cloud " + (i+1),"cloud",xs[i],i*1.15f-0.22f,1);
            cloud.transform.localScale = new Vector3(i==0?2f:1.30f,1,1);
            cloud.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            var box = cloud.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.20f,0.25f);
            box.offset = new Vector2(0,0.10f);
            box.usedByEffector = true;
            cloud.AddComponent<PlatformEffector2D>().surfaceArc = 160;
        }
        var player = Picture("Player","cat",0,0.55f,3);
        player.tag = "Player";
        var body = player.AddComponent<Rigidbody2D>();
        body.gravityScale = 3; body.freezeRotation = true;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var feet = player.AddComponent<CircleCollider2D>();
        feet.radius = 0.25f; feet.offset = new Vector2(0,-0.19f);
        player.AddComponent<Animator>().runtimeAnimatorController = controller;
        player.AddComponent<PlayerController>();
        rig.player = player.transform;
        var flag = Picture("Summit flag","flag",xs[5]+0.27f,5*1.15f+0.50f,2);
        flag.tag = "Finish";
        flag.AddComponent<BoxCollider2D>().isTrigger = true;
        string game = "Assets/Scenes/GameScene.unity", clear = "Assets/Scenes/ClearScene.unity";
        EditorSceneManager.SaveScene(scene,game);
        scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        rig = CameraRig(); rig.clearScreen = true;
        rig.transform.position = new Vector3(0,0,-10);
        Picture("Game Clear - click to restart","background_clear",0,0,0);
        EditorSceneManager.SaveScene(scene, clear);
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(game,true),new EditorBuildSettingsScene(clear,true)};
        PlayerSettings.productName = "Moonpost";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 460; PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.runInBackground = true;
        EditorSceneManager.OpenScene(game);
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[]{game,clear},"Builds/Moonpost.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Windows build failed: "+report.summary.result);
    }
}
