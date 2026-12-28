using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using Framework = WealksPlayground.Components.Localizer.Runtime;

namespace WealksPlayground.Components.Localizer.Tests {
    // The localizer always reads from StreamingAssets, so the sections have unique names and are removed afterwards.
    public class LocalizerTests {
        private const string LABEL = "label";

        // Private variables
        private List<string> createdFiles;
        private List<string> createdDirectories;
        private string mandatorySection;
        private string optionalSection;
        private Framework.Localizer localizer;

        [SetUp]
        public void SetUp() {
            createdFiles = new List<string>();
            createdDirectories = new List<string>();
            mandatorySection = $"mandatory_{Guid.NewGuid():N}";
            optionalSection = $"optional_{Guid.NewGuid():N}";

            CreateSection(LanguageType.English, mandatorySection);
            CreateSection(LanguageType.English, optionalSection);
            CreateSection(LanguageType.Spanish, mandatorySection);
            CreateSection(LanguageType.French, optionalSection);

            var languages = new[] { LanguageType.English, LanguageType.Spanish, LanguageType.French };
            localizer = new Framework.Localizer(new List<string> { mandatorySection }, FileHandlingType.PlainJson, languages);
        }

        [TearDown]
        public void TearDown() {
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
        public async Task TryAddSectionAsync_WithAnExistingSection_LoadsItsLabels() {
            await localizer.InitializeAsync(LanguageType.English);

            Assert.That(await localizer.TryAddSectionAsync(optionalSection), Is.True);
            Assert.That(localizer.GetLabel(optionalSection, LABEL), Is.EqualTo("English"));
        }

        [Test]
        public async Task TryChangeLanguageAsync_WithoutAMandatorySection_KeepsTheCurrentLanguage() {
            LogAssert.ignoreFailingMessages = true;
            await localizer.InitializeAsync(LanguageType.English);

            Assert.That(await localizer.TryChangeLanguageAsync(LanguageType.French), Is.False);

            Assert.That(localizer.Language, Is.EqualTo(LanguageType.English));
            Assert.That(localizer.GetLabel(mandatorySection, LABEL), Is.EqualTo("English"));
        }

        [Test]
        public async Task TryChangeLanguageAsync_WithoutAnOptionalSection_RestoresItWhenTheLanguageHasIt() {
            LogAssert.ignoreFailingMessages = true;
            await localizer.InitializeAsync(LanguageType.English);
            await localizer.TryAddSectionAsync(optionalSection);

            Assert.That(await localizer.TryChangeLanguageAsync(LanguageType.Spanish), Is.True);
            Assert.That(localizer.GetLabel(optionalSection, LABEL), Is.EqualTo($"[{optionalSection}.{LABEL}]"));

            Assert.That(await localizer.TryChangeLanguageAsync(LanguageType.English), Is.True);
            Assert.That(localizer.GetLabel(optionalSection, LABEL), Is.EqualTo("English"));
        }

        [Test]
        public async Task TryAddSectionAndChangeLanguageAsync_WithoutAFileHandler_ReturnFalse() {
            LogAssert.ignoreFailingMessages = true;
            var languages = new[] { LanguageType.English, LanguageType.Spanish };
            var withoutHandler = new Framework.Localizer(new List<string> { mandatorySection }, FileHandlingType.None, languages);

            Assert.That(await withoutHandler.TryAddSectionAsync(optionalSection), Is.False);
            Assert.That(await withoutHandler.TryChangeLanguageAsync(LanguageType.Spanish), Is.False);
        }

        #region Private methods
        private void CreateSection(LanguageType language, string section) {
            var directory = Path.Combine(Application.streamingAssetsPath, "Localizations", $"{language}");
            CreateDirectory(directory);

            var file = Path.Combine(directory, $"{section}.json");
            File.WriteAllText(file, $"{{\"{LABEL}\":\"{language}\"}}");
            createdFiles.Add(file);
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
