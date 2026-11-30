using System;
using System.IO;
using UnityEngine;

namespace AmberScreen.Economy.TempSave
{
    /// <summary>
    /// Where this package writes files. In the Editor (#if UNITY_EDITOR / Application.isEditor)
    /// the root is &lt;project&gt;/Library/AmberScreenSaves, not Application.persistentDataPath
    /// (on Windows that is on the system drive). Player builds still use persistentDataPath.
    /// Tests use <see cref="TestTempRoot"/> and must delete what they create.
    /// </summary>
    public static class DataDirectory
    {
        public const string EditorFolderName = "AmberScreenSaves";
        public const string TestTempFolderName = "AmberScreenTestTemp";

        /// <summary>Replaces <see cref="Root"/>. Null uses the default Editor or player root.</summary>
        public static string DirectoryOverride { get; set; }

        public static string Root
        {
            get { return string.IsNullOrEmpty(DirectoryOverride) ? DefaultRoot() : DirectoryOverride; }
        }

        public static string DefaultRoot()
        {
            if (Application.isEditor)
            {
                string project = ProjectRoot();
                if (!string.IsNullOrEmpty(project))
                    return Path.Combine(project, "Library", EditorFolderName);
            }
            return Application.persistentDataPath;
        }

        public static string TestTempRoot()
        {
            string project = ProjectRoot();
            if (!string.IsNullOrEmpty(project))
                return Path.Combine(project, "Library", TestTempFolderName);
            // Editor-only helper. Never use Path.GetTempPath() or persistentDataPath.
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library", TestTempFolderName));
        }

        public static string TestFolder(string name)
        {
            return Path.Combine(TestTempRoot(), name + "-" + Guid.NewGuid().ToString("N"));
        }

        static string ProjectRoot()
        {
            if (string.IsNullOrEmpty(Application.dataPath)) return null;
            var parent = Directory.GetParent(Application.dataPath);
            return parent != null ? parent.FullName : null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            DirectoryOverride = null;
        }
    }
}
