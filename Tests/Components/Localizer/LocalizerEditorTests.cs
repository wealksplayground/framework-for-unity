using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using Framework = WealksPlayground.Components.Localizer.Runtime;
using Object = UnityEngine.Object;

namespace WealksPlayground.Components.Localizer.Tests {
    public class LocalizerEditorTests {
        // Private variables
        private List<string> createdFiles;
        private List<string> createdDirectories;
        private GameObject gameObject;
        private Framework.LocalizerComponent component;
        private UnityEditor.Editor editor;

        [SetUp]
        public void SetUp() {
            createdFiles = new List<string>();
            createdDirectories = new List<string>();
            gameObject = new GameObject();
            component = gameObject.AddComponent<Framework.LocalizerComponent>();
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(editor);
            Object.DestroyImmediate(gameObject);

            foreach (var file in createdFiles) {
                File.Delete(file);
                File.Delete($"{file}.meta");
            }

            for (var i = createdDirectories.Count - 1; i >= 0; --i) {
                Directory.Delete(createdDirectories[i]);
                File.Delete($"{createdDirectories[i]}.meta");
            }
        }

        [Test]
        public void OnEnable_WithLanguageFolders_StoresTheAvailableLanguages() {
            // The compressed format ignores the project's own plain translations, which could differ between languages.
            SetFileHandlingType(FileHandlingType.CompressedJson);
            CreateDirectory(Path.Combine(Application.streamingAssetsPath, "Localizations", $"{LanguageType.English}"));

            editor = UnityEditor.Editor.CreateEditor(component);

            Assert.That(component.Localizer.AvailableLanguages, Has.Member(LanguageType.English));
        }

        [Test]
        public void OnEnable_WithoutAReadableCatalog_KeepsTheStoredLanguages() {
            LogAssert.ignoreFailingMessages = true;
            SetFileHandlingType(FileHandlingType.None);
            var serializedObject = new SerializedObject(component);
            var languages = serializedObject.FindProperty("availableLanguages");
            languages.arraySize = 1;
            languages.GetArrayElementAtIndex(0).intValue = (int)LanguageType.French;
            serializedObject.ApplyModifiedProperties();

            editor = UnityEditor.Editor.CreateEditor(component);

            Assert.That(component.Localizer.AvailableLanguages, Is.EqualTo(new[] { LanguageType.French }));
        }

        // At runtime a language can lack an optional section or some of its labels.
        [Test]
        public async Task OnEnable_WithLanguagesThatHaveDifferentContent_StoresAllOfThem() {
            LogAssert.ignoreFailingMessages = true;
            SetFileHandlingType(FileHandlingType.CompressedJson);
            await CreateSectionAsync(LanguageType.English, "common", "{\"first\":\"1\",\"second\":\"2\"}");
            await CreateSectionAsync(LanguageType.English, "optional", "{\"label\":\"3\"}");
            await CreateSectionAsync(LanguageType.Spanish, "common", "{\"first\":\"1\"}");

            editor = UnityEditor.Editor.CreateEditor(component);

            Assert.That(component.Localizer.AvailableLanguages, Is.SupersetOf(new[] { LanguageType.English, LanguageType.Spanish }));
        }

        #region Private methods
        private async Task CreateSectionAsync(LanguageType language, string section, string content) {
            var directory = Path.Combine(Application.streamingAssetsPath, "Localizations", $"{language}");
            CreateDirectory(directory);

            var path = Path.Combine(directory, $"{section}_{Guid.NewGuid():N}");
            FileHandlerFactory.TryCreate(FileHandlingType.CompressedJson, out var fileHandler);
            await fileHandler.WriteFileAsync(path, content);
            createdFiles.AddRange(Directory.GetFiles(directory, $"{Path.GetFileName(path)}.*"));
        }

        private void SetFileHandlingType(FileHandlingType fileHandlingType) {
            var serializedObject = new SerializedObject(component);
            serializedObject.FindProperty("fileHandlingType").intValue = (int)fileHandlingType;
            serializedObject.ApplyModifiedProperties();
        }

        private void CreateDirectory(string directory) {
            if (!Directory.Exists(directory)) {
                CreateDirectory(Path.GetDirectoryName(directory));
                Directory.CreateDirectory(directory);
                createdDirectories.Add(directory);
            }
        }
        #endregion
    }
}
