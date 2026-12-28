using System;

namespace WealksPlayground.Components.TextEffects.Runtime.Parsing {
    internal readonly struct TagToken {
        public int Position { get; }
        public int Length { get; }
        public bool IsClosing { get; }
        public string Name { get; }
        public string Arguments { get; }

        // Private variables
        private static readonly char[] TAG_LIMITS = { '<', '>' };

        private TagToken(int position, string content) {
            Position = position;
            Length = content.Length + 2;
            IsClosing = content.StartsWith("/", StringComparison.Ordinal);

            var nameStart = IsClosing ? 1 : 0;
            var nameEnd = FindNameEnd(content, nameStart);
            Name = content.Substring(nameStart, nameEnd - nameStart);
            Arguments = content.Substring(nameEnd);
        }

        #region Public methods
        // Like TextMeshPro, a second '<' before the '>' means that the first one is plain text
        public static bool TryRead(string text, int position, out TagToken token) {
            var limit = text.IndexOfAny(TAG_LIMITS, position + 1);
            var isTag = limit >= 0 && text[limit] == '>';
            token = isTag ? new TagToken(position, text.Substring(position + 1, limit - position - 1)) : default;
            return isTag;
        }

        public bool IsNamed(string name) {
            return string.Equals(Name, name, StringComparison.OrdinalIgnoreCase);
        }

        public string[] SplitArguments() {
            return Arguments.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        }
        #endregion

        #region Auxiliar functions
        private static int FindNameEnd(string content, int start) {
            var end = start;
            while (end < content.Length && content[end] != '=' && !char.IsWhiteSpace(content[end]))
                end++;
            return end;
        }
        #endregion
    }
}
