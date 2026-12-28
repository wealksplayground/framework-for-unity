using System;
using NUnit.Framework;
using UnityEngine.TestTools;
using Framework = WealksPlayground.Systems.Scheduler.Runtime;

namespace WealksPlayground.Systems.Scheduler.Tests {
    public class SchedulerTests {
        [Test]
        public void Update_WhenACallbackThrows_CompletesEveryTaskOnce() {
            var scheduler = new Framework.Scheduler();
            var first = 0;
            var last = 0;
            scheduler.TryAddTask("first", 1f, () => first++);
            scheduler.TryAddTask("failing", 1f, () => throw new InvalidOperationException());
            scheduler.TryAddTask("last", 1f, () => last++);

            Assert.Throws<InvalidOperationException>(() => scheduler.Update(1f));
            for (var i = 0; i < 3; i++)
                scheduler.Update(1f);

            Assert.That(first, Is.EqualTo(1));
            Assert.That(last, Is.EqualTo(1));
        }

        [Test]
        public void Update_WhenSeveralTasksComplete_InvokesTheCallbacksInRegistrationOrder() {
            var scheduler = new Framework.Scheduler();
            var completed = string.Empty;
            scheduler.TryAddTask("a", 1f, () => completed += "a");
            scheduler.TryAddTask("pending", 5f, () => completed += "pending");
            scheduler.TryAddTask("b", 0.5f, () => completed += "b");
            scheduler.TryAddTask("c", 1f, () => completed += "c");

            scheduler.Update(1f);

            Assert.That(completed, Is.EqualTo("abc"));
        }

        [Test]
        public void TryPauseResumeAndRemove_WithANullKey_ReturnFalse() {
            LogAssert.ignoreFailingMessages = true;
            var scheduler = new Framework.Scheduler();

            Assert.That(scheduler.TryPauseTask(null), Is.False);
            Assert.That(scheduler.TryResumeTask(null), Is.False);
            Assert.That(scheduler.TryRemoveTask(null), Is.False);
        }
    }
}
