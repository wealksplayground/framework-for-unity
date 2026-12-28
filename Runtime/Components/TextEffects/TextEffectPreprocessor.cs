using TMPro;
using WealksPlayground.Components.TextEffects.Runtime.Parsing;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime {
    // TextMeshPro calls it several times for the same text, for layout and for the mesh, so only a different
    // source is parsed again and counts as a new version
    internal sealed class TextEffectPreprocessor : ITextPreprocessor {
        public TextEffectParseResult Result { get; private set; }
        public int Version { get; private set; }

        // Private variables
        private readonly TextEffectParser parser;
        private string source;
        private bool isResultInUse;

        public TextEffectPreprocessor(TextEffectParser parser) {
            this.parser = parser;
        }

        #region Public methods
        public string PreprocessText(string text) {
            isResultInUse = true;

            if (Result == null || text != source) {
                source = text;
                Result = parser.Parse(text);
                Version++;
            }

            return Result.CleanText;
        }

        // SetCharArray and the SetText overloads without a plain string skip the preprocessor. Then the mesh
        // does not belong to the last result, and its ranges must not be used
        public bool TryTakeResult(out TextEffectParseResult result) {
            result = isResultInUse ? Result : null;
            isResultInUse = false;
            return result != null;
        }
        #endregion
    }
}
