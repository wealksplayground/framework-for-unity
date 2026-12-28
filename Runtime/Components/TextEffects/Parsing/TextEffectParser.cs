using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Parsing {
    /// <summary>
    /// Splits a text into the clean text for TextMeshPro and the effects, transitions, pauses and changes of
    /// pace that its tags describe. The same source always gives the same result.
    /// </summary>
    public sealed class TextEffectParser {
        private const string NO_PARSE_TAG = "noparse";

        // Private variables
        private readonly TextEffectTagSet tagSet;
        private readonly StringBuilder cleanText = new StringBuilder();
        private readonly List<int> openRangeIndexes = new List<int>();
        private List<EffectRange> ranges;
        private List<TextPause> pauses;
        private List<TextSpeed> speeds;
        private List<string> warnings;
        private TransitionTag appearance;
        private TransitionTag disappearance;
        private bool isInsideNoParse;

        /// <summary>Initializes a new instance of the <see cref="TextEffectParser"/> class.</summary>
        /// <param name="tagSet">Tags that the parser recognises.</param>
        public TextEffectParser(TextEffectTagSet tagSet) {
            this.tagSet = tagSet;
        }

        #region Public methods
        /// <summary>Parses a text. A <c>null</c> source is handled as an empty text.</summary>
        /// <param name="source">Text with effect tags and native TextMeshPro tags.</param>
        public TextEffectParseResult Parse(string source) {
            ResetState();
            ReadSource(source ?? string.Empty);
            CloseOpenRanges();

            return new TextEffectParseResult(cleanText.ToString(), ranges, pauses, speeds, appearance, disappearance, warnings);
        }
        #endregion

        #region Private methods
        private void ResetState() {
            cleanText.Clear();
            openRangeIndexes.Clear();
            ranges = new List<EffectRange>();
            pauses = new List<TextPause>();
            speeds = new List<TextSpeed>();
            warnings = new List<string>();
            appearance = null;
            disappearance = null;
            isInsideNoParse = false;
        }

        private void ReadSource(string source) {
            var position = 0;

            while (position < source.Length) {
                var length = 1;
                var isConsumed = false;

                if (source[position] == '<' && TagToken.TryRead(source, position, out var tag)) {
                    length = tag.Length;
                    isConsumed = TryConsumeTag(tag);
                }

                if (!isConsumed) cleanText.Append(source, position, length);
                position += length;
            }
        }

        private bool TryConsumeTag(in TagToken tag) {
            if (tag.IsNamed(NO_PARSE_TAG)) {
                isInsideNoParse = !tag.IsClosing;
                return false;
            }

            return !isInsideNoParse && (TryConsumeSingleTag(tag) || TryConsumeEffect(tag));
        }

        private bool TryConsumeSingleTag(in TagToken tag) {
            var isAppearance = tag.IsNamed(TextEffectTagSet.APPEARANCE_TAG);
            var isDisappearance = tag.IsNamed(TextEffectTagSet.DISAPPEARANCE_TAG);
            var isPause = tag.IsNamed(TextEffectTagSet.PAUSE_TAG);
            var isSpeed = tag.IsNamed(TextEffectTagSet.SPEED_TAG);

            if (isAppearance || isDisappearance || isPause || isSpeed) {
                if (tag.IsClosing) Warn(tag, "this tag has no closing form");
                else if (isPause) AddPause(tag);
                else if (isSpeed) AddSpeed(tag);
                else if (isAppearance) SetTransition(tag, TagKind.Appearance, ref appearance);
                else SetTransition(tag, TagKind.Disappearance, ref disappearance);
                return true;
            }

            return false;
        }

        private bool TryConsumeEffect(in TagToken tag) {
            if (tagSet.TryGetEffect(tag.Name, out var schema)) {
                if (tag.IsClosing) CloseRange(tag);
                else OpenRange(tag, schema);
                return true;
            }

            return false;
        }

        private void AddPause(in TagToken tag) {
            if (TryReadValue(tag, out var duration) && duration >= 0f) pauses.Add(new TextPause(cleanText.Length, duration));
            else Warn(tag, "a pause needs a number of seconds that is not negative, as in <pause=0.5>; it is ignored");
        }

        private void AddSpeed(in TagToken tag) {
            if (TryReadValue(tag, out var multiplier) && multiplier > 0f) speeds.Add(new TextSpeed(cleanText.Length, multiplier));
            else Warn(tag, "a speed needs a number greater than zero, as in <speed=2>; it is ignored");
        }

        private void SetTransition(in TagToken tag, TagKind kind, ref TransitionTag transition) {
            var arguments = tag.SplitArguments();

            if (arguments.Length > 0 && tagSet.TryGetTransition(arguments[0], out var schema)) {
                if (transition == null) transition = new TransitionTag(schema.Name, ReadParameters(tag, arguments, 1, schema, kind));
                else Warn(tag, "only the first tag of this kind is used");
            } else {
                Warn(tag, "the first word must be a known preset; the tag is ignored");
            }
        }

        private void OpenRange(in TagToken tag, TagSchema schema) {
            var parameters = ReadParameters(tag, tag.SplitArguments(), 0, schema, TagKind.Effect);

            openRangeIndexes.Add(ranges.Count);
            ranges.Add(new EffectRange(schema.Name, cleanText.Length, cleanText.Length, parameters));
        }

        private void CloseRange(in TagToken tag) {
            for (var i = openRangeIndexes.Count - 1; i >= 0; i--) {
                var rangeIndex = openRangeIndexes[i];

                if (tag.IsNamed(ranges[rangeIndex].Tag)) {
                    ranges[rangeIndex] = ranges[rangeIndex].WithEnd(cleanText.Length);
                    openRangeIndexes.RemoveAt(i);
                    return;
                }
            }

            Warn(tag, "there is no open tag to close");
        }

        private void CloseOpenRanges() {
            foreach (var rangeIndex in openRangeIndexes)
                ranges[rangeIndex] = ranges[rangeIndex].WithEnd(cleanText.Length);
        }

        private TagParams ReadParameters(in TagToken tag, string[] arguments, int firstArgument, TagSchema schema, TagKind kind) {
            var values = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);

            for (var i = firstArgument; i < arguments.Length; i++)
                ReadParameter(tag, arguments[i], schema, kind, values);

            return new TagParams(values);
        }

        private void ReadParameter(in TagToken tag, string argument, TagSchema schema, TagKind kind, Dictionary<string, float> values) {
            var separator = argument.IndexOf('=');
            var name = separator < 0 ? argument : argument.Substring(0, separator);
            var isTiming = IsTimingParameter(name, kind);

            if (isTiming || schema.HasParameter(name)) {
                var isNumber = TryParseNumber(argument.Substring(separator + 1), out var value);

                if (separator < 0 || !isNumber || (isTiming && value < 0f)) Warn(tag, $"'{argument}' is not a valid value; the default is used");
                else if (!values.TryAdd(name, value)) Warn(tag, $"'{name}' is repeated; the first value is used");
            } else {
                Warn(tag, $"unknown parameter '{argument}'; it is ignored");
            }
        }

        private void Warn(in TagToken tag, string message) {
            var slash = tag.IsClosing ? "/" : string.Empty;
            warnings.Add($"<{slash}{tag.Name}> at position {tag.Position}: {message}.");
        }
        #endregion

        #region Auxiliar functions
        private static bool IsTimingParameter(string name, TagKind kind) {
            if (IsSameName(name, TransitionTag.DELAY_PARAMETER)) return kind == TagKind.Disappearance;

            return kind != TagKind.Effect
                && (IsSameName(name, TransitionTag.DURATION_PARAMETER) || IsSameName(name, TransitionTag.STAGGER_PARAMETER));
        }

        private static bool IsSameName(string left, string right) {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }

        private static bool TryReadValue(in TagToken tag, out float value) {
            value = 0f;
            return tag.Arguments.StartsWith("=", StringComparison.Ordinal) && TryParseNumber(tag.Arguments.Substring(1), out value);
        }

        // "NaN" and "Infinity" parse as numbers, but they would break the mesh
        private static bool TryParseNumber(string text, out float value) {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && !float.IsNaN(value) && !float.IsInfinity(value);
        }
        #endregion
    }
}
