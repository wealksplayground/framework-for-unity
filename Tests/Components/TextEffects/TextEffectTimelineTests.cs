using System.Linq;
using NUnit.Framework;
using WealksPlayground.Components.TextEffects.Runtime.Enums;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;
using WealksPlayground.Components.TextEffects.Runtime.Timing;

namespace WealksPlayground.Components.TextEffects.Tests {
    public class TextEffectTimelineTests {
        private const float TOLERANCE = 0.0001f;
        private static readonly TransitionTiming STAGGERED = new TransitionTiming(1f, 0.5f);
        private static readonly TransitionTiming SIMULTANEOUS = new TransitionTiming(1f, 0f);

        // Private variables
        private TextEffectTimeline timeline;
        private int shownCount;
        private int hiddenCount;

        [SetUp]
        public void SetUp() {
            timeline = new TextEffectTimeline();
            timeline.Shown += () => shownCount++;
            timeline.Hidden += () => hiddenCount++;
            shownCount = 0;
            hiddenCount = 0;
        }

        [Test]
        public void Appearance_WithStagger_StartsEachCharacterLater() {
            StartText(STAGGERED);
            AssertProgress(0f, 0f, 0f);

            timeline.Advance(1f);
            AssertProgress(1f, 0.5f, 0f);

            timeline.Advance(1f);
            AssertProgress(1f, 1f, 1f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Visible));
            Assert.That(shownCount, Is.EqualTo(1));
        }

        [Test]
        public void Appearance_WithStaggerAndNoDuration_IsATypewriter() {
            StartText(new TransitionTiming(0f, 0.5f));
            AssertProgress(1f, 0f, 0f);

            timeline.Advance(0.75f);
            AssertProgress(1f, 1f, 0f);

            timeline.Advance(0.25f);
            AssertProgress(1f, 1f, 1f);
        }

        [Test]
        public void Appearance_WithoutTransition_IsCompleteFromTheFirstFrame() {
            StartText(default);
            AssertProgress(1f, 1f, 1f);
            Assert.That(timeline.IsComplete, Is.True);
            Assert.That(shownCount, Is.Zero);

            timeline.Advance(0.1f);
            Assert.That(shownCount, Is.EqualTo(1));
        }

        [Test]
        public void Pause_DelaysOnlyTheLaterCharacters() {
            StartText(SIMULTANEOUS, pauses: new[] { new TextPause(1, 0.5f) });

            timeline.Advance(1f);
            AssertProgress(1f, 0.5f, 0.5f);
        }

        [Test]
        public void Pauses_AddUp() {
            StartText(SIMULTANEOUS, pauses: new[] { new TextPause(1, 0.25f), new TextPause(1, 0.25f), new TextPause(2, 0.25f) });

            timeline.Advance(1f);
            AssertProgress(1f, 0.5f, 0.25f);
        }

        [Test]
        public void Pause_WithoutTransition_ShowsTheTextInBlocks() {
            StartText(default, pauses: new[] { new TextPause(2, 0.5f) });
            AssertProgress(1f, 1f, 0f);
            Assert.That(timeline.IsComplete, Is.False);

            timeline.Advance(0.5f);
            AssertProgress(1f, 1f, 1f);
        }

        [Test]
        public void Pause_AtTheEnd_DelaysShownAndTheExitDelay() {
            StartText(SIMULTANEOUS, SIMULTANEOUS, 1f, new[] { new TextPause(3, 0.5f) });

            timeline.Advance(1.25f);
            AssertProgress(1f, 1f, 1f);
            Assert.That(shownCount, Is.Zero);

            timeline.Advance(0.25f);
            Assert.That(shownCount, Is.EqualTo(1));

            timeline.Advance(0.75f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Visible));

            timeline.Advance(0.25f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Disappearing));
        }

        [Test]
        public void Exit_IgnoresThePauses() {
            StartText(default, SIMULTANEOUS, pauses: new[] { new TextPause(1, 5f) });
            timeline.Skip();
            timeline.Hide();

            timeline.Advance(0.5f);
            AssertProgress(0.5f, 0.5f, 0.5f);

            timeline.Advance(0.5f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Hidden));
        }

        [Test]
        public void Skip_DuringAPause_CompletesTheTextAndRaisesShownOnce() {
            StartText(SIMULTANEOUS, pauses: new[] { new TextPause(1, 5f), new TextPause(3, 5f) });
            timeline.Advance(2f);

            timeline.Skip();
            timeline.Skip();
            timeline.Advance(20f);

            AssertProgress(1f, 1f, 1f);
            Assert.That(shownCount, Is.EqualTo(1));
            Assert.That(hiddenCount, Is.Zero);
        }

        [Test]
        public void Skip_DuringTheExit_HidesTheTextAndRaisesHiddenOnce() {
            StartText(default, STAGGERED);
            timeline.Advance(0f);
            timeline.Hide();

            timeline.Skip();
            timeline.Skip();
            timeline.Advance(20f);

            AssertProgress(0f, 0f, 0f);
            Assert.That(hiddenCount, Is.EqualTo(1));
        }

        [Test]
        public void Hide_DuringTheAppearance_LeavesFromTheCurrentProgress() {
            StartText(STAGGERED, SIMULTANEOUS);
            timeline.Advance(1f);

            timeline.Hide();
            AssertProgress(1f, 0.5f, 0f);

            timeline.Advance(0.5f);
            AssertProgress(0.5f, 0.25f, 0f);

            timeline.Advance(0.5f);
            AssertProgress(0f, 0f, 0f);
            Assert.That(hiddenCount, Is.EqualTo(1));
            Assert.That(shownCount, Is.Zero);
        }

        [Test]
        public void Show_DuringTheExit_ComesBackFromTheCurrentProgressWithoutPauses() {
            StartText(SIMULTANEOUS, STAGGERED, pauses: new[] { new TextPause(1, 5f) });
            timeline.Skip();
            timeline.Hide();
            timeline.Advance(0.75f);
            AssertProgress(0.25f, 0.75f, 1f);

            timeline.Show();
            AssertProgress(0.25f, 0.75f, 1f);

            timeline.Advance(0.5f);
            AssertProgress(0.75f, 1f, 1f);

            timeline.Advance(0.25f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Visible));
            Assert.That(shownCount, Is.EqualTo(2));
            Assert.That(hiddenCount, Is.Zero);
        }

        [Test]
        public void ExitDelay_WithHide_LeavesOnlyOnce() {
            StartText(default, SIMULTANEOUS, 1f);
            timeline.Advance(0.5f);

            timeline.Hide();
            timeline.Hide();
            timeline.Advance(0.75f);
            AssertProgress(0.25f, 0.25f, 0.25f);

            timeline.Advance(20f);
            Assert.That(hiddenCount, Is.EqualTo(1));
        }

        [Test]
        public void Hide_WithoutExitDelay_IsTheOnlyWayToLeave() {
            StartText(default, SIMULTANEOUS);

            timeline.Advance(1000f);

            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Visible));
        }

        [TestCase(4f)]
        [TestCase(0.25f)]
        public void Advance_GivesTheSameResultAtAnyFrameRate(float step) {
            StartText(STAGGERED, STAGGERED, 1f);

            for (var time = 0f; time < 4f; time += step)
                timeline.Advance(step);

            AssertProgress(0f, 0.5f, 1f);
            Assert.That(shownCount, Is.EqualTo(1));
        }

        [Test]
        public void SetCharacters_InTheMiddleOfTheAppearance_KeepsTheTime() {
            StartText(STAGGERED);
            timeline.Advance(1f);

            timeline.SetCharacters(new[] { 0, 1, 2 });
            AssertProgress(1f, 0.5f, 0f);

            timeline.SetCharacters(new[] { 0, 1 });
            timeline.Advance(0.5f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Visible));
        }

        [Test]
        public void SetText_WithoutRestarting_KeepsTheTextHidden() {
            timeline.SetText(TextEffectParseResult.Empty, STAGGERED, default, null, false);
            timeline.SetCharacters(new[] { 0, 1, 2 });
            timeline.Advance(10f);

            AssertProgress(0f, 0f, 0f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Hidden));

            timeline.Show();
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Appearing));
        }

        [Test]
        public void SetText_WithoutRestarting_KeepsTheTextVisibleAndWaitsForTheDelayAgain() {
            StartText(default, SIMULTANEOUS, 1f);
            timeline.Advance(0.75f);

            timeline.SetText(TextEffectParseResult.Empty, STAGGERED, SIMULTANEOUS, 1f, false);
            timeline.SetCharacters(new[] { 0, 1, 2 });
            AssertProgress(1f, 1f, 1f);

            timeline.Advance(0.75f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Visible));

            timeline.Advance(0.25f);
            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Disappearing));
        }

        [Test]
        public void SetText_WithoutRestartingDuringTheExit_GoesOnWithTheExit() {
            StartText(default, SIMULTANEOUS);
            timeline.Advance(0f);
            timeline.Hide();
            timeline.Advance(0.5f);

            timeline.SetText(TextEffectParseResult.Empty, default, SIMULTANEOUS, null, false);
            timeline.SetCharacters(new[] { 0, 1, 2 });
            AssertProgress(0.5f, 0.5f, 0.5f);

            timeline.Advance(0.5f);
            Assert.That(hiddenCount, Is.EqualTo(1));
        }

        [Test]
        public void Shown_CanStartAnotherTextFromItsHandler() {
            StartText(default, SIMULTANEOUS, 0f);
            timeline.Shown += () => {
                if (shownCount == 1) StartText(SIMULTANEOUS);
            };

            timeline.Advance(0.5f);

            Assert.That(timeline.State, Is.EqualTo(TextEffectState.Appearing));
            AssertProgress(0f, 0f, 0f);
        }

        [Test]
        public void Speed_DividesTheWaitOfTheLaterCharactersAndNotTheirDuration() {
            StartText(STAGGERED, speeds: new[] { new TextSpeed(1, 2f) });

            timeline.Advance(1f);
            AssertProgress(1f, 0.75f, 0.5f);

            timeline.Advance(0.5f);
            Assert.That(shownCount, Is.EqualTo(1));
        }

        [Test]
        public void Speed_ReplacesThePreviousOne() {
            StartText(STAGGERED, speeds: new[] { new TextSpeed(1, 2f), new TextSpeed(2, 0.5f) });

            timeline.Advance(1.5f);
            AssertProgress(1f, 1f, 0.25f);
        }

        [Test]
        public void Speed_DoesNotChangeThePauses() {
            StartText(STAGGERED, pauses: new[] { new TextPause(1, 0.5f) }, speeds: new[] { new TextSpeed(1, 2f) });

            timeline.Advance(1.25f);
            AssertProgress(1f, 0.5f, 0.25f);
        }

        [Test]
        public void Speed_IsIgnoredByTheExitAndByTheWayBack() {
            StartText(default, STAGGERED, speeds: new[] { new TextSpeed(1, 4f) });
            timeline.Advance(0f);

            timeline.Hide();
            timeline.Advance(1f);
            AssertProgress(0f, 0.5f, 1f);

            StartText(STAGGERED, SIMULTANEOUS, speeds: new[] { new TextSpeed(1, 4f) });
            timeline.Skip();
            timeline.Hide();
            timeline.Advance(0.5f);
            timeline.Show();
            timeline.Advance(0.75f);
            AssertProgress(1f, 0.75f, 0.5f);
        }

        #region Auxiliar functions
        private void StartText(TransitionTiming appearance, TransitionTiming disappearance = default, float? delay = null, TextPause[] pauses = null, TextSpeed[] speeds = null) {
            var text = new TextEffectParseResult(string.Empty, new EffectRange[0], pauses ?? new TextPause[0], speeds ?? new TextSpeed[0], null, null, new string[0]);
            timeline.SetText(text, appearance, disappearance, delay, true);
            timeline.SetCharacters(new[] { 0, 1, 2 });
        }

        // The product is what the two transitions show together
        private void AssertProgress(params float[] expected) {
            var actual = expected.Select((_, i) => {
                timeline.GetProgress(i, out var appearance, out var disappearance);
                return appearance * disappearance;
            });

            Assert.That(actual, Is.EqualTo(expected).Within(TOLERANCE));
        }
        #endregion
    }
}
