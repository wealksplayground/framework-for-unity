using System.IO;
using System.Linq;
using UnityEngine;

namespace WealksPlayground.Components.Project.Samples {
    /// <summary>File where the module keeps the choices of the user. The path is fixed: a game that already uses the module shares it with the sample.</summary>
    public static class SavedFiles {
        private static string DirectoryPath => Path.Combine(Application.persistentDataPath, "Project");
        private static string UserPath => Path.Combine(DirectoryPath, "user.json");

        #region Public methods
        public static bool Exist() {
            return File.Exists(UserPath);
        }

        public static void Delete() {
            if (!Exist())
                return;

            File.Delete(UserPath);
            if (!Directory.EnumerateFileSystemEntries(DirectoryPath).Any())
                Directory.Delete(DirectoryPath);
        }
        #endregion
    }
}
