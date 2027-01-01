using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SungToolkit.Editor
{
    public sealed class DependencyAnalyzerWindow : EditorWindow
    {
        private string[] candidates = Array.Empty<string>();
        private string status = "Ready / Listo";
        private Vector2 scroll;
        private int rootsCount, referencedCount;
        [MenuItem("Tools/Sung Toolkit/Dependency Analyzer")]
        public static void Open() => GetWindow<DependencyAnalyzerWindow>("Sung Dependencies");

        private void OnGUI()
        {
            EditorGUILayout.LabelField("SUNG DEPENDENCY ANALYZER", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Read-only. Candidates are not proven unused. Dynamic loading, external references and unsaved scenes may be missed. Never delete based solely on this report.", MessageType.Warning);
            if (GUILayout.Button("Analyze / Analizar")) Scan();
            EditorGUILayout.LabelField(status, EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("Protected roots / Raíces", rootsCount.ToString());
            EditorGUILayout.LabelField("Referenced paths / Referencias", referencedCount.ToString());
            EditorGUILayout.LabelField("Review candidates / Revisar", candidates.Length.ToString());
            scroll = EditorGUILayout.BeginScrollView(scroll);
            foreach (var path in candidates)
            {
                if (GUILayout.Button(path, EditorStyles.miniButton))
                {
                    var asset = AssetDatabase.LoadMainAssetAtPath(path);
                    if (asset != null) EditorGUIUtility.PingObject(asset);
                }
            }
            EditorGUILayout.EndScrollView();
        }

        internal static bool Protected(string path)
        {
            var p = path.ToLowerInvariant();
            return p.Contains("/resources/") || p.Contains("/streamingassets/") ||
                p.Contains("/editor/") || p.Contains("/plugins/") ||
                p.Contains("/addressableassetsdata/") ||
                p.EndsWith(".unity") || p.EndsWith(".prefab") ||
                p.EndsWith(".asset") || p.EndsWith(".cs") ||
                p.EndsWith(".dll") || p.EndsWith(".asmdef") ||
                p.EndsWith(".asmref") || p.EndsWith(".shader") ||
                p.EndsWith(".compute") || p.EndsWith(".shadervariants") ||
                !string.IsNullOrEmpty(AssetDatabase.GetImplicitAssetBundleName(path));
        }

        internal static bool Reviewable(string path)
        {
            var type = AssetDatabase.GetMainAssetTypeAtPath(path);
            return type != null && (typeof(Texture).IsAssignableFrom(type) ||
                typeof(Material).IsAssignableFrom(type) ||
                typeof(AudioClip).IsAssignableFrom(type));
        }

        private void Scan()
        {
            candidates = Array.Empty<string>();
            rootsCount = referencedCount = 0;
            try
            {
                var paths = AssetDatabase.GetAllAssetPaths()
                    .Where(p => p.StartsWith("Assets/", StringComparison.Ordinal) && !AssetDatabase.IsValidFolder(p)).ToArray();
                var roots = paths.Where(p => Protected(p) || !Reviewable(p)).ToArray();
                rootsCount = roots.Length;
                var referenced = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < roots.Length; i++)
                {
                    if (EditorUtility.DisplayCancelableProgressBar("Sung Dependencies", roots[i], (float)i / roots.Length))
                    { status = "Cancelled / Cancelado"; return; }
                    foreach (var dep in AssetDatabase.GetDependencies(roots[i], true)) referenced.Add(dep);
                }
                referencedCount = referenced.Count;
                candidates = paths.Where(p => !referenced.Contains(p) && Reviewable(p) && !Protected(p))
                    .OrderBy(p => p, StringComparer.Ordinal).ToArray();
                status = "Complete — manual review only / Revisión manual";
            }
            catch (Exception ex) { candidates = Array.Empty<string>(); status = "Error: " + ex.Message; }
            finally { EditorUtility.ClearProgressBar(); }
        }
    }
}
