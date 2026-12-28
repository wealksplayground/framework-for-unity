using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace WealksPlayground.Systems.FileHandling.Runtime {
    /// <summary>
    /// Abstract base for file storage back-ends. Centralizes path composition (the extension is appended
    /// automatically), directory creation, existence checks, listings, and error logging, delegating the
    /// format-specific raw I/O to derived handlers. Every method that receives a path expects it <b>without</b>
    /// extension.
    /// </summary>
    public abstract class FileHandler {
        #region Public methods
        /// <summary>
        /// Returns the names (without extension) of the files matching this handler's extension inside the given
        /// directory. Returns an empty array if the directory does not exist or an error occurs.
        /// </summary>
        /// <param name="directoryPath">Absolute path to the directory to list.</param>
        public string[] GetFiles(string directoryPath) {
            var fileNames = new List<string>();

            try {
                if (Directory.Exists(directoryPath))
                    foreach (var file in Directory.GetFiles(directoryPath, $"*.{GetFileExtension()}"))
                        fileNames.Add(Path.GetFileNameWithoutExtension(file));
            }
            catch (Exception ex) { Debug.LogError($"Failed to list files in '{directoryPath}': {ex.Message}"); }
            return fileNames.ToArray();
        }

        /// <summary>
        /// Returns the leaf names of the subdirectories inside the given directory. Returns an empty array if the
        /// directory does not exist or an error occurs.
        /// </summary>
        /// <param name="directoryPath">Absolute path to the directory to list.</param>
        public string[] GetDirectories(string directoryPath) {
            var directoryNames = new List<string>();

            try {
                if (Directory.Exists(directoryPath))
                    foreach (var directory in Directory.GetDirectories(directoryPath))
                        directoryNames.Add(Path.GetFileName(directory));
            }
            catch (Exception ex) { Debug.LogError($"Failed to list directories in '{directoryPath}': {ex.Message}"); }
            return directoryNames.ToArray();
        }

        /// <summary>Returns whether a file exists for the given path (the extension is appended automatically).</summary>
        /// <param name="path">The path without extension.</param>
        public bool FileExists(string path) {
            try {
                return File.Exists(GetFullPath(path));
            }
            catch (Exception ex) { Debug.LogError($"Failed to check if file '{path}' exists: {ex.Message}"); }
            return false;
        }

        /// <summary>Returns whether the given directory exists.</summary>
        /// <param name="directoryPath">Absolute path to the directory.</param>
        public bool DirectoryExists(string directoryPath) {
            try {
                return Directory.Exists(directoryPath);
            }
            catch (Exception ex) { Debug.LogError($"Failed to check if directory '{directoryPath}' exists: {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Creates a new file with the given content, creating any missing directories first. Returns
        /// <c>false</c> if a file already exists at the path or the write fails.
        /// </summary>
        /// <param name="path">The path without extension.</param>
        /// <param name="content">The content to write.</param>
        public async Task<bool> TryCreateFileAsync(string path, string content) {
            try {
                var fullPath = GetFullPath(path);
                if (File.Exists(fullPath)) {
                    Debug.LogError($"File '{path}' already exists.");
                    return false;
                }

                EnsureDirectoryExists(fullPath);
                return await WriteAndReplaceAsync(fullPath, content).ConfigureAwait(false);
            }
            catch (Exception ex) { Debug.LogError($"Failed to create file '{path}': {ex.Message}"); }
            return false;
        }

        /// <summary>Reads the content of a file. Returns <c>null</c> if the file is missing, empty, or an error occurs.</summary>
        /// <param name="path">The path without extension.</param>
        public async Task<string> ReadFileAsync(string path) {
            try {
                var fullPath = GetFullPath(path);
                if (!File.Exists(fullPath)) {
                    Debug.LogError($"File '{path}' does not exist.");
                    return null;
                }

                var content = await ReadContentAsync(fullPath).ConfigureAwait(false);
                if (string.IsNullOrEmpty(content)) {
                    Debug.LogError($"File '{path}' is empty.");
                    return null;
                }

                return content;
            }
            catch (Exception ex) { Debug.LogError($"Failed to read file '{path}': {ex.Message}"); }
            return null;
        }

        /// <summary>
        /// Writes content to a file, overwriting it and creating any missing directories first. Returns
        /// <c>false</c> on error.
        /// </summary>
        /// <param name="path">The path without extension.</param>
        /// <param name="content">The content to write.</param>
        public async Task<bool> WriteFileAsync(string path, string content) {
            try {
                var fullPath = GetFullPath(path);
                EnsureDirectoryExists(fullPath);
                return await WriteAndReplaceAsync(fullPath, content).ConfigureAwait(false);
            }
            catch (Exception ex) { Debug.LogError($"Failed to write file '{path}': {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Synchronously writes content to a file, overwriting it and creating any missing directories first.
        /// Intended for shutdown paths (e.g. application quit) where the asynchronous flow cannot complete.
        /// Returns <c>false</c> on error.
        /// </summary>
        /// <param name="path">The path without extension.</param>
        /// <param name="content">The content to write.</param>
        public bool WriteFileSync(string path, string content) {
            try {
                var fullPath = GetFullPath(path);
                EnsureDirectoryExists(fullPath);
                return WriteAndReplaceSync(fullPath, content);
            }
            catch (Exception ex) { Debug.LogError($"Failed to write file '{path}': {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Appends content to a file, preserving any content already stored. Creates the file with the given
        /// content when it does not exist. Works for both plain and compressed formats by reading and recomposing
        /// the whole file. Returns <c>false</c> on error.
        /// </summary>
        /// <param name="path">The path without extension.</param>
        /// <param name="content">The content to append.</param>
        public async Task<bool> AppendFileAsync(string path, string content) {
            try {
                var fullPath = GetFullPath(path);
                var mergedContent = content;
                if (File.Exists(fullPath)) {
                    var existingContent = await ReadContentAsync(fullPath).ConfigureAwait(false);
                    mergedContent = $"{existingContent}{content}";
                }

                EnsureDirectoryExists(fullPath);
                return await WriteAndReplaceAsync(fullPath, mergedContent).ConfigureAwait(false);
            }
            catch (Exception ex) { Debug.LogError($"Failed to append to file '{path}': {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Deletes a file if present. Returns <c>true</c> when the file no longer exists (including when it was
        /// already absent); <c>false</c> only on error.
        /// </summary>
        /// <param name="path">The path without extension.</param>
        public bool DeleteFile(string path) {
            try {
                var fullPath = GetFullPath(path);
                if (!File.Exists(fullPath))
                    return true;

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to delete file '{path}': {ex.Message}"); }
            return false;
        }
        #endregion

        #region Protected methods
        /// <summary>Returns the file extension (without the dot) used by this handler.</summary>
        protected abstract string GetFileExtension();

        /// <summary>Reads the raw content of an existing file at the fully composed path.</summary>
        /// <param name="fullPath">The full path including extension.</param>
        protected abstract Task<string> ReadContentAsync(string fullPath);

        /// <summary>
        /// Writes raw content to the given path. The path is a temporary file that replaces the real one once the
        /// write succeeds. Returns <c>false</c> on error.
        /// </summary>
        /// <param name="fullPath">The full path of the file to write.</param>
        /// <param name="content">The content to write.</param>
        protected abstract Task<bool> WriteContentAsync(string fullPath, string content);

        /// <summary>
        /// Synchronously writes raw content to the given temporary path. The default blocks on
        /// <see cref="WriteContentAsync"/>; override it to provide a native synchronous implementation.
        /// Returns <c>false</c> on error.
        /// </summary>
        /// <param name="fullPath">The full path of the temporary file to write.</param>
        /// <param name="content">The content to write.</param>
        protected virtual bool WriteContentSync(string fullPath, string content) {
            return WriteContentAsync(fullPath, content).GetAwaiter().GetResult();
        }
        #endregion

        #region Private methods
        // An interruption while writing leaves the previous file intact: only a complete temporary replaces it.
        private async Task<bool> WriteAndReplaceAsync(string fullPath, string content) {
            var tempPath = GetTempPath(fullPath);
            try {
                if (await WriteContentAsync(tempPath, content).ConfigureAwait(false)) {
                    ReplaceFile(tempPath, fullPath);
                    return true;
                }

                return false;
            }
            finally { File.Delete(tempPath); }
        }

        private bool WriteAndReplaceSync(string fullPath, string content) {
            var tempPath = GetTempPath(fullPath);
            try {
                if (WriteContentSync(tempPath, content)) {
                    ReplaceFile(tempPath, fullPath);
                    return true;
                }

                return false;
            }
            finally { File.Delete(tempPath); }
        }

        private static void ReplaceFile(string tempPath, string fullPath) {
            if (File.Exists(fullPath)) File.Replace(tempPath, fullPath, null);
            else File.Move(tempPath, fullPath);
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Returns a unique temporary path next to the given file, so concurrent writes never share it.</summary>
        /// <param name="fullPath">The full path of the file being written.</param>
        private static string GetTempPath(string fullPath) {
            return $"{fullPath}.{Guid.NewGuid():N}.tmp";
        }

        /// <summary>Composes the full path by appending this handler's extension to the given path.</summary>
        /// <param name="path">The path without extension.</param>
        private string GetFullPath(string path) {
            return $"{path}.{GetFileExtension()}";
        }

        /// <summary>Creates the directory that contains the given file path when it is missing.</summary>
        /// <param name="fullPath">The full file path whose directory must exist.</param>
        private static void EnsureDirectoryExists(string fullPath) {
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
        }
        #endregion
    }
}
