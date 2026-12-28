using System.IO;
using System.Linq;
using UnityEngine;

namespace WealksPlayground.Systems.FileHandling.Samples {
    /// <summary>Folders of the samples inside persistentDataPath. Each sample has its own one.</summary>
    public static class SavedFiles {
        private static string RootPath => Path.Combine(Application.persistentDataPath, "Samples");

        #region Public methods
        public static string GetDirectoryPath(string sample) {
            return Path.Combine(RootPath, sample);
        }

        public static void Delete(string sample) {
            var directoryPath = GetDirectoryPath(sample);
            if (!Directory.Exists(directoryPath))
                return;

            Directory.Delete(directoryPath, true);
            if (!Directory.EnumerateFileSystemEntries(RootPath).Any())
                Directory.Delete(RootPath);
        }
        #endregion
    }
}
