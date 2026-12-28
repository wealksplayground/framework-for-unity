using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Scripting;
using WealksPlayground.Components.Dialogue.Runtime.Import;
using WealksPlayground.Components.Logger.Runtime.POCOs;
using WealksPlayground.Components.Project.Runtime.POCOs;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

namespace WealksPlayground.Systems.SerializeHandling.Tests {
    public class JsonSerializeHandlerTests {
        // Code stripping removes from IL2CPP builds the members that are only reached through JSON.
        [TestCase(typeof(DialogueDocument))]
        [TestCase(typeof(LogMessage))]
        [TestCase(typeof(ProjectData))]
        [TestCase(typeof(UserData))]
        public void JsonModels_AreMarkedAsPreserved(Type type) {
            AssertPreserved(type, new HashSet<Type>());
        }

        [Test]
        public void TrySerialize_WithAVector3_WritesOnlyItsFields() {
            var handler = new JsonSerializeHandler();

            Assert.That(handler.TrySerialize(new Vector3(1f, 2f, 3f), out var content), Is.True);
            Assert.That(content, Is.EqualTo("{\"x\":1.0,\"y\":2.0,\"z\":3.0}"));
        }

        [Test]
        public void TryDeserialize_RestoresUnityValueTypes() {
            AssertRoundTrip(new Vector2(1f, 2f));
            AssertRoundTrip(new Vector3(1f, 2f, 3f));
            AssertRoundTrip(new Vector4(1f, 2f, 3f, 4f));
            AssertRoundTrip(new Vector2Int(1, 2));
            AssertRoundTrip(new Vector3Int(1, 2, 3));
            AssertRoundTrip(new Quaternion(0f, 0.6f, 0f, 0.8f));
            AssertRoundTrip(new Color(0.1f, 0.2f, 0.3f, 0.4f));
            AssertRoundTrip(new Color32(1, 2, 3, 4));
            AssertRoundTrip(new Rect(1f, 2f, 3f, 4f));
            AssertRoundTrip(new Bounds(Vector3.one, Vector3.one * 2f));
            AssertRoundTrip(Matrix4x4.identity);
        }

        [Test]
        public void TryDeserialize_RestoresAKeyValuePair() {
            AssertRoundTrip(new KeyValuePair<string, int>("key", 1));
        }

        #region Private methods
        private static void AssertRoundTrip<T>(T value) {
            var handler = new JsonSerializeHandler();

            Assert.That(handler.TrySerialize(value, out var content), Is.True, typeof(T).Name);
            Assert.That(handler.TryDeserialize<T>(content, out var result), Is.True, content);
            Assert.That(result.Equals(value), Is.True, $"{typeof(T).Name}: {content}");
        }

        // Follows the property types, so a model nested in another one is checked too.
        private static void AssertPreserved(Type type, HashSet<Type> visited) {
            if (type.IsArray) type = type.GetElementType();
            else if (type.IsGenericType) type = type.GetGenericArguments()[0];
            if (type.IsEnum || type.Assembly != typeof(DialogueDocument).Assembly || !visited.Add(type)) return;

            if (type.IsClass) Assert.That(type.IsDefined(typeof(PreserveAttribute), false), Is.True, type.Name);
            foreach (var property in type.GetProperties()) {
                Assert.That(property.IsDefined(typeof(PreserveAttribute), false), Is.True, $"{type.Name}.{property.Name}");
                AssertPreserved(property.PropertyType, visited);
            }
        }
        #endregion
    }
}
