using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.IO;
using Framework = WealksPlayground.Systems.EasyPersistentSystem.Runtime;

namespace WealksPlayground.Systems.EasyPersistentSystem.Tests {
    public class EasyPersistentSystemTests {
        private const int FILE_SIZE = 200;
        private const int EMPTY_HEADER_SIZE = 64;

        // Private variables
        private string directory;

        [SetUp]
        public void SetUp() {
            directory = Path.Combine(Path.GetTempPath(), $"EasyPersistentSystemTests_{Guid.NewGuid():N}");
            Directory.CreateDirectory(directory);
            ResetSystem();
            Framework.EasyPersistentSystem.Initialize(baseDirectory: directory);
        }

        [TearDown]
        public void TearDown() {
            ResetSystem();
            Directory.Delete(directory, true);
        }

        [Test]
        public async Task SaveAsync_AfterAnInterruptedFirstSave_RecoversTheContainer() {
            LogAssert.ignoreFailingMessages = true;
            // The header is published last, so an interrupted first save leaves it empty.
            var content = Enumerable.Repeat((byte)7, FILE_SIZE).ToArray();
            Array.Clear(content, 0, EMPTY_HEADER_SIZE);
            File.WriteAllBytes(GetPath("interrupted"), content);
            var value = new Vector3(1f, 2f, 3f);

            Assert.That(await Framework.EasyPersistentSystem.SaveAsync(value, "position", "interrupted"), Is.True);
            Assert.That(await Framework.EasyPersistentSystem.LoadAsync<Vector3>("position", "interrupted"), Is.EqualTo(value));
        }

        [Test]
        public async Task SaveAsync_OverAFileOfAnotherFormat_LeavesItUntouched() {
            LogAssert.ignoreFailingMessages = true;
            var content = Enumerable.Repeat((byte)9, FILE_SIZE).ToArray();
            File.WriteAllBytes(GetPath("foreign"), content);

            Assert.That(await Framework.EasyPersistentSystem.SaveAsync(1, "key", "foreign"), Is.False);
            Assert.That(File.ReadAllBytes(GetPath("foreign")), Is.EqualTo(content));
        }

        [Test]
        [Platform("Win,MacOsX")]
        public async Task SaveAsync_WithNamesThatDifferOnlyInCase_SharesTheContainer() {
            const int count = 60;
            var saves = Enumerable.Range(0, count)
                .Select(i => Task.Run(() => Framework.EasyPersistentSystem.SaveAsync(i, $"key{i}", i % 2 == 0 ? "Save" : "save")));

            Assert.That(await Task.WhenAll(saves), Is.All.True);

            for (var i = 0; i < count; i++)
                Assert.That(await Framework.EasyPersistentSystem.LoadAsync<int>($"key{i}", "SAVE"), Is.EqualTo(i));
        }

        [Test]
        public async Task DeleteContainerAsync_RemovesTheFileAndItsKeys() {
            await Framework.EasyPersistentSystem.SaveAsync(1, "key", "deleted");
            await Framework.EasyPersistentSystem.SaveAsync(2, "key", "kept");
            File.WriteAllText($"{GetPath("deleted")}.tmp", "Interrupted compaction");

            Assert.That(await Framework.EasyPersistentSystem.DeleteContainerAsync("deleted"), Is.True);

            Assert.That(Directory.GetFiles(directory), Is.EqualTo(new[] { GetPath("kept") }));
            Assert.That(await Framework.EasyPersistentSystem.ExistsAsync("key", "deleted"), Is.False);
            Assert.That(await Framework.EasyPersistentSystem.LoadAsync<int>("key", "kept"), Is.EqualTo(2));
            Assert.That(await Framework.EasyPersistentSystem.DeleteContainerAsync("deleted"), Is.False);
        }

        [Test]
        public async Task DeleteContainerAsync_WithSavesInProgress_WaitsForThem() {
            const int count = 20;
            var saves = Enumerable.Range(0, count)
                .Select(i => Framework.EasyPersistentSystem.SaveAsync(i, $"key{i}", "busy")).ToArray();

            Assert.That(await Framework.EasyPersistentSystem.DeleteContainerAsync("busy"), Is.True);

            Assert.That(await Task.WhenAll(saves), Is.All.True);
            Assert.That(File.Exists(GetPath("busy")), Is.False);
        }

        // Reads do not take the write lock: with a repeated generation, one that began before the deletion could
        // leave the old index in the cache as the one of the new file.
        [Test]
        public async Task SaveAsync_AfterDeletingTheContainer_DoesNotRepeatAGeneration() {
            await Framework.EasyPersistentSystem.SaveAsync(1, "old", "again");
            await Framework.EasyPersistentSystem.SaveAsync(2, "old", "again");
            var generation = GetGeneration("again");

            await Framework.EasyPersistentSystem.DeleteContainerAsync("again");
            await Framework.EasyPersistentSystem.SaveAsync(3, "new", "again");

            Assert.That(GetGeneration("again"), Is.GreaterThan(generation));
            Assert.That(await Framework.EasyPersistentSystem.GetKeysAsync("again"), Is.EqualTo(new[] { "new" }));
            Assert.That(await Framework.EasyPersistentSystem.LoadAsync<int>("new", "again"), Is.EqualTo(3));
        }

        [Test]
        public async Task DeleteContainerAsync_OfACorruptContainer_LetsItStartAgain() {
            LogAssert.ignoreFailingMessages = true;
            File.WriteAllBytes(GetPath("corrupt"), Enumerable.Repeat((byte)9, FILE_SIZE).ToArray());

            Assert.That(await Framework.EasyPersistentSystem.DeleteContainerAsync("corrupt"), Is.True);
            Assert.That(await Framework.EasyPersistentSystem.SaveAsync(1, "key", "corrupt"), Is.True);
            Assert.That(await Framework.EasyPersistentSystem.LoadAsync<int>("key", "corrupt"), Is.EqualTo(1));
        }

        [Test]
        public async Task SaveAsync_OverAFileOfAnotherFormatVersion_LeavesItUntouched() {
            LogAssert.ignoreFailingMessages = true;
            await Framework.EasyPersistentSystem.SaveAsync(1, "key", "newer");
            var content = File.ReadAllBytes(GetPath("newer"));
            Assert.That(EpsHeader.TryParse(content, out var header), Is.True);
            new EpsHeader(header.FormatVersion + 1, header.Generation, header.IndexOffset, header.IndexLength, header.IndexChecksum, header.ShouldCompact).ToBytes().CopyTo(content, 0);
            File.WriteAllBytes(GetPath("newer"), content);

            Assert.That(await Framework.EasyPersistentSystem.SaveAsync(2, "key", "newer"), Is.False);
            Assert.That(await Framework.EasyPersistentSystem.ExistsAsync("key", "newer"), Is.False);
            Assert.That(await Framework.EasyPersistentSystem.CompactAsync("newer"), Is.False);
            Assert.That(File.ReadAllBytes(GetPath("newer")), Is.EqualTo(content));
        }

        [Test]
        public void ResetOnEnterPlayMode_ClearsTheInitialization() {
            Assert.That(Framework.EasyPersistentSystem.IsInitialized, Is.True);

            ResetSystem();

            Assert.That(Framework.EasyPersistentSystem.IsInitialized, Is.False);
        }

        #region Private methods
        private string GetPath(string container) => Path.Combine(directory, $"{container}.eps");

        private long GetGeneration(string container) {
            using var stream = File.OpenRead(GetPath(container));
            Assert.That(EpsFileReader.TryReadHeader(stream, out var header), Is.True);
            return header.Generation;
        }

        // The system has no public way to go back to its initial state.
        private static void ResetSystem() {
            typeof(Framework.EasyPersistentSystem)
                .GetMethod("ResetOnEnterPlayMode", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, null);
        }
        #endregion
    }
}
