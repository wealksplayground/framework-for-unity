using System;
using NUnit.Framework;
using UnityEngine.TestTools;
using WealksPlayground.Architecture.SignalHub.Runtime.Entities;
using Framework = WealksPlayground.Architecture.SignalHub.Runtime;

namespace WealksPlayground.Architecture.SignalHub.Tests {
    public class SignalHubTests {
        // Private variables
        private Signal signal;

        [SetUp]
        public void SetUp() {
            Framework.SignalHub.Clear();
            signal = new Signal(typeof(SignalHubTests), "Event", false);
            Framework.SignalHub.TryRegister(signal);
        }

        [TearDown]
        public void TearDown() => Framework.SignalHub.Clear();

        [Test]
        public void TryNotify_ReturnsTrueOnlyWhileTheSignalIsRegistered() {
            var calls = 0;
            Framework.SignalHub.TrySubscribe(signal, () => calls++);

            Assert.That(Framework.SignalHub.TryNotify(signal), Is.True);
            Framework.SignalHub.TryUnregister(signal);
            Assert.That(Framework.SignalHub.TryNotify(signal), Is.False);
            Assert.That(calls, Is.EqualTo(1));
        }

        [Test]
        public void TryNotify_WithoutSubscribers_ReturnsTrue() {
            Assert.That(Framework.SignalHub.TryNotify(signal), Is.True);
        }

        [Test]
        public void TryNotify_OfAnUnknownSignal_ReturnsFalse() {
            Assert.That(Framework.SignalHub.TryNotify(new Signal(typeof(SignalHubTests), "Unknown", false)), Is.False);
        }

        [Test]
        public void TryNotify_WhenACallbackUnsubscribesOthersAndNotifiesAgain_DoesNotThrow() {
            var hasRun = false;
            var calls = 0;
            Action first = () => calls++;
            Action second = () => calls++;
            Framework.SignalHub.TrySubscribe(signal, first);
            Framework.SignalHub.TrySubscribe(signal, second);
            Framework.SignalHub.TrySubscribe(signal, () => {
                if (!hasRun) {
                    hasRun = true;
                    Framework.SignalHub.TryUnsubscribe(signal, first);
                    Framework.SignalHub.TryUnsubscribe(signal, second);
                    Framework.SignalHub.TryNotify(signal);
                }
            });

            Assert.DoesNotThrow(() => Framework.SignalHub.TryNotify(signal));
            Assert.That(hasRun, Is.True);

            calls = 0;
            Framework.SignalHub.TryNotify(signal);
            Assert.That(calls, Is.Zero);
        }

        [Test]
        public void TryNotify_WhenACallbackClearsTheHub_DoesNotThrow() {
            LogAssert.ignoreFailingMessages = true;
            Framework.SignalHub.TrySubscribe(signal, () => { });
            Framework.SignalHub.TrySubscribe(signal, () => Framework.SignalHub.Clear());

            Assert.DoesNotThrow(() => Framework.SignalHub.TryNotify(signal));
        }
    }
}
