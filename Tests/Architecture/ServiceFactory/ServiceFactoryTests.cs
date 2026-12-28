using NUnit.Framework;
using UnityEngine.TestTools;
using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;
using Framework = WealksPlayground.Architecture.ServiceFactory.Runtime;

namespace WealksPlayground.Architecture.ServiceFactory.Tests {
    public class ServiceFactoryTests {
        [SetUp]
        public void SetUp() => Framework.ServiceFactory.Clear();

        [TearDown]
        public void TearDown() => Framework.ServiceFactory.Clear();

        [Test]
        public void TryUnregister_WithARejectedDuplicate_KeepsTheRegisteredService() {
            LogAssert.ignoreFailingMessages = true;
            ITestService original = new TestService();
            ITestService duplicate = new TestService();
            Framework.ServiceFactory.TryRegister(original);

            Assert.That(Framework.ServiceFactory.TryRegister(duplicate), Is.False);
            Assert.That(Framework.ServiceFactory.TryUnregister(duplicate), Is.False);

            Assert.That(Framework.ServiceFactory.TryGet<ITestService>(out var service), Is.True);
            Assert.That(service, Is.SameAs(original));
        }

        [Test]
        public void TryUnregister_WithTheRegisteredService_RemovesIt() {
            LogAssert.ignoreFailingMessages = true;
            ITestService original = new TestService();
            Framework.ServiceFactory.TryRegister(original);

            Assert.That(Framework.ServiceFactory.TryUnregister(original), Is.True);
            Assert.That(Framework.ServiceFactory.TryGet<ITestService>(out _), Is.False);
        }

        private interface ITestService : IService { }

        private class TestService : ITestService { }
    }
}
