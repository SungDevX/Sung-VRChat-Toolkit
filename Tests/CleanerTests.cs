using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SungToolkit.Editor;

public static class CleanerTests
{
    static void Block(Action action, string expected)
    {
        try { action(); }
        catch (InvalidOperationException e) when (e.Message.Contains(expected)) { return; }
        throw new Exception("Expected refusal: " + expected);
    }

    public static void Run()
    {
        if (!File.Exists("DisposableCleanerTest")) throw new Exception("Disposable projects only");
        string dir = "Assets/Test" + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(dir + "/Resources");
        string p = dir + "/image.png", special = dir + "/Resources/image.png";
        var bytes = new Texture2D(4, 4).EncodeToPNG();
        File.WriteAllBytes(p, bytes);
        File.WriteAllBytes(special, bytes);
        AssetDatabase.Refresh();
        Block(() => CleanerBackup.Create("Assets/../image.png"), "Unsupported");
        Block(CleanerBackup.Create(special).Trash, "Protected");
        var b = CleanerBackup.Create(p);
        Block(b.Restore, "in use");
        var material = new Material(Shader.Find("Unlit/Texture"));
        material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(p);
        AssetDatabase.CreateAsset(material, dir + "/ref.mat");
        AssetDatabase.SaveAssets();
        Block(b.Trash, "Referenced");
        foreach (var type in new[]{typeof(ProjectCleanerWindow), typeof(DuplicateScannerWindow), typeof(DependencyAnalyzerWindow)})
        {
            var window = ScriptableObject.CreateInstance(type);
            type.GetMethod("Scan", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(window, null);
            string status = (string)type.GetField("status", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(window);
            Debug.Log(type.Name + ": " + status);
            if (status.Contains("Error") || status.Contains("Cancel")) throw new Exception(status);
            UnityEngine.Object.DestroyImmediate(window);
        }
        SceneAudit.Audit();
        material.mainTexture = null;
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssets();
        b.Trash();
        if (File.Exists(p) || File.Exists(p + ".meta")) throw new Exception("Removal failed");
        b.Restore();
        Block(b.Restore, "in use");
        File.AppendAllText(b.folder + "/data", "corrupt");
        Block(b.Trash, "verification failed");
        Debug.Log("CLEANER PASS");
    }
}
