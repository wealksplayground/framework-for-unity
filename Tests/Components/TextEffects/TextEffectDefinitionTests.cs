using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Definitions;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Tests {
    public class TextEffectDefinitionTests {
        private const float FONT_SIZE = 10f;
        private const float TOLERANCE = 0.0001f;

        // Private variables
        private TextEffectDefinition definition;

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(definition);
        }

        [Test]
        public void Wave_MovesInEmAndTravelsInTheReadingDirection() {
            definition = ScriptableObject.CreateInstance<WaveEffectDefinition>();
            var parameters = new Dictionary<string, float> { ["freq"] = 1f, ["amp"] = 0.5f, ["phase"] = 0.25f };

            Assert.That(Apply(parameters, 0, 0.25f).Offset.y, Is.EqualTo(5f).Within(TOLERANCE));
            Assert.That(Apply(parameters, 1, 0.5f).Offset.y, Is.EqualTo(5f).Within(TOLERANCE));
        }

        [Test]
        public void Shake_IsTheSameForTheSameCharacterAndTime() {
            definition = ScriptableObject.CreateInstance<ShakeEffectDefinition>();
            var parameters = new Dictionary<string, float> { ["freq"] = 10f, ["amp"] = 0.5f };

            Assert.That(Apply(parameters, 3, 1.21f).Offset, Is.EqualTo(Apply(parameters, 3, 1.28f).Offset));
            Assert.That(Apply(parameters, 3, 1.21f).Offset, Is.Not.EqualTo(Apply(parameters, 3, 1.31f).Offset));
            Assert.That(Apply(parameters, 3, 1.21f).Offset, Is.Not.EqualTo(Apply(parameters, 4, 1.21f).Offset));
        }

        [Test]
        public void Shake_StaysCentredAndWithinTheAmplitude() {
            definition = ScriptableObject.CreateInstance<ShakeEffectDefinition>();
            var parameters = new Dictionary<string, float> { ["freq"] = 10f, ["amp"] = 0.5f };

            var offsets = Enumerable.Range(0, 2000).Select(i => Apply(parameters, i % 20, i / 200 + 0.05f).Offset).ToList();

            Assert.That(offsets.Max(offset => Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.y))), Is.InRange(4f, 5f));
            Assert.That(offsets.Average(offset => offset.x), Is.Zero.Within(1f));
            Assert.That(offsets.Average(offset => offset.y), Is.Zero.Within(1f));
        }

        [Test]
        public void Rainbow_CyclesTheHueAndKeepsTheOpacity() {
            definition = ScriptableObject.CreateInstance<RainbowEffectDefinition>();
            var parameters = new Dictionary<string, float> { ["speed"] = 1f, ["spread"] = 0.25f, ["sat"] = 1f, ["val"] = 1f };

            AssertColor(Apply(parameters, 0, 0f), 255, 0, 0);
            AssertColor(Apply(parameters, 0, 0.5f), 0, 255, 255);
            AssertColor(Apply(parameters, 0, 1f), 255, 0, 0);
            AssertColor(Apply(parameters, 2, 0f), 0, 255, 255);
        }

        [Test]
        public void Rainbow_WithoutSaturation_IsGrey() {
            definition = ScriptableObject.CreateInstance<RainbowEffectDefinition>();
            var parameters = new Dictionary<string, float> { ["sat"] = 0f, ["val"] = 0.2f };

            AssertColor(Apply(parameters, 0, 0.3f), 51, 51, 51);
        }

        [Test]
        public void Pulse_OscillatesBetweenTheTwoScales() {
            definition = ScriptableObject.CreateInstance<PulseEffectDefinition>();
            var parameters = new Dictionary<string, float> { ["freq"] = 1f, ["min"] = 0.5f, ["max"] = 2f };

            Assert.That(Apply(parameters, 0, 0.25f).Scale, Is.EqualTo(2f).Within(TOLERANCE));
            Assert.That(Apply(parameters, 0, 0.75f).Scale, Is.EqualTo(0.5f).Within(TOLERANCE));
        }

        [Test]
        public void Swing_TiltsToBothSidesAndTravelsInTheReadingDirection() {
            definition = ScriptableObject.CreateInstance<SwingEffectDefinition>();
            var parameters = new Dictionary<string, float> { ["freq"] = 1f, ["angle"] = 20f, ["phase"] = 0.25f };

            Assert.That(Apply(parameters, 0, 0.25f).Rotation, Is.EqualTo(20f).Within(TOLERANCE));
            Assert.That(Apply(parameters, 0, 0.75f).Rotation, Is.EqualTo(-20f).Within(TOLERANCE));
            Assert.That(Apply(parameters, 1, 0.5f).Rotation, Is.EqualTo(20f).Within(TOLERANCE));
        }

        [Test]
        public void Slide_ComesFromTheOriginInEm() {
            definition = ScriptableObject.CreateInstance<SlideTransitionDefinition>();
            var state = ApplyTransition(new Dictionary<string, float> { ["x"] = -2f, ["y"] = 1f }, 0.5f, Vector3.zero);

            AssertOffset(state, -5f, 2.5f);
            Assert.That((int)state.Color.a, Is.EqualTo(38));
        }

        [Test]
        public void Drop_FallsFromTheDistanceInEm() {
            definition = ScriptableObject.CreateInstance<DropTransitionDefinition>();

            AssertOffset(ApplyTransition(new Dictionary<string, float> { ["dist"] = 2f }, 0.5f, Vector3.zero), 0f, 5f);
        }

        [Test]
        public void Slam_WithoutStagger_ScalesFromTheCentreOfTheText() {
            definition = ScriptableObject.CreateInstance<SlamTransitionDefinition>();
            var state = ApplyTransition(new Dictionary<string, float> { ["from"] = 3f }, 0.3f, new Vector3(4f, -2f));

            Assert.That(state.Scale, Is.EqualTo(2.5f).Within(TOLERANCE));
            AssertOffset(state, 6f, -3f);
        }

        [Test]
        public void Slam_WithStagger_ScalesEachCharacterInItsPlace() {
            definition = ScriptableObject.CreateInstance<SlamTransitionDefinition>();
            var state = ApplyTransition(new Dictionary<string, float> { ["from"] = 3f, ["stagger"] = 0.1f }, 0.3f, new Vector3(4f, -2f));

            Assert.That(state.Scale, Is.EqualTo(2.5f).Within(TOLERANCE));
            AssertOffset(state, 0f, 0f);
        }

        [TestCase(0.6f, 1f)]
        [TestCase(0.8f, 0.8f)]
        [TestCase(0.99999f, 1f)]
        public void Slam_AfterTheImpact_ReboundsAndEndsInItsPlace(float progress, float scale) {
            definition = ScriptableObject.CreateInstance<SlamTransitionDefinition>();
            var state = ApplyTransition(new Dictionary<string, float> { ["rebound"] = 0.2f }, progress, Vector3.zero);

            Assert.That(state.Scale, Is.EqualTo(scale).Within(TOLERANCE));
            Assert.That((int)state.Color.a, Is.EqualTo(77));
        }

        // An interrupted appearance stays applied under the exit
        [Test]
        public void Slam_OverAnotherSlam_StaysAsOnePiece() {
            definition = ScriptableObject.CreateInstance<SlamTransitionDefinition>();
            var effect = definition.Create(new TagParams(new Dictionary<string, float> { ["from"] = 3f }));
            var state = new CharState { Scale = 1f };
            var context = new CharContext(0, 0f, 0.3f, FONT_SIZE, new Vector3(4f, 0f));

            effect.Apply(ref state, context);
            effect.Apply(ref state, context);

            Assert.That(state.Scale, Is.EqualTo(6.25f).Within(TOLERANCE));
            AssertOffset(state, 21f, 0f);
        }

        [Test]
        public void Slam_ByDefault_FallsAsOnePiece() {
            var slam = ScriptableObject.CreateInstance<SlamTransitionDefinition>();
            definition = slam;

            Assert.That(slam.Duration, Is.EqualTo(0.25f));
            Assert.That(slam.Stagger, Is.Zero);
        }

        #region Auxiliar functions
        private CharState Apply(Dictionary<string, float> parameters, int index, float time) {
            var state = new CharState { Scale = 1f, Color = new Color32(10, 20, 30, 77) };
            definition.Create(new TagParams(parameters)).Apply(ref state, new CharContext(index, time, 1f, FONT_SIZE));
            return state;
        }

        private CharState ApplyTransition(Dictionary<string, float> parameters, float progress, Vector3 position) {
            var state = new CharState { Scale = 1f, Color = new Color32(10, 20, 30, 77) };
            definition.Create(new TagParams(parameters)).Apply(ref state, new CharContext(0, 0f, progress, FONT_SIZE, position));
            return state;
        }

        private static void AssertOffset(CharState state, float x, float y) {
            Assert.That(state.Offset.x, Is.EqualTo(x).Within(TOLERANCE));
            Assert.That(state.Offset.y, Is.EqualTo(y).Within(TOLERANCE));
        }

        private static void AssertColor(CharState state, int red, int green, int blue) {
            Assert.That((int)state.Color.r, Is.EqualTo(red).Within(1));
            Assert.That((int)state.Color.g, Is.EqualTo(green).Within(1));
            Assert.That((int)state.Color.b, Is.EqualTo(blue).Within(1));
            Assert.That((int)state.Color.a, Is.EqualTo(77));
        }
        #endregion
    }
}
