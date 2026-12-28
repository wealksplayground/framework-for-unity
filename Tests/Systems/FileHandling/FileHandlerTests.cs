using System;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine.TestTools;
using WealksPlayground.Systems.FileHandling.Runtime.FileHandling;

namespace WealksPlayground.Systems.FileHandling.Tests {
    public class FileHandlerTests {
        // Private variables
        private string directory;
        private string path;

        [SetUp]
        public void SetUp() {
            directory = Path.Combine(Path.GetTempPath(), $"FileHandlerTests_{Guid.NewGuid():N}");
            path = Path.Combine(directory, "file");
        }

        [TearDown]
        public void TearDown() {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }

        [Test]
        public async Task WriteFileAsync_OverAnExistingFile_ReplacesItWithoutLeavingTemporaryFiles() {
            var handler = new JsonFileHandler();

            Assert.That(await handler.WriteFileAsync(path, "first"), Is.True);
            Assert.That(await handler.WriteFileAsync(path, "second"), Is.True);

            Assert.That(await handler.ReadFileAsync(path), Is.EqualTo("second"));
            Assert.That(Directory.GetFiles(directory), Has.Length.EqualTo(1));
        }

        [Test]
        public async Task WriteFileSync_OverAnExistingFile_ReplacesIt() {
            var handler = new JsonFileHandler();
            await handler.WriteFileAsync(path, "first");

            Assert.That(handler.WriteFileSync(path, "second"), Is.True);

            Assert.That(await handler.ReadFileAsync(path), Is.EqualTo("second"));
        }

        [Test]
        [Platform("Win")]
        public async Task WriteFileAsync_WhenTheFileIsLocked_KeepsThePreviousContent() {
            LogAssert.ignoreFailingMessages = true;
            var handler = new JsonFileHandler();
            await handler.WriteFileAsync(path, "first");

            using (File.Open($"{path}.json", FileMode.Open, FileAccess.Read, FileShare.None))
                Assert.That(await handler.WriteFileAsync(path, "second"), Is.False);

            Assert.That(await handler.ReadFileAsync(path), Is.EqualTo("first"));
            Assert.That(Directory.GetFiles(directory), Has.Length.EqualTo(1));
        }

        [Test]
        public async Task AppendFileAsync_AddsTheContentAtTheEnd() {
            var handler = new JsonFileHandler();
            await handler.WriteFileAsync(path, "a");

            Assert.That(await handler.AppendFileAsync(path, "b"), Is.True);
            Assert.That(await handler.ReadFileAsync(path), Is.EqualTo("ab"));
        }

        [Test]
        public async Task AppendFileAsync_WithACompressedFile_AddsTheContentAtTheEnd() {
            var handler = new CompressedJsonFileHandler();
            await handler.WriteFileAsync(path, "a");

            Assert.That(await handler.AppendFileAsync(path, "b"), Is.True);
            Assert.That(await handler.ReadFileAsync(path), Is.EqualTo("ab"));
        }
    }
}
