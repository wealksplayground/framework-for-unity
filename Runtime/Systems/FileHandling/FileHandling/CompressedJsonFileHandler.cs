using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;

namespace WealksPlayground.Systems.FileHandling.Runtime.FileHandling {
    /// <summary>
    /// <see cref="FileHandler"/> that stores files as GZip-compressed <c>.jsonz</c>, compressing and
    /// decompressing their UTF-8 content in memory.
    /// </summary>
    public class CompressedJsonFileHandler : FileHandler {
        protected override string GetFileExtension() {
            return "jsonz";
        }

        protected override async Task<string> ReadContentAsync(string fullPath) {
            var compressedBytes = await File.ReadAllBytesAsync(fullPath).ConfigureAwait(false);
            using var sourceStream = new MemoryStream(compressedBytes);
            using var gzipStream = new GZipStream(sourceStream, CompressionMode.Decompress);
            using var reader = new StreamReader(gzipStream, Encoding.UTF8);
            return reader.ReadToEnd();
        }

        protected override async Task<bool> WriteContentAsync(string fullPath, string content) {
            var compressedBytes = Compress(content);
            await File.WriteAllBytesAsync(fullPath, compressedBytes).ConfigureAwait(false);
            return true;
        }

        protected override bool WriteContentSync(string fullPath, string content) {
            var compressedBytes = Compress(content);
            File.WriteAllBytes(fullPath, compressedBytes);
            return true;
        }

        #region Auxiliar functions
        private static byte[] Compress(string content) {
            var contentBytes = Encoding.UTF8.GetBytes(content);
            using var outputStream = new MemoryStream();
            using (var gzipStream = new GZipStream(outputStream, CompressionMode.Compress))
                gzipStream.Write(contentBytes, 0, contentBytes.Length);

            return outputStream.ToArray();
        }
        #endregion
    }
}
