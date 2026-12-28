using System.Globalization;
using NUnit.Framework;
using WealksPlayground.Components.TextEffects.Runtime.Parsing;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Tests {
    public class TextEffectParserTests {
        private const string SPECIFICATION_EXAMPLE =
            "<in fade dur=0.3 stagger=0.04><out drop dur=0.2 delay=2>" +
            "Cuidado con el <wave freq=2 amp=0.1><rainbow speed=0.5>dragón</rainbow></wave>...<pause=0.5> ¡corre!";

        // Private variables
        private TextEffectParser parser;

        [SetUp]
        public void SetUp() {
            var tagSet = new TextEffectTagSet();
            tagSet.TryAddEffect("wave", "freq", "amp", "phase");
            tagSet.TryAddEffect("rainbow", "speed", "spread", "sat", "val");
            tagSet.TryAddTransition("fade");
            tagSet.TryAddTransition("drop", "dist");
            parser = new TextEffectParser(tagSet);
        }

        [Test]
        public void Parse_WithTheSpecificationExample_ReturnsTextRangesPausesAndTransitions() {
            var result = parser.Parse(SPECIFICATION_EXAMPLE);

            Assert.That(result.CleanText, Is.EqualTo("Cuidado con el dragón... ¡corre!"));
            Assert.That(result.Warnings, Is.Empty);

            Assert.That(result.Ranges, Has.Count.EqualTo(2));
            AssertRange(result, 0, "wave", "dragón");
            AssertRange(result, 1, "rainbow", "dragón");
            Assert.That(result.Ranges[0].Parameters.Get("freq", 0f), Is.EqualTo(2f));
            Assert.That(result.Ranges[0].Parameters.Get("amp", 0f), Is.EqualTo(0.1f));
            Assert.That(result.Ranges[1].Parameters.Get("speed", 0f), Is.EqualTo(0.5f));

            Assert.That(result.Pauses, Has.Count.EqualTo(1));
            Assert.That(result.Pauses[0].Position, Is.EqualTo(result.CleanText.IndexOf(" ¡corre!")));
            Assert.That(result.Pauses[0].Duration, Is.EqualTo(0.5f));

            Assert.That(result.Appearance.Preset, Is.EqualTo("fade"));
            Assert.That(result.Appearance.GetDuration(0f), Is.EqualTo(0.3f));
            Assert.That(result.Appearance.GetStagger(0f), Is.EqualTo(0.04f));
            Assert.That(result.Disappearance.Preset, Is.EqualTo("drop"));
            Assert.That(result.Disappearance.TryGetDelay(out var delay), Is.True);
            Assert.That(delay, Is.EqualTo(2f));
        }

        [Test]
        public void Parse_WithTheSpanishCulture_ReadsNumbersWithADot() {
            var previousCulture = CultureInfo.CurrentCulture;

            try {
                CultureInfo.CurrentCulture = new CultureInfo("es-ES");
                var result = parser.Parse("<wave freq=2.5 amp=0,1>a</wave>");

                Assert.That(result.Ranges[0].Parameters.Get("freq", 0f), Is.EqualTo(2.5f));
                Assert.That(result.Ranges[0].Parameters.TryGet("amp", out _), Is.False);
                Assert.That(result.Warnings, Has.Count.EqualTo(1));
            } finally {
                CultureInfo.CurrentCulture = previousCulture;
            }
        }

        [Test]
        public void Parse_WithNativeTags_KeepsThemAndCountsThemInTheRanges() {
            var result = parser.Parse("<b>uno</b> <wave><color=#FF0000>dos</color>\n<sprite=0></wave> <size=50%>tres</size>");

            Assert.That(result.CleanText, Is.EqualTo("<b>uno</b> <color=#FF0000>dos</color>\n<sprite=0> <size=50%>tres</size>"));
            AssertRange(result, 0, "wave", "<color=#FF0000>dos</color>\n<sprite=0>");
            Assert.That(result.Warnings, Is.Empty);
        }

        [Test]
        public void Parse_WithOverlappedTags_ClosesEachOneByName() {
            var result = parser.Parse("<wave>ab<rainbow>cd</wave>ef</rainbow>");

            AssertRange(result, 0, "wave", "abcd");
            AssertRange(result, 1, "rainbow", "cdef");
        }

        [Test]
        public void Parse_WithTheSameTagNested_ClosesTheInnerOneFirst() {
            var result = parser.Parse("<wave freq=1>a<wave freq=2>b</wave>c</wave>");

            AssertRange(result, 0, "wave", "abc");
            AssertRange(result, 1, "wave", "b");
            Assert.That(result.Ranges[1].Parameters.Get("freq", 0f), Is.EqualTo(2f));
        }

        [Test]
        public void Parse_WithAnUnclosedTag_ReachesTheEndOfTheText() {
            var result = parser.Parse("a<wave>bc");

            AssertRange(result, 0, "wave", "bc");
            Assert.That(result.Warnings, Is.Empty);
        }

        [Test]
        public void Parse_WithAClosingTagThatWasNotOpened_RemovesItAndWarns() {
            var result = parser.Parse("a</wave>b</in>c");

            Assert.That(result.CleanText, Is.EqualTo("abc"));
            Assert.That(result.Ranges, Is.Empty);
            Assert.That(result.Warnings, Has.Count.EqualTo(2));
        }

        [TestCase("a <foo bar=1>b</foo>")]
        [TestCase("3 < 5 > 2")]
        [TestCase("a < b")]
        [TestCase("<>")]
        [TestCase("< wave>a")]
        [TestCase("<waves>a")]
        [TestCase("<wave")]
        public void Parse_WithoutKnownTags_LeavesTheTextIntact(string source) {
            var result = parser.Parse(source);

            Assert.That(result.CleanText, Is.EqualTo(source));
            Assert.That(result.Ranges, Is.Empty);
            Assert.That(result.Warnings, Is.Empty);
        }

        [Test]
        public void Parse_WithALooseBracketBeforeATag_StillReadsTheTag() {
            var result = parser.Parse("a < b <wave>c</wave>");

            Assert.That(result.CleanText, Is.EqualTo("a < b c"));
            AssertRange(result, 0, "wave", "c");
        }

        [Test]
        public void Parse_InsideNoParse_KeepsTheTagsAsText() {
            var result = parser.Parse("<noparse><wave>a</wave><pause=1><speed=2></noparse><wave>b</wave>");

            Assert.That(result.CleanText, Is.EqualTo("<noparse><wave>a</wave><pause=1><speed=2></noparse>b"));
            Assert.That(result.Pauses, Is.Empty);
            Assert.That(result.Speeds, Is.Empty);
            Assert.That(result.Ranges, Has.Count.EqualTo(1));
            AssertRange(result, 0, "wave", "b");
        }

        [TestCase("<wave foo=1 freq=2>a")]
        [TestCase("<wave freq=2 amp=abc>a")]
        [TestCase("<wave freq=2 amp=>a")]
        [TestCase("<wave freq=2 amp>a")]
        [TestCase("<wave freq=2 amp=NaN>a")]
        [TestCase("<wave freq=2 freq=3>a")]
        [TestCase("<wave=5 freq=2>a")]
        public void Parse_WithAWrongParameter_IgnoresItWarnsAndKeepsTheRest(string source) {
            var result = parser.Parse(source);

            Assert.That(result.CleanText, Is.EqualTo("a"));
            Assert.That(result.Ranges[0].Parameters.Get("freq", 0f), Is.EqualTo(2f));
            Assert.That(result.Ranges[0].Parameters.Get("amp", 7f), Is.EqualTo(7f));
            Assert.That(result.Warnings, Has.Count.EqualTo(1));
        }

        [Test]
        public void Parse_WithSeveralTransitions_UsesTheFirstOfEachKindAndWarns() {
            var result = parser.Parse("<in fade><in drop><out drop dist=2><out fade>a");

            Assert.That(result.CleanText, Is.EqualTo("a"));
            Assert.That(result.Appearance.Preset, Is.EqualTo("fade"));
            Assert.That(result.Disappearance.Preset, Is.EqualTo("drop"));
            Assert.That(result.Disappearance.Parameters.Get("dist", 0f), Is.EqualTo(2f));
            Assert.That(result.Warnings, Has.Count.EqualTo(2));
        }

        [TestCase("<in>a")]
        [TestCase("<in foo dur=1>a")]
        [TestCase("<in dur=1>a")]
        public void Parse_WithoutAKnownPreset_IgnoresTheTransitionAndWarns(string source) {
            var result = parser.Parse(source);

            Assert.That(result.CleanText, Is.EqualTo("a"));
            Assert.That(result.Appearance, Is.Null);
            Assert.That(result.Warnings, Has.Count.EqualTo(1));
        }

        [TestCase("<in fade delay=2>a")]
        [TestCase("<in fade dur=-1>a")]
        [TestCase("<in fade dist=1>a")]
        public void Parse_WithAParameterThatTheTransitionRejects_IgnoresItAndWarns(string source) {
            var result = parser.Parse(source);

            Assert.That(result.Appearance.TryGetDelay(out _), Is.False);
            Assert.That(result.Appearance.GetDuration(9f), Is.EqualTo(9f));
            Assert.That(result.Appearance.Parameters.TryGet("dist", out _), Is.False);
            Assert.That(result.Warnings, Has.Count.EqualTo(1));
        }

        [Test]
        public void Parse_WithSeveralPauses_KeepsEveryPosition() {
            var result = parser.Parse("a<pause=0.5><pause=1>b<pause=2>");

            Assert.That(result.CleanText, Is.EqualTo("ab"));
            Assert.That(result.Pauses, Has.Count.EqualTo(3));
            Assert.That(result.Pauses[0].Position, Is.EqualTo(1));
            Assert.That(result.Pauses[1].Position, Is.EqualTo(1));
            Assert.That(result.Pauses[2].Position, Is.EqualTo(2));
        }

        [TestCase("a<pause=-1>b")]
        [TestCase("a<pause=abc>b")]
        [TestCase("a<pause=0,5>b")]
        [TestCase("a<pause>b")]
        [TestCase("a<pause 1>b")]
        public void Parse_WithAWrongPause_IgnoresItAndWarns(string source) {
            var result = parser.Parse(source);

            Assert.That(result.CleanText, Is.EqualTo("ab"));
            Assert.That(result.Pauses, Is.Empty);
            Assert.That(result.Warnings, Has.Count.EqualTo(1));
        }

        [Test]
        public void Parse_WithSeveralSpeeds_KeepsEveryPosition() {
            var result = parser.Parse("a<speed=2.5>b<speed=0.5>c");

            Assert.That(result.CleanText, Is.EqualTo("abc"));
            Assert.That(result.Warnings, Is.Empty);
            Assert.That(result.Speeds, Has.Count.EqualTo(2));
            Assert.That(result.Speeds[0].Position, Is.EqualTo(1));
            Assert.That(result.Speeds[0].Multiplier, Is.EqualTo(2.5f));
            Assert.That(result.Speeds[1].Position, Is.EqualTo(2));
            Assert.That(result.Speeds[1].Multiplier, Is.EqualTo(0.5f));
        }

        [TestCase("a<speed=0>b")]
        [TestCase("a<speed=-1>b")]
        [TestCase("a<speed=abc>b")]
        [TestCase("a<speed=0,5>b")]
        [TestCase("a<speed>b")]
        [TestCase("a</speed>b")]
        public void Parse_WithAWrongSpeed_IgnoresItAndWarns(string source) {
            var result = parser.Parse(source);

            Assert.That(result.CleanText, Is.EqualTo("ab"));
            Assert.That(result.Speeds, Is.Empty);
            Assert.That(result.Warnings, Has.Count.EqualTo(1));
        }

        [Test]
        public void Parse_WithUpperCaseTags_ReturnsTheRegisteredNames() {
            var result = parser.Parse("<IN Fade DUR=1><WAVE FREQ=2>a</Wave>");

            Assert.That(result.Appearance.Preset, Is.EqualTo("fade"));
            Assert.That(result.Appearance.GetDuration(0f), Is.EqualTo(1f));
            AssertRange(result, 0, "wave", "a");
            Assert.That(result.Ranges[0].Parameters.Get("freq", 0f), Is.EqualTo(2f));
        }

        [Test]
        public void Parse_Repeated_DoesNotCarryStateOver() {
            var first = parser.Parse("<in fade><noparse><wave>a");
            parser.Parse("<wave>b<pause=1><speed=2><foo=1></pause>");
            var second = parser.Parse("<in fade><noparse><wave>a");

            Assert.That(second.CleanText, Is.EqualTo(first.CleanText));
            Assert.That(second.Ranges, Is.Empty);
            Assert.That(second.Pauses, Is.Empty);
            Assert.That(second.Speeds, Is.Empty);
            Assert.That(second.Warnings, Is.Empty);
            Assert.That(second.Appearance.Preset, Is.EqualTo("fade"));
        }

        [TestCase(null)]
        [TestCase("")]
        public void Parse_WithoutText_ReturnsAnEmptyResult(string source) {
            var result = parser.Parse(source);

            Assert.That(result.CleanText, Is.Empty);
            Assert.That(result.Ranges, Is.Empty);
            Assert.That(result.Appearance, Is.Null);
            Assert.That(result.Disappearance, Is.Null);
        }

        [TestCase("color")]
        [TestCase("SIZE")]
        [TestCase("noparse")]
        [TestCase("in")]
        [TestCase("pause")]
        [TestCase("speed")]
        [TestCase("wave")]
        [TestCase("two words")]
        [TestCase("")]
        [TestCase(null)]
        public void TryAddEffect_WithANameThatIsNotAvailable_ReturnsFalse(string tag) {
            var tagSet = new TextEffectTagSet();
            tagSet.TryAddEffect("wave");

            Assert.That(tagSet.TryAddEffect(tag), Is.False);
        }

        [Test]
        public void TryAddTransition_WithTheNameOfANativeTag_ReturnsTrue() {
            Assert.That(new TextEffectTagSet().TryAddTransition("scale"), Is.True);
        }

        #region Auxiliar functions
        private static void AssertRange(TextEffectParseResult result, int index, string tag, string text) {
            var range = result.Ranges[index];

            Assert.That(range.Tag, Is.EqualTo(tag));
            Assert.That(result.CleanText.Substring(range.Start, range.End - range.Start), Is.EqualTo(text));
        }
        #endregion
    }
}
