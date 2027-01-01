using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SungToolkit.Editor;

// Run in an empty disposable project after importing the release package.
public static class FirstScan
{
    public static void Run()
    {
        if (!File.Exists("DisposableCleanerTest")) throw new Exception("Disposable projects only");
        var dir = "Assets/FirstScan" + Guid.NewGuid().ToString("N");
        Directory.CreateDirectory(dir);
        var a = dir + "/A.txt";
        var b = dir + "/B.txt";
        var c = dir + "/C.txt";
        File.WriteAllText(a, "SUN1");
        File.Copy(a, b);
        File.WriteAllText(c, "SUN2");
        AssetDatabase.Refresh();

        var window = ScriptableObject.CreateInstance<DuplicateScannerWindow>();
        try
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var type = window.GetType();
            type.GetMethod("Scan", flags).Invoke(window, null);
            var results = (IEnumerable)type.GetField("groups", flags).GetValue(window);
            int hits = 0;
            foreach (var group in results)
            {
                var paths = (List<string>)group.GetType().GetField("Paths").GetValue(group);
                if (!paths.Contains(a) && !paths.Contains(b)) continue;
                if (!paths.Contains(a) || !paths.Contains(b) || paths.Contains(c))
                    throw new Exception("Incorrect duplicate group");
                hits++;
            }
            if (hits != 1) throw new Exception("Expected one group containing A and B");
            if (File.ReadAllText(a) != "SUN1" || File.ReadAllText(b) != "SUN1" || File.ReadAllText(c) != "SUN2")
                throw new Exception("Fixture contents changed");
            Debug.Log("FIRST SCAN PASS");
        }
        finally { UnityEngine.Object.DestroyImmediate(window); }
    }
}
