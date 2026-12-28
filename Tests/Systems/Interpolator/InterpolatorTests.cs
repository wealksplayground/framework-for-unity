using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;
using WealksPlayground.Systems.Interpolator.Runtime.Enums;
using Framework = WealksPlayground.Systems.Interpolator.Runtime;

namespace WealksPlayground.Systems.Interpolator.Tests {
    public class InterpolatorTests {
        [Test]
        public void Update_WhenACallbackRemovesInterpolations_CompletesOnlyTheRest() {
            var interpolator = new Framework.Interpolator();
            var completed = string.Empty;
            AddLerp(interpolator, "a", () => completed += "a");
            AddLerp(interpolator, "b", () => completed += "b");
            AddLerp(interpolator, "c", () => completed += "c", () => {
                interpolator.TryRemoveInterpolation("a");
                interpolator.TryRemoveInterpolation("c");
            });

            interpolator.Update(0.5f);
            interpolator.Update(0.6f);
            interpolator.Update(0.6f);

            Assert.That(completed, Is.EqualTo("b"));
        }

        [Test]
        public void Update_WhenOnCompleteThrows_CompletesEveryInterpolationOnce() {
            var interpolator = new Framework.Interpolator();
            var first = 0;
            var last = 0;
            AddLerp(interpolator, "first", () => first++);
            AddLerp(interpolator, "failing", () => throw new InvalidOperationException());
            AddLerp(interpolator, "last", () => last++);

            Assert.Throws<InvalidOperationException>(() => interpolator.Update(1f));
            for (var i = 0; i < 3; i++)
                interpolator.Update(1f);

            Assert.That(first, Is.EqualTo(1));
            Assert.That(last, Is.EqualTo(1));
        }

        [Test]
        public void Update_WithACurveThatOvershoots_GoesPastTheTarget() {
            var curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1.5f), new Keyframe(1f, 1f));

            Assert.That(RunLerp(curve, false), Has.Some.EqualTo(15f).Within(0.001f));
            Assert.That(RunLerp(curve, true), Has.All.LessThanOrEqualTo(10f));
        }

        [Test]
        public void Update_WithACurveThatEndsAwayFromTheTarget_CompletesWhereTheCurveEnds() {
            var curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

            Assert.That(RunLerp(curve, false), Has.Some.EqualTo(10f).Within(0.001f));
            Assert.That(RunLerp(curve, false)[^1], Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void Update_WithAnAngleThatCrosses360_TakesTheShortestArc() {
            var interpolator = new Framework.Interpolator();
            var values = new List<float>();
            var configuration = new InterpolationConfiguration<float> { Key = "angle", OnInterpolation = values.Add };
            interpolator.TryAddLerpAngle(InterpolationTimeType.DeltaTime, 350f, 10f, configuration, new TimeInterpolationConfiguration { Duration = 1f });

            interpolator.Update(0.5f);
            interpolator.Update(0.5f);

            Assert.That(values[0], Is.EqualTo(360f).Within(0.001f));
            Assert.That(values[^1], Is.EqualTo(10f));
        }

        [Test]
        public void TryAddSmoothDamp_WithoutItsConfiguration_ThrowsAndAddsNothing() {
            var interpolator = new Framework.Interpolator();

            Assert.Throws<ArgumentNullException>(() => interpolator.TryAddSmoothDamp(InterpolationTimeType.DeltaTime, 0f, 1f, new InterpolationConfiguration<float> { Key = "float" }, null));
            Assert.Throws<ArgumentNullException>(() => interpolator.TryAddSmoothDamp(InterpolationTimeType.DeltaTime, 0, 1, new InterpolationConfiguration<int> { Key = "int" }, null));
            Assert.Throws<ArgumentNullException>(() => interpolator.TryAddSmoothDamp(InterpolationTimeType.DeltaTime, Vector2.zero, Vector2.one, new InterpolationConfiguration<Vector2> { Key = "vector2" }, null));
            Assert.Throws<ArgumentNullException>(() => interpolator.TryAddSmoothDamp(InterpolationTimeType.DeltaTime, Vector3.zero, Vector3.one, new InterpolationConfiguration<Vector3> { Key = "vector3" }, null));
            Assert.DoesNotThrow(() => interpolator.Update(0.1f));
        }

        [Test]
        public void TryAdd_WithoutTheSharedConfiguration_ThrowsArgumentNullException() {
            var interpolator = new Framework.Interpolator();

            Assert.Throws<ArgumentNullException>(() => interpolator.TryAddLerp(InterpolationTimeType.DeltaTime, 0f, 1f, null, new TimeInterpolationConfiguration { Duration = 1f }));
            Assert.Throws<ArgumentNullException>(() => interpolator.TryAddMoveTowards(InterpolationTimeType.DeltaTime, 0f, 1f, null, new SpeedInterpolationConfiguration { Speed = 1f }));
            Assert.Throws<ArgumentNullException>(() => interpolator.TryAddSmoothDamp(InterpolationTimeType.DeltaTime, 0f, 1f, null, new SmoothDampInterpolationConfiguration { SmoothTime = 1f }));
        }

        [Test]
        public void TryAdd_WithAnUnknownTimeType_LeavesTheKeyFree() {
            var interpolator = new Framework.Interpolator();
            var configuration = new InterpolationConfiguration<float> { Key = "key" };
            var timeConfig = new TimeInterpolationConfiguration { Duration = 1f };

            Assert.Throws<ArgumentOutOfRangeException>(() => interpolator.TryAddLerp((InterpolationTimeType)99, 0f, 1f, configuration, timeConfig));

            Assert.That(interpolator.TryAddLerp(InterpolationTimeType.DeltaTime, 0f, 1f, configuration, timeConfig), Is.True);
        }

        [Test]
        public void TryPauseResumeAndRemove_WithANullKey_ReturnFalse() {
            LogAssert.ignoreFailingMessages = true;
            var interpolator = new Framework.Interpolator();

            Assert.That(interpolator.TryPauseInterpolation(null), Is.False);
            Assert.That(interpolator.TryResumeInterpolation(null), Is.False);
            Assert.That(interpolator.TryRemoveInterpolation(null), Is.False);
        }

        #region Private methods
        private static List<float> RunLerp(AnimationCurve curve, bool clampCurveResult) {
            var interpolator = new Framework.Interpolator();
            var values = new List<float>();
            var configuration = new InterpolationConfiguration<float> { Key = "lerp", OnInterpolation = values.Add };
            interpolator.TryAddLerp(InterpolationTimeType.DeltaTime, 0f, 10f, configuration, new TimeInterpolationConfiguration { Duration = 1f, Curve = curve, ClampCurveResult = clampCurveResult });

            for (var i = 0; i < 4; i++)
                interpolator.Update(0.25f);

            return values;
        }

        private static void AddLerp(Framework.Interpolator interpolator, string key, Action onComplete, Action onInterpolation = null) {
            var configuration = new InterpolationConfiguration<float> {
                Key = key,
                OnInterpolation = _ => onInterpolation?.Invoke(),
                OnComplete = onComplete
            };
            interpolator.TryAddLerp(InterpolationTimeType.DeltaTime, 0f, 1f, configuration, new TimeInterpolationConfiguration { Duration = 1f });
        }
        #endregion
    }
}
