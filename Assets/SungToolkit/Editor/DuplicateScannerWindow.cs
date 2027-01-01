using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace SungToolkit.Editor
{
    public sealed class DuplicateScannerWindow : EditorWindow
    {
        private sealed class Group
        {
            public long Size;
            public List<string> Paths = new List<string>();
        }
        private readonly List<Group> groups = new List<Group>();
        private Vector2 scroll;
        private string status = "Ready / Listo";
        private int skipped;
        [MenuItem("Tools/Sung Toolkit/Duplicate Scanner")]
        public static void Open() => GetWindow<DuplicateScannerWindow>("Sung Duplicates");

        private void OnGUI()
        {
            EditorGUILayout.LabelField("SUNG PROJECT CLEANER — DUPLICATES", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Read-only SHA-256 scan of Assets. Identical bytes do not imply interchangeable Unity assets. Nothing is deleted.", MessageType.Info);
            if (GUILayout.Button("Scan / Escanear")) Scan();
            EditorGUILayout.LabelField(status, EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("Groups / Grupos", groups.Count.ToString());
            EditorGUILayout.LabelField("Skipped / Omitidos", skipped.ToString());
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (var group in groups)
            {
                EditorGUILayout.LabelField(group.Paths.Count + " files — " + group.Size + " bytes each", EditorStyles.boldLabel);
                foreach (var path in group.Paths) EditorGUILayout.LabelField(path, EditorStyles.wordWrappedLabel);
                EditorGUILayout.Space();
            }
            EditorGUILayout.EndScrollView();
        }

        private void Scan()
        {
            groups.Clear();
            skipped = 0;
            var sizes = new Dictionary<long, List<string>>();
            var pending = new Stack<string>();
            pending.Push(Application.dataPath);
            var hashes = new Dictionary<string, Group>();
            try
            {
                while (pending.Count > 0)
                {
                    var dir = pending.Pop();
                    if (EditorUtility.DisplayCancelableProgressBar("Sung Duplicates", "Indexing assets", 0f))
                    { status = "Cancelled / Cancelado"; return; }
                    try
                    {
                        if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) { skipped++; continue; }
                        foreach (var path in Directory.EnumerateFileSystemEntries(dir))
                        {
                            try
                            {
                                var attr = File.GetAttributes(path);
                                if ((attr & FileAttributes.ReparsePoint) != 0) { skipped++; continue; }
                                if ((attr & FileAttributes.Directory) != 0) { pending.Push(path); continue; }
                                if (path.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) continue;
                                var size = new FileInfo(path).Length;
                                if (size == 0) continue;
                                if (!sizes.TryGetValue(size, out var list)) sizes[size] = list = new List<string>();
                                list.Add(path);
                            }
                            catch (IOException) { skipped++; }
                            catch (UnauthorizedAccessException) { skipped++; }
                        }
                    }
                    catch (IOException) { skipped++; }
                    catch (UnauthorizedAccessException) { skipped++; }
                }
                var candidates = sizes.Where(x => x.Value.Count > 1).SelectMany(x => x.Value.Select(p => new { Path = p, Size = x.Key })).ToArray();
                using (var sha = SHA256.Create())
                {
                    var buffer = new byte[65536];
                    for (int i = 0; i < candidates.Length; i++)
                    {
                        var item = candidates[i];
                        if (EditorUtility.DisplayCancelableProgressBar("Sung Duplicates", "Hashing " + (i + 1) + "/" + candidates.Length, (float)i / candidates.Length))
                        { status = "Cancelled / Cancelado"; return; }
                        try
                        {
                            var before = File.GetLastWriteTimeUtc(item.Path);
                            using (var stream = File.Open(item.Path, FileMode.Open, FileAccess.Read, FileShare.Read))
                            {
                                if (stream.Length != item.Size) { skipped++; continue; }
                                int read;
                                sha.Initialize();
                                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    sha.TransformBlock(buffer, 0, read, buffer, 0);
                                    if (EditorUtility.DisplayCancelableProgressBar("Sung Duplicates", "Hashing " + Path.GetFileName(item.Path), (float)i / candidates.Length))
                                    { status = "Cancelled / Cancelado"; return; }
                                }
                                sha.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                                if (stream.Length != item.Size || File.GetLastWriteTimeUtc(item.Path) != before) { skipped++; continue; }
                                var key = item.Size + ":" + Convert.ToBase64String(sha.Hash);
                                if (!hashes.TryGetValue(key, out var group)) hashes[key] = group = new Group { Size = item.Size };
                                group.Paths.Add("Assets" + item.Path.Substring(Application.dataPath.Length).Replace('\\', '/'));
                            }
                        }
                        catch (IOException) { skipped++; }
                        catch (UnauthorizedAccessException) { skipped++; }
                    }
                }
                groups.AddRange(hashes.Values.Where(g => g.Paths.Count > 1).OrderByDescending(g => g.Size));
                status = "Scan complete / Escaneo finalizado";
            }
            catch (Exception ex) { status = "Scan failed / Error: " + ex.Message; }
            finally { EditorUtility.ClearProgressBar(); }
        }
    }
}
