using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SungToolkit.Editor
{
    [Serializable]
    internal sealed class CleanerBackup
    {
        internal const string Root = "SungCleanerBackups";
        public string path, guid, contentHash, metaHash;
        [NonSerialized] internal string folder;

        private static void Require(bool ok, string reason)
        {
            if (!ok) throw new InvalidOperationException(reason);
        }

        private static string Hash(string file)
        {
            using (var stream = File.OpenRead(file))
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(stream));
        }

        internal static void Regular(string file)
        {
            Require((File.GetAttributes(file) & FileAttributes.ReparsePoint) == 0, "Link blocked: " + file);
        }

        private static void Validate(string p)
        {
            Require(p != null && p.StartsWith("Assets/", StringComparison.Ordinal) &&
                !p.Contains("\\") && !p.Contains(":") &&
                p.Split('/').All(s => s.Length > 0 && !s.EndsWith(".") && !s.EndsWith(" ")) &&
                Regex.IsMatch(p, @"\.(png|jpg|jpeg|tga|psd|exr|hdr|mat|wav|ogg|mp3|aiff)\z", RegexOptions.IgnoreCase),
                "Unsupported asset path / Ruta no admitida");
            for (var dir = Path.GetDirectoryName(p); !string.IsNullOrEmpty(dir); dir = Path.GetDirectoryName(dir))
                Regular(dir);
        }

        private static void Ready()
        {
            Require(!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling &&
                !EditorApplication.isUpdating, "Wait for Unity edit mode.");
        }

        internal static CleanerBackup Create(string p)
        {
            Ready();
            Validate(p);
            Regular(p);
            Regular(p + ".meta");
            Require(DependencyAnalyzerWindow.Reviewable(p), "Unsupported type");
            var b = new CleanerBackup {
                path = p, guid = AssetDatabase.AssetPathToGUID(p),
                folder = Root + "/" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + "-" + Guid.NewGuid().ToString("N"),
                contentHash = Hash(p), metaHash = Hash(p + ".meta")
            };
            Directory.CreateDirectory(Root);
            Regular(Root);
            Directory.CreateDirectory(b.folder);
            File.Copy(p, b.folder + "/data");
            File.Copy(p + ".meta", b.folder + "/metadata");
            b.Verify();
            File.WriteAllText(b.folder + "/record.json", JsonUtility.ToJson(b, true));
            return Read(b.folder);
        }

        internal static string Describe(string dir) => Record(dir).path;

        internal static CleanerBackup Read(string dir)
        {
            var b = Record(dir);
            b.Verify();
            return b;
        }

        private static CleanerBackup Record(string dir)
        {
            Require(Path.GetDirectoryName(dir) == Root && Regex.IsMatch(Path.GetFileName(dir), @"^\d{8}-\d{6}-[a-f0-9]{32}\z"), "Invalid backup");
            Regular(Root);
            Regular(dir);
            Regular(dir + "/record.json");
            var b = JsonUtility.FromJson<CleanerBackup>(File.ReadAllText(dir + "/record.json"));
            b.folder = dir;
            Validate(b.path);
            return b;
        }

        private void Verify()
        {
            Regular(folder + "/data");
            Regular(folder + "/metadata");
            Require(Hash(folder + "/data") == contentHash && Hash(folder + "/metadata") == metaHash &&
                Regex.IsMatch(guid, "^[a-f0-9]{32}$") &&
                File.ReadLines(folder + "/metadata").Any(line => line.Trim() == "guid: " + guid),
                "Backup verification failed / Copia dañada");
        }

        internal void Trash()
        {
            Ready();
            AssetDatabase.Refresh();
            Ready();
            var b = Read(folder);
            Require(b.path == path && b.guid == guid && b.contentHash == contentHash && b.metaHash == metaHash,
                "Backup changed");
            Regular(path);
            Regular(path + ".meta");
            Require(!DependencyAnalyzerWindow.Protected(path) && DependencyAnalyzerWindow.Reviewable(path) &&
                AssetDatabase.AssetPathToGUID(path) == guid, "Protected or changed asset");
            for (int i = 0; i < SceneManager.sceneCount; i++)
                Require(!SceneManager.GetSceneAt(i).isDirty, "Save scenes first / Guarda las escenas");
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(path))
                Require(!obj || !EditorUtility.IsDirty(obj), "Unsaved asset");
            // Even an unreferenced material may still depend on this texture.
            var others = AssetDatabase.GetAllAssetPaths().Where(p => p != path &&
                (p.StartsWith("Assets/") || p.StartsWith("Packages/")) && !AssetDatabase.IsValidFolder(p)).ToArray();
            Require(!AssetDatabase.GetDependencies(others, false).Contains(path, StringComparer.OrdinalIgnoreCase),
                "Referenced asset / Hay referencias");
            Require(Hash(path) == contentHash && Hash(path + ".meta") == metaHash, "Asset changed / Repite la copia");
            Require(AssetDatabase.MoveAssetToTrash(path), "Unity could not move asset to trash");
        }

        internal void Restore()
        {
            Ready();
            var b = Read(folder);
            Require(path == b.path && guid == b.guid && contentHash == b.contentHash && metaHash == b.metaHash,
                "Backup changed");
            AssetDatabase.Refresh();
            Ready();
            // Unity caches the old path of a trashed GUID until the editor restarts.
            var owner = AssetDatabase.GUIDToAssetPath(guid);
            Require(!File.Exists(path) && !File.Exists(path + ".meta") && !Directory.Exists(path) &&
                (string.IsNullOrEmpty(owner) || owner == path), "Path or GUID already in use");
            AssetDatabase.StartAssetEditing();
            try
            {
                File.Copy(folder + "/metadata", path + ".meta");
                File.Copy(folder + "/data", path);
                Require(Hash(path) == contentHash && Hash(path + ".meta") == metaHash, "Restore verification failed");
            }
            finally { AssetDatabase.StopAssetEditing(); }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            Require(AssetDatabase.AssetPathToGUID(path) == guid, "Check restored GUID");
        }
    }
}
