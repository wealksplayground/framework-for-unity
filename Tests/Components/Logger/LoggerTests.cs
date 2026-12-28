using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Components.Logger.Runtime.Enums;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using Framework = WealksPlayground.Components.Logger.Runtime;

namespace WealksPlayground.Components.Logger.Tests {
    public class LoggerTests {
        private const int MESSAGE_COUNT = 500;
        private const int TIMEOUT = 5000;

        // Private variables
        private string rootPath;
        private bool rootExisted;
        private string[] previousFiles;

        [SetUp]
        public void SetUp() {
            rootPath = Path.Combine(Application.persistentDataPath, "Logger");
            rootExisted = Directory.Exists(rootPath);
            previousFiles = GetFiles();
        }

        // The logger always writes to the project's persistent data, so only the files of this test are removed.
        [TearDown]
        public void TearDown() {
            foreach (var file in GetFiles().Except(previousFiles))
                File.Delete(file);

            if (!rootExisted && Directory.Exists(rootPath))
                Directory.Delete(rootPath);
        }

        [Test]
        public void FlushAsync_WhenTheMainThreadBlocksOnIt_StoresEveryMessageOnceAndInOrder() {
            var logger = new Framework.Logger(50, FileHandlingType.PlainJson);
            logger.Initialize(LogLevelType.Trace);
            for (var i = 0; i < MESSAGE_COUNT; i++)
                logger.Trace($"Message {i}");

            Assert.That(logger.FlushAsync().Wait(TIMEOUT), Is.True, "The flush needs the blocked thread to finish.");

            var session = Path.GetFileNameWithoutExtension(GetFiles().Except(previousFiles).Single());
            var messages = Task.Run(() => logger.GetSessionAsync(session)).Result;
            var expected = Enumerable.Range(0, MESSAGE_COUNT).Select(i => $"Message {i}");
            Assert.That(messages.Select(message => message.Message), Is.EqualTo(expected));
        }

        [Test]
        public async Task DeleteSessionAsync_RemovesOnlyThatSession() {
            var logger = CreateLogger();
            logger.Information("Kept");
            await logger.FlushAsync();
            var keptFile = GetFiles().Except(previousFiles).Single();
            var otherLogger = CreateLogger();
            otherLogger.Information("Deleted");
            await otherLogger.FlushAsync();
            var deletedFile = GetFiles().Except(previousFiles).Single(file => file != keptFile);

            Assert.That(await logger.DeleteSessionAsync(Path.GetFileNameWithoutExtension(deletedFile)), Is.True);

            Assert.That(GetFiles().Except(previousFiles), Is.EqualTo(new[] { keptFile }));
        }

        [Test]
        public async Task DeleteSessionAsync_OfTheCurrentSession_DiscardsTheMessagesInMemory() {
            var logger = CreateLogger();
            logger.Information("Stored");
            await logger.FlushAsync();
            var session = Path.GetFileNameWithoutExtension(GetFiles().Except(previousFiles).Single());
            logger.Information("In memory");

            Assert.That(await logger.DeleteSessionAsync(session), Is.True);
            await logger.FlushAsync();
            Assert.That(GetFiles().Except(previousFiles), Is.Empty);

            logger.Information("New");
            await logger.FlushAsync();
            var messages = await logger.GetSessionAsync(session);
            Assert.That(messages.Select(message => message.Message), Is.EqualTo(new[] { "New" }));
        }

        [Test]
        public async Task DeleteSessionAsync_OfASessionWithoutFile_ReturnsTrue() {
            Assert.That(await CreateLogger().DeleteSessionAsync("missing"), Is.True);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("../LoggerTests_outside")]
        public async Task DeleteSessionAsync_WithAnIdentifierThatIsNotASession_DeletesNothing(string session) {
            var outsidePath = Path.Combine(Application.persistentDataPath, "LoggerTests_outside.json");
            File.WriteAllText(outsidePath, string.Empty);
            LogAssert.Expect(LogType.Error, new Regex("is not valid"));

            try {
                Assert.That(await CreateLogger().DeleteSessionAsync(session), Is.False);
                Assert.That(File.Exists(outsidePath), Is.True);
            }
            finally { File.Delete(outsidePath); }
        }

        #region Private methods
        private static Framework.Logger CreateLogger() {
            var logger = new Framework.Logger(0, FileHandlingType.PlainJson);
            logger.Initialize(LogLevelType.Trace);
            return logger;
        }

        private string[] GetFiles() {
            return Directory.Exists(rootPath) ? Directory.GetFiles(rootPath) : Array.Empty<string>();
        }
        #endregion
    }
}
