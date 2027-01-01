using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SungToolkit.Editor
{
    public sealed class ProjectCleanerWindow : EditorWindow
    {
        private sealed class Entry
        {
            public string Path;
            public long Bytes;
        }

        private readonly List<Entry> largest = new List<Entry>();
        private readonly Dictionary<string, long> totals = new Dictionary<string, long>();
        private Vector2 scroll;
        private long total, count, skipped;
        private string status = "Ready / Listo";
        private bool scanned;

        [MenuItem("Tools/Sung Toolkit/Project Cleaner")]
        public static void Open()
        {
            GetWindow<ProjectCleanerWindow>("Sung Cleaner");
        }

        private void OnGUI()
        {
            GUILayout.Space(12);
            EditorGUILayout.LabelField("SUNG PROJECT CLEANER", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("1.0.0 | Storage scan / Análisis de espacio");
            EditorGUILayout.HelpBox("Storage scan is read-only. / El análisis de espacio es de solo lectura.", MessageType.Info);
            if (GUILayout.Button("Duplicates / Duplicados")) DuplicateScannerWindow.Open();
            if (GUILayout.Button("Dependencies / Dependencias")) DependencyAnalyzerWindow.Open();
            if (GUILayout.Button("Backup, review and restore / Copias, revisión y restauración")) CleanupWindow.Open();
            if (GUILayout.Button("Scan project / Escanear proyecto", GUILayout.Height(32)))
                Scan();
            EditorGUILayout.LabelField(status);
            if (!scanned) return;
            EditorGUILayout.LabelField("Scanned bytes / Tamaño analizado", Format(total));
            EditorGUILayout.LabelField("Files / Archivos", count.ToString());
            EditorGUILayout.LabelField("Skipped entries / Omitidos", skipped.ToString());
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("Folders / Carpetas", EditorStyles.boldLabel);
            foreach (var item in totals.OrderByDescending(x => x.Value))
                EditorGUILayout.LabelField(item.Key, Format(item.Value));
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Largest files / Archivos más grandes", EditorStyles.boldLabel);
            foreach (var item in largest)
            {
                EditorGUILayout.LabelField(item.Path, EditorStyles.wordWrappedLabel);
                EditorGUILayout.LabelField(Format(item.Bytes));
            }
            EditorGUILayout.EndScrollView();
        }

        private void Scan()
        {
            largest.Clear();
            totals.Clear();
            total = count = skipped = 0;
            scanned = true;
            bool cancelled = false;
            var root = Directory.GetParent(Application.dataPath).FullName;
            var pending = new Stack<string>();
            foreach (var name in new[] { "Assets", "Packages", "ProjectSettings", "Library", "Temp", "Logs", "obj" })
            {
                totals[name] = 0;
                var path = Path.Combine(root, name);
                if (Directory.Exists(path)) pending.Push(path);
            }
            long visited = 0;
            try
            {
                while (pending.Count > 0 && !cancelled)
                {
                    var dir = pending.Pop();
                    try
                    {
                        if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) { skipped++; continue; }
                        foreach (var path in Directory.EnumerateFileSystemEntries(dir))
                        {
                            if (++visited % 128 == 0 && EditorUtility.DisplayCancelableProgressBar("Sung Cleaner", "Files: " + count, 0.5f))
                            { cancelled = true; break; }
                            try
                            {
                                var attributes = File.GetAttributes(path);
                                if ((attributes & FileAttributes.ReparsePoint) != 0) { skipped++; continue; }
                                if ((attributes & FileAttributes.Directory) != 0) { pending.Push(path); continue; }
                                var bytes = new FileInfo(path).Length;
                                var relative = path.Substring(root.Length + 1);
                                var category = relative.Split(Path.DirectorySeparatorChar)[0];
                                totals[category] += bytes;
                                total += bytes;
                                count++;
                                if (largest.Count < 50 || bytes > largest[largest.Count - 1].Bytes)
                                {
                                    largest.Add(new Entry { Path = relative, Bytes = bytes });
                                    largest.Sort((a, b) => b.Bytes.CompareTo(a.Bytes));
                                    if (largest.Count > 50) largest.RemoveAt(50);
                                }
                            }
                            catch (IOException) { skipped++; }
                            catch (UnauthorizedAccessException) { skipped++; }
                        }
                    }
                    catch (IOException) { skipped++; }
                    catch (UnauthorizedAccessException) { skipped++; }
                }
                status = cancelled ? "Cancelled — partial results / Resultados parciales" : "Scan complete / Escaneo finalizado";
            }
            catch (Exception ex)
            {
                status = "Incomplete scan / Escaneo incompleto: " + ex.Message;
            }
            finally { EditorUtility.ClearProgressBar(); }
        }

        private static string Format(long bytes)
        {
            double value = bytes;
            string[] units = { "B", "KiB", "MiB", "GiB", "TiB" };
            int i = 0;
            while (value >= 1024 && i < units.Length - 1) { value /= 1024; i++; }
            return value.ToString("0.##") + " " + units[i];
        }
    }
}
