using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Components.Dialogue.Runtime;
using WealksPlayground.Components.Dialogue.Runtime.Building;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;
using WealksPlayground.Components.Dialogue.Runtime.Import;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using Framework = WealksPlayground.Components.Dialogue.Runtime;

namespace WealksPlayground.Components.Dialogue.Tests {
    public class DialogueTests {
        // Start node > branch driven by the "condition" function, whose outputs lead nowhere.
        private const string BRANCH_DOCUMENT = @"{
            ""Functions"": [{ ""Id"": 1, ""Name"": ""condition"", ""ReturnType"": 1 }],
            ""Dialogues"": [{ ""Id"": 1, ""Nodes"": [
                { ""Id"": 1, ""Type"": 1, ""Ports"": [{ ""Id"": 1, ""Position"": 0, ""Direction"": 2, ""Kind"": 1 }] },
                { ""Id"": 2, ""Type"": 17, ""Ports"": [
                    { ""Id"": 2, ""Position"": 0, ""Direction"": 1, ""Kind"": 1 },
                    { ""Id"": 3, ""Position"": 1, ""Direction"": 1, ""Kind"": 2 }] },
                { ""Id"": 3, ""Type"": 16, ""Content"": { ""EntityId"": 1 }, ""Ports"": [{ ""Id"": 4, ""Position"": 0, ""Direction"": 2, ""Kind"": 2 }] }
            ] }],
            ""Relations"": [{ ""OutputPortId"": 1, ""InputPortId"": 2 }, { ""OutputPortId"": 4, ""InputPortId"": 3 }]
        }";

        // Private variables
        private Framework.Dialogue dialogue;
        private int startCount;
        private int endCount;
        private List<string> createdDirectories;
        private string createdFile;

        [SetUp]
        public void SetUp() {
            startCount = 0;
            endCount = 0;
            dialogue = new Framework.Dialogue();
            dialogue.OnDialogueStart += _ => startCount++;
            dialogue.OnDialogueEnd += () => endCount++;
            createdDirectories = new List<string>();
            createdFile = null;
        }

        [TearDown]
        public void TearDown() {
            if (createdFile != null) {
                File.Delete(createdFile);
                File.Delete($"{createdFile}.meta");
            }

            for (var i = createdDirectories.Count - 1; i >= 0; --i) {
                Directory.Delete(createdDirectories[i]);
                File.Delete($"{createdDirectories[i]}.meta");
            }
        }

        [Test]
        public void StartDialogue_WithABranchAsRoot_EvaluatesItThenAndNotWhenBuilding() {
            var evaluations = 0;
            var registry = new DialogueRegistry();
            registry.RegisterFunction<bool>("condition", _ => {
                evaluations++;
                return true;
            });
            var document = JsonConvert.DeserializeObject<DialogueDocument>(BRANCH_DOCUMENT);

            var root = new DialogueGraphBuilder(new DialogueDocumentIndex(document), registry, FileHandlingType.PlainJson).Build();
            Assert.That(root, Is.Not.Null);
            Assert.That(evaluations, Is.Zero);

            dialogue.StartDialogue(root);
            Assert.That(evaluations, Is.EqualTo(1));
            Assert.That(startCount, Is.Zero);
            Assert.That(endCount, Is.EqualTo(1));
        }

        [Test]
        public async Task EndDialogue_WhileASubdialogueLoads_CancelsIt() {
            var loading = new TaskCompletionSource<DialogueBase>();
            dialogue.StartDialogue(new DialogueSubdialogue(() => loading.Task));

            dialogue.EndDialogue();
            loading.SetResult(CreateEmptySubdialogue());
            await Task.Delay(50);

            Assert.That(startCount, Is.EqualTo(1));
        }

        [Test]
        public async Task StartDialogue_WithASubdialogue_JumpsToIt() {
            dialogue.StartDialogue(new DialogueSubdialogue(() => Task.FromResult<DialogueBase>(CreateEmptySubdialogue())));
            await Task.Delay(50);

            Assert.That(startCount, Is.EqualTo(2));
        }

        [TestCase("")]
        [TestCase("{ \"Dialogues\": [] }")]
        [TestCase("{ \"Dialogues\": [null] }")]
        [TestCase("{ \"Dialogues\": [{ \"Id\": 1 }] }")]
        public async Task LoadDialogue_FromAFileWithoutAGraph_ReturnsNull(string content) {
            LogAssert.ignoreFailingMessages = true;
            CreateDialogueFile(content);

            Assert.That(await DialogueStore.LoadDialogue(Path.GetFileNameWithoutExtension(createdFile), new DialogueRegistry()), Is.Null);
        }

        [Test]
        public async Task LoadDialogue_WithoutAName_ReturnsNull() {
            LogAssert.ignoreFailingMessages = true;

            Assert.That(await DialogueStore.LoadDialogue(null, new DialogueRegistry()), Is.Null);
        }

        #region Private methods
        // The store always reads from StreamingAssets, so the file has a unique name and is removed afterwards.
        private void CreateDialogueFile(string content) {
            CreateDirectory(Path.Combine(Application.streamingAssetsPath, "Dialogues"));
            createdFile = Path.Combine(Application.streamingAssetsPath, "Dialogues", $"dialogue_{Guid.NewGuid():N}.json");
            File.WriteAllText(createdFile, content);
        }

        private void CreateDirectory(string directory) {
            if (!Directory.Exists(directory)) {
                CreateDirectory(Path.GetDirectoryName(directory));
                Directory.CreateDirectory(directory);
                createdDirectories.Add(directory);
            }
        }

        private static DialogueSubdialogue CreateEmptySubdialogue() {
            return new DialogueSubdialogue(() => Task.FromResult<DialogueBase>(null));
        }
        #endregion
    }
}
