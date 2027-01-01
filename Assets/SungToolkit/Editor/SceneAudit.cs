using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SungToolkit.Editor
{
    public static class SceneAudit
    {
        [MenuItem("Tools/Sung Toolkit/Audit Active Scene")]
        public static void Audit()
        {
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded)
            {
                Debug.LogWarning("Sung Toolkit: no loaded active scene.");
                return;
            }
            var objects = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                .Select(t => t.gameObject).ToArray();
            var report = new StringBuilder();
            report.AppendLine("Sung Toolkit — " + scene.name);
            report.AppendLine("Objects: " + objects.Length);
            report.AppendLine("Renderers: " + objects.Sum(o => o.GetComponents<Renderer>().Length));
            report.AppendLine("Colliders: " + objects.Sum(o => o.GetComponents<Collider>().Length));
            report.AppendLine("Lights: " + objects.Sum(o => o.GetComponents<Light>().Length));
            int missing = 0;
            foreach (var obj in objects)
            {
                int count = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(obj);
                if (count == 0) continue;
                missing += count;
                report.AppendLine("Missing scripts: " + obj.name + " (" + count + ")");
            }
            report.AppendLine("Total missing scripts: " + missing);
            Debug.Log(report.ToString());
        }
    }
}
