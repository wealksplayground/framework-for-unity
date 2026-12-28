using System;
using NUnit.Framework;
using UnityEngine;
using WealksPlayground.Systems.Pooling.Runtime;
using WealksPlayground.Systems.Pooling.Runtime.Components;
using WealksPlayground.Systems.Pooling.Runtime.Interface;
using Object = UnityEngine.Object;

namespace WealksPlayground.Systems.Pooling.Tests {
    public class PoolTests {
        [Test]
        public void TryReturn_WithAnInstanceAlreadyInThePool_ReturnsFalse() {
            var pool = new Pool();
            var item = new Item();

            Assert.That(pool.TryReturn(item), Is.True);
            Assert.That(pool.TryReturn(item), Is.False);
        }

        [Test]
        public void TryReturn_WithAnotherInstanceThatIsEqual_ReturnsTrue() {
            var pool = new Pool();

            Assert.That(pool.TryReturn(new Item()), Is.True);
            Assert.That(pool.TryReturn(new Item()), Is.True);
        }

        [Test]
        public void TryReturn_AfterTakingTheInstanceOut_ReturnsTrue() {
            var pool = new Pool();
            pool.TryReturn(new Item());

            Assert.That(pool.TryGet<Item>(out var item), Is.True);
            Assert.That(pool.TryReturn(item), Is.True);
        }

        [Test]
        public void TryGet_WithUnityObjectsDestroyedWhilePooled_ReturnsTheNextLiveOne() {
            var pool = new Pool();
            var alive = new GameObject();
            var destroyed = new GameObject();
            pool.TryReturn(alive);
            pool.TryReturn(destroyed);
            Object.DestroyImmediate(destroyed);

            Assert.That(pool.TryGet<GameObject>(out var entity), Is.True);
            Assert.That(entity, Is.SameAs(alive));
            Assert.That(pool.TryGet<GameObject>(out _), Is.False);

            Object.DestroyImmediate(alive);
        }

        [Test]
        public void Constructor_WithANegativeSize_Throws() {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Pool(-1));
        }

        [Test]
        public void TryReturn_WithAnInstanceOfAnotherType_NamesTheExpectedOne() {
            IPool pool = new TypedPool<Item>(null);

            Assert.That(() => pool.TryReturn(new object()), Throws.ArgumentException.With.Message.StartsWith("The object is not of the expected type 'Item'."));
        }

        // Every instance is equal to the others, so only the reference tells them apart.
        private class Item {
            public override bool Equals(object obj) => obj is Item;
            public override int GetHashCode() => 1;
        }
    }
}
