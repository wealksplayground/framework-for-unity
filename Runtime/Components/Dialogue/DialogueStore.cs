using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Dialogue.Runtime.Building;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

namespace WealksPlayground.Components.Dialogue.Runtime {
    /// <summary>
    /// Loads a dialogue file into a traversable runtime graph. Dialogues are read
    /// from a fixed root under <c>StreamingAssets/Dialogues</c>; the dialogue is located by name. It resolves
    /// the file handler from the chosen <see cref="FileHandlingType"/>, reads and deserializes the document
    /// with Newtonsoft, and builds the <see cref="DialogueBase"/> graph bound to the given registry.
    /// Subdialogues are resolved lazily through the same entry point, so their files load only when entered.
    /// </summary>
    public static class DialogueStore {
        #region Public calls
        /// <summary>
        /// Loads and builds the dialogue named <paramref name="dialogueName"/> from the fixed
        /// <c>StreamingAssets/Dialogues</c> root. Returns the root <see cref="DialogueBase"/>, or <c>null</c>
        /// when the name is empty, the registry is <c>null</c>, the handler is unavailable, the file cannot be read or
        /// deserialized, the document holds no dialogue graph, or its starting node is missing or leads nowhere.
        /// </summary>
        /// <param name="dialogueName">Dialogue file name without extension, located under the Dialogues root.</param>
        /// <param name="registry">Registry that binds the dialogue's events and functions to game callbacks.</param>
        /// <param name="fileHandlingType">On-disk format of the dialogue files (<c>.json</c> or <c>.jsonz</c>).</param>
        public static async Task<DialogueBase> LoadDialogue(string dialogueName, DialogueRegistry registry, FileHandlingType fileHandlingType = FileHandlingType.PlainJson) {
            if (string.IsNullOrWhiteSpace(dialogueName)) {
                Debug.LogError("A dialogue name is required to load a dialogue.");
                return null;
            }

            if (registry == null) {
                Debug.LogError("A dialogue registry is required to load a dialogue.");
                return null;
            }

            if (!FileHandlerFactory.TryCreate(fileHandlingType, out var fileHandler)) {
                Debug.LogError($"File handling type '{fileHandlingType}' is not valid. The dialogue cannot be read.");
                return null;
            }

            var content = await fileHandler.ReadFileAsync(GetDialoguePath(dialogueName)).ConfigureAwait(false);
            if (content == null) return null;

            if (!new JsonSerializeHandler().TryDeserialize<Import.DialogueDocument>(content, out var document)) return null;

            if (document.Dialogues == null || document.Dialogues.Count == 0 || document.Dialogues[0]?.Nodes == null) {
                Debug.LogError($"The dialogue '{dialogueName}' holds no dialogue graph.");
                return null;
            }

            var index = new DialogueDocumentIndex(document);
            return new DialogueGraphBuilder(index, registry, fileHandlingType).Build();
        }
        #endregion

        #region Auxiliar functions
        // Builds the path (without extension) to a dialogue file by name under the fixed Dialogues root.
        private static string GetDialoguePath(string dialogueName) {
            return Path.Combine(GetRootPath(), dialogueName);
        }

        // The fixed root directory that holds the dialogue files inside StreamingAssets.
        private static string GetRootPath() {
            return Path.Combine(Application.streamingAssetsPath, "Dialogues");
        }
        #endregion
    }
}
