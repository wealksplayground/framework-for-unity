using System.IO;
using System.Threading.Tasks;

namespace WealksPlayground.Systems.FileHandling.Runtime.FileHandling {
    /// <summary>
    /// <see cref="FileHandler"/> that stores files as UTF-8 <c>.json</c> using asynchronous
    /// <see cref="File"/> reads and writes.
    /// </summary>
    public class JsonFileHandler : FileHandler {
        protected override string GetFileExtension() {
            return "json";
        }

        protected override async Task<string> ReadContentAsync(string fullPath) {
            return await File.ReadAllTextAsync(fullPath).ConfigureAwait(false);
        }

        protected override async Task<bool> WriteContentAsync(string fullPath, string content) {
            await File.WriteAllTextAsync(fullPath, content).ConfigureAwait(false);
            return true;
        }

        protected override bool WriteContentSync(string fullPath, string content) {
            File.WriteAllText(fullPath, content);
            return true;
        }
    }
}
