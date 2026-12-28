using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace WealksPlayground.Components.Localizer.Samples {
    /// <summary>Copies the files of the sample to StreamingAssets, where the module reads them, and deletes the copies when the scene closes. The files that already existed stay as they are.</summary>
    [DefaultExecutionOrder(-1000)]
    public class SampleFiles : MonoBehaviour {
        /// <summary>Files that go in the same folder of StreamingAssets.</summary>
        [Serializable]
        private struct SampleFolder {
            public string Path;
            public TextAsset[] Files;
        }

        // Editor variables
        [SerializeField]
        private SampleFolder[] folders;

        // Private variables
        private readonly List<string> createdPaths = new List<string>();

        #region Unity methods
        private void Awake() {
            foreach (var folder in folders)
                foreach (var file in folder.Files)
                    CopyFile(Path.Combine(Application.streamingAssetsPath, folder.Path), file);
        }

        // Backwards, because each folder was created before what it contains.
        private void OnDestroy() {
            for (var i = createdPaths.Count - 1; i >= 0; i--)
                DeletePath(createdPaths[i]);
        }
        #endregion

        #region Private methods
        private void CopyFile(string directoryPath, TextAsset file) {
            var path = Path.Combine(directoryPath, $"{file.name}.json");
            if (File.Exists(path))
                return;

            CreateFolder(directoryPath);
            File.WriteAllText(path, file.text);
            createdPaths.Add(path);
        }

        private void CreateFolder(string path) {
            if (Directory.Exists(path))
                return;

            CreateFolder(Path.GetDirectoryName(path));
            Directory.CreateDirectory(path);
            createdPaths.Add(path);
        }

        // A folder with something else inside is not only of the sample any more, so it stays.
        private static void DeletePath(string path) {
            if (Directory.Exists(path)) {
                if (Directory.EnumerateFileSystemEntries(path).Any())
                    return;
                Directory.Delete(path);
            } else if (File.Exists(path))
                File.Delete(path);

            // The Editor adds a .meta file if it imports the assets while the scene is playing.
            if (File.Exists($"{path}.meta"))
                File.Delete($"{path}.meta");
        }
        #endregion
    }
}
