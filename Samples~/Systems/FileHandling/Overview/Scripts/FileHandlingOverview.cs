using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

namespace WealksPlayground.Systems.FileHandling.Samples {
    /// <summary>Calls every operation of a file handler over three files, with and without compression.</summary>
    public class FileHandlingOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 14;
        private const string TEXT = "The quick brown fox jumps over the lazy dog. ";
        private const string SAMPLE = "FileHandling";

        // Editor variables
        [SerializeField]
        private GameObject[] documents;
        [SerializeField]
        private GameObject selection;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private FileHandler fileHandler;
        private FileHandlingType fileHandlingType;
        private string directoryPath;
        private int fileIndex;
        private string FilePath => GetPath(fileIndex);

        #region Unity methods
        private void Awake() {
            directoryPath = SavedFiles.GetDirectoryPath(SAMPLE);
            UsePlainJson();
        }
        #endregion

        #region Public methods
        public void UsePlainJson() {
            CreateHandler(FileHandlingType.PlainJson);
        }

        public void UseCompressedJson() {
            CreateHandler(FileHandlingType.CompressedJson);
        }

        public void SelectFile(int index) {
            fileIndex = index;
            Refresh();
        }

        // The paths never have an extension: each handler adds its own.
        public async void CreateFile() {
            Log($"TryCreateFileAsync  →  {await fileHandler.TryCreateFileAsync(FilePath, TEXT)}");
        }

        public async void WriteFile() {
            Log($"WriteFileAsync  →  {await fileHandler.WriteFileAsync(FilePath, TEXT)}");
        }

        public void WriteFileSync() {
            Log($"WriteFileSync  →  {fileHandler.WriteFileSync(FilePath, TEXT)}");
        }

        public async void AppendFile() {
            var text = string.Concat(Enumerable.Repeat(TEXT, 20));
            Log($"AppendFileAsync  →  {await fileHandler.AppendFileAsync(FilePath, text)}");
        }

        public async void ReadFile() {
            var content = await fileHandler.ReadFileAsync(FilePath);
            Log($"ReadFileAsync  →  {(content == null ? "null" : $"{content.Length} characters")}");
        }

        public void CheckFile() {
            Log($"FileExists  →  {fileHandler.FileExists(FilePath)}");
        }

        public void DeleteFile() {
            Log($"DeleteFile  →  {fileHandler.DeleteFile(FilePath)}");
        }

        public void CheckDirectory() {
            Log($"DirectoryExists  →  {fileHandler.DirectoryExists(directoryPath)}");
        }

        public void ListFiles() {
            Log($"GetFiles  →  {string.Join(", ", fileHandler.GetFiles(directoryPath))}");
        }

        public void ListDirectories() {
            var directories = fileHandler.GetDirectories(Path.GetDirectoryName(directoryPath)).Select(Path.GetFileName);
            Log($"GetDirectories  →  {string.Join(", ", directories)}");
        }

        public void DeleteSampleFiles() {
            SavedFiles.Delete(SAMPLE);
            Log("Sample files deleted");
        }
        #endregion

        #region Private methods
        private void CreateHandler(FileHandlingType type) {
            var isCreated = FileHandlerFactory.TryCreate(type, out fileHandler);
            fileHandlingType = type;
            Log($"TryCreate({type})  →  {isCreated}");
        }

        private string GetPath(int index) {
            return Path.Combine(directoryPath, $"Document {"ABC"[index]}");
        }

        private void Log(string message) {
            // The scene may have been closed while the file was being written.
            if (this == null)
                return;

            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
            Refresh();
        }

        private void Refresh() {
            var state = new StringBuilder($"Type: {fileHandlingType}\nSelected: Document {"ABC"[fileIndex]}");
            for (var i = 0; i < documents.Length; i++) {
                var hasFile = fileHandler.FileExists(GetPath(i));
                documents[i].SetActive(hasFile);
                if (hasFile)
                    state.Append($"\nDocument {"ABC"[i]}: {GetSize(i)} bytes");
            }

            selection.transform.position = new Vector3(documents[fileIndex].transform.position.x, selection.transform.position.y, selection.transform.position.z);
            stateText.text = state.ToString();
        }

        private long GetSize(int index) {
            var extension = fileHandlingType == FileHandlingType.PlainJson ? ".json" : ".jsonz";
            return new FileInfo(GetPath(index) + extension).Length;
        }
        #endregion
    }
}
