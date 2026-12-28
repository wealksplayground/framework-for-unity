using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Components.Transformations.Runtime;
using WealksPlayground.Components.Transformations.Runtime.Enums;
using Object = UnityEngine.Object;

namespace WealksPlayground.Components.Transformations.Tests {
    // Unity does not call the methods of the follower outside Play mode, so the tests call them.
    public class FollowPathTests {
        // Private variables
        private GameObject gameObject;
        private Path path;

        [SetUp]
        public void SetUp() {
            gameObject = new GameObject();
            path = gameObject.AddComponent<Path>();
            var serializedObject = new SerializedObject(path);
            var points = serializedObject.FindProperty("points");
            points.arraySize = 2;
            points.GetArrayElementAtIndex(0).vector3Value = Vector3.zero;
            points.GetArrayElementAtIndex(1).vector3Value = Vector3.forward;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(gameObject);
        }

        [TestCase(typeof(FollowPathSpeed), "speed", 1f, RepeatModeType.None, false)]
        [TestCase(typeof(FollowPathSpeed), "speed", 1f, RepeatModeType.Loop, true)]
        [TestCase(typeof(FollowPathSpeed), "speed", 0f, RepeatModeType.Loop, false)]
        [TestCase(typeof(FollowPathTime), "duration", 0f, RepeatModeType.Loop, false)]
        public void TrySetTargetPath_OnAFollowerWithAnInvalidConfiguration_ReturnsFalse(Type type, string property, float value, RepeatModeType repeatMode, bool orientToPath) {
            LogAssert.ignoreFailingMessages = true;
            var follower = CreateFollower(type, property, value, repeatMode, orientToPath, path);

            Assert.That(follower.TrySetTargetPath(path), Is.False);
        }

        [Test]
        public void Update_OnAFollowerWithoutRepeatMode_NeverCompletesThePath() {
            LogAssert.ignoreFailingMessages = true;
            var follower = CreateFollower(typeof(FollowPathTime), "duration", float.Epsilon, RepeatModeType.None, false, path);
            var completed = 0;
            follower.PathCompleted += () => completed++;

            follower.TrySetTargetPath(path);
            for (var i = 0; i < 3; i++)
                Invoke(follower, "Update");

            Assert.That(completed, Is.Zero);
        }

        [TestCase(typeof(FollowPathSpeed), "speed")]
        [TestCase(typeof(FollowPathTime), "duration")]
        public void TrySetTargetPath_OnAFollowerWithoutAnInspectorPath_ReturnsTrue(Type type, string property) {
            LogAssert.ignoreFailingMessages = true;
            var follower = CreateFollower(type, property, 1f, RepeatModeType.Single, false, null);

            Assert.That(follower.TrySetTargetPath(path), Is.True);
        }

        #region Private methods
        private FollowPathBase CreateFollower(Type type, string property, float value, RepeatModeType repeatMode, bool orientToPath, Path inspectorPath) {
            var follower = (FollowPathBase)gameObject.AddComponent(type);
            var serializedObject = new SerializedObject(follower);
            serializedObject.FindProperty(property).floatValue = value;
            serializedObject.FindProperty("repeatMode").intValue = (int)repeatMode;
            serializedObject.FindProperty("orientToPath").boolValue = orientToPath;
            serializedObject.FindProperty("path").objectReferenceValue = inspectorPath;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            Invoke(follower, "Awake");
            return follower;
        }

        private static void Invoke(FollowPathBase follower, string method) {
            typeof(FollowPathBase).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(follower, null);
        }
        #endregion
    }
}
