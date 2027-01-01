using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SungToolkit.Editor
{
    public sealed class CleanupWindow : EditorWindow
    {
        private string[] folders = Array.Empty<string>();
        private string[] labels = Array.Empty<string>();
        private string status = "";
        private Vector2 scroll;

        [MenuItem("Tools/Sung Toolkit/Backup and Restore")]
        public static void Open() => GetWindow<CleanupWindow>("Sung Backups");

        private void OnSelectionChange() => Repaint();

        private void OnEnable() => Run(Reload);

        private void Reload()
        {
            folders = Array.Empty<string>();
            if (!Directory.Exists(CleanerBackup.Root)) return;
            CleanerBackup.Regular(CleanerBackup.Root);
            folders = Directory.GetDirectories(CleanerBackup.Root).OrderByDescending(x => x).ToArray();
            labels = folders.Select(dir => {
                try { return CleanerBackup.Describe(dir); }
                catch (Exception) { return "Invalid / Inválida"; }
            }).ToArray();
        }

        private void Run(Action action)
        {
            try { status = ""; action(); }
            catch (Exception e) { status = e.Message; }
        }

        private void Create(string path, bool review)
        {
            var b = CleanerBackup.Create(path);
            Reload();
            status = "Verified / Verificada: " + b.folder;
            if (!review || !EditorUtility.DisplayDialog("Move to trash / Enviar a la papelera",
                path + "\nGUID: " + b.guid + "\n" + status +
                "\nDynamic references may break. / Las referencias dinámicas pueden romperse.",
                "Move to trash / Papelera", "Cancel / Cancelar")) return;
            b.Trash();
            status = "Moved to trash / En papelera: " + path;
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox("Select a saved texture, material or audio file in Project. Review dynamic uses first. / Selecciona un archivo guardado y revisa sus usos dinámicos. Las copias locales ocupan espacio.", MessageType.Warning);
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            EditorGUILayout.LabelField(path, EditorStyles.wordWrappedLabel);
            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(path)))
            {
                if (GUILayout.Button("Backup only / Solo copia")) Run(() => Create(path, false));
                if (GUILayout.Button("Backup and review removal / Copiar y revisar retirada")) Run(() => Create(path, true));
            }
            EditorGUILayout.LabelField(status, EditorStyles.wordWrappedLabel);
            if (GUILayout.Button("Refresh backups / Actualizar copias")) Run(Reload);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            for (int i = 0; i < folders.Length; i++)
            {
                var dir = folders[i];
                EditorGUILayout.LabelField(labels[i], EditorStyles.wordWrappedLabel);
                if (!GUILayout.Button("Restore / Restaurar " + Path.GetFileName(dir))) continue;
                Run(() => {
                    var b = CleanerBackup.Read(dir);
                    if (!EditorUtility.DisplayDialog("Restore / Restaurar", b.path + "\n" + b.guid, "Restore / Restaurar", "Cancel / Cancelar")) return;
                    b.Restore();
                    status = "Restored / Restaurado: " + b.path;
                });
            }
            EditorGUILayout.EndScrollView();
        }
    }
}
