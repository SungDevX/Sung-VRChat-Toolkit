using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Install next to CleanerTests in a disposable copy only.
public static class WorldCheck
{
    private static string Hash(string path)
    {
        using (var sha = SHA256.Create())
        using (var stream = File.OpenRead(path))
            return Convert.ToBase64String(sha.ComputeHash(stream));
    }

    public static void Run()
    {
        if (!File.Exists("DisposableCleanerTest")) throw new Exception("Disposable projects only");
        var path = Environment.GetEnvironmentVariable("SUNG_TEST_SCENE") ?? "Assets/Scenes/VRCDefaultWorldScene.unity";
        var scene = EditorSceneManager.OpenScene(path);
        if (!scene.IsValid() || !scene.isLoaded) throw new Exception("Scene load failed");
        var paths = AssetDatabase.GetDependencies(scene.path, true)
            .Where(p => p.StartsWith("Assets/") && File.Exists(p)).ToArray();
        var original = paths.ToDictionary(p => p, p => Hash(p) + Hash(p + ".meta"));
        var udon = scene.GetRootGameObjects().SelectMany(o => o.GetComponentsInChildren<MonoBehaviour>(true))
            .Count(c => c && c.GetType().Name == "UdonBehaviour");
        Debug.Log($"WORLD START {EditorUserBuildSettings.activeBuildTarget} deps={paths.Length} udon={udon} dirty={scene.isDirty}");
        SungToolkit.Editor.SceneAudit.Audit();
        var timer = System.Diagnostics.Stopwatch.StartNew();
        CleanerTests.Run();
        foreach (var kv in original)
            if (Hash(kv.Key) + Hash(kv.Key + ".meta") != kv.Value)
                throw new Exception("Changed dependency " + kv.Key);
        Debug.Log($"WORLD PASS {EditorUserBuildSettings.activeBuildTarget} ms={timer.ElapsedMilliseconds}");
    }
}
