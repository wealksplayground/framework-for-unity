using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using Framework = WealksPlayground.Components.Logger.Runtime;

namespace WealksPlayground.Components.Logger.Samples {
    /// <summary>Sessions written by the samples. The folder also has the ones of your game, so the first message tells them apart.</summary>
    public static class SavedFiles {
        private const string FIRST_MESSAGE = "Session of a Logger sample";

        #region Public methods
        // The minimum level has to accept this message, or the session could not be recognised later.
        public static void MarkSession(Framework.Logger logger) {
            logger.Information(FIRST_MESSAGE);
        }

        public static async Task<bool> IsFromSampleAsync(Framework.Logger logger, string session) {
            var logMessages = await logger.GetSessionAsync(session);
            return logMessages.Count > 0 && logMessages[0].Message == FIRST_MESSAGE;
        }

        // The messages in memory are written first, so the current session is also in the list.
        public static async Task DeleteAsync(Framework.Logger logger) {
            await logger.FlushAsync();
            foreach (var session in await logger.GetSessionsAsync())
                if (await IsFromSampleAsync(logger, session))
                    await logger.DeleteSessionAsync(session);
            DeleteEmptyFolder();
        }
        #endregion

        #region Private methods
        private static void DeleteEmptyFolder() {
            var directoryPath = Path.Combine(Application.persistentDataPath, "Logger");
            if (Directory.Exists(directoryPath) && !Directory.EnumerateFileSystemEntries(directoryPath).Any())
                Directory.Delete(directoryPath);
        }
        #endregion
    }
}
