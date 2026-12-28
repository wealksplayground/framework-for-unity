using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using Framework = WealksPlayground.Systems.EasyPersistentSystem.Runtime;

namespace WealksPlayground.Systems.EasyPersistentSystem.Samples {
    /// <summary>Containers of the samples. They share a folder, because the system has a single one while the game runs.</summary>
    public static class SavedFiles {
        private static string RootPath => Path.Combine(Application.persistentDataPath, "Samples");
        public static string DirectoryPath => Path.Combine(RootPath, "EasyPersistentSystem");

        #region Public methods
        public static string GetPath(string container) {
            return Path.Combine(DirectoryPath, $"{container}.eps");
        }

        // The system deletes the container, and the sample the folders that it created for it.
        public static async Task DeleteAsync(string container) {
            await Framework.EasyPersistentSystem.DeleteContainerAsync(container);
            DeleteEmptyFolder(DirectoryPath);
            DeleteEmptyFolder(RootPath);
        }
        #endregion

        #region Private methods
        private static void DeleteEmptyFolder(string path) {
            if (Directory.Exists(path) && !Directory.EnumerateFileSystemEntries(path).Any())
                Directory.Delete(path);
        }
        #endregion
    }
}
