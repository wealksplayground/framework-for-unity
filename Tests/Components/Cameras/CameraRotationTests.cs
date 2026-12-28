using System;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using WealksPlayground.Components.Cameras.Runtime;
using Object = UnityEngine.Object;

namespace WealksPlayground.Components.Cameras.Tests {
    // Unity does not call the methods of the cameras outside Play mode, so the tests call them.
    public class CameraRotationTests {
        private const float YAW = 90f;
        private const float PITCH = 30f;
        private const float TOLERANCE = 0.1f;

        // Private variables
        private GameObject target;
        private GameObject wall;
        private GameObject cameraObject;

        [SetUp]
        public void SetUp() {
            target = new GameObject();
            cameraObject = new GameObject();
            wall = null;
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(cameraObject);
            Object.DestroyImmediate(target);
            if (wall != null) Object.DestroyImmediate(wall);
        }

        [TestCase(typeof(ThirdPersonCamera), "safetyMargin", "retractionSmoothTime", "enableCollision")]
        [TestCase(typeof(ShoulderCamera), "collisionSafetyMargin", "collisionRetractionTime", "useCollision")]
        public void UpdateCamera_WithAWallThatPushesItOntoTheTarget_KeepsTheOrientation(Type type, string margin, string retractionTime, string useCollision) {
            wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = Vector3.left * 1.2f;
            wall.transform.localScale = new Vector3(1f, 10f, 10f);
            Physics.SyncTransforms();
            var camera = CreateCamera(type, serializedObject => {
                serializedObject.FindProperty(margin).floatValue = 5f;
                serializedObject.FindProperty(retractionTime).floatValue = 0f;
                serializedObject.FindProperty(useCollision).boolValue = true;
            });
            type.GetMethod("SetOrientation").Invoke(camera, new object[] { YAW, PITCH });

            Invoke(camera, "LateUpdate");

            AssertOrientation();
        }

        [TestCase(0f)]
        [TestCase(0.000001f)]
        public void UpdateCamera_WithATopDownArmWithoutLength_KeepsTheOrientation(float armLength) {
            var camera = (TopDownCamera)CreateCamera(typeof(TopDownCamera), _ => { });
            camera.SetArmLength(armLength);
            camera.SetHorizontalAngle(YAW);
            camera.SetVerticalAngle(PITCH);

            Invoke(camera, "LateUpdate");

            AssertOrientation();
        }

        #region Private methods
        private CameraComponent CreateCamera(Type type, Action<SerializedObject> configure) {
            var camera = (CameraComponent)cameraObject.AddComponent(type);
            var serializedObject = new SerializedObject(camera);
            serializedObject.FindProperty("focusOffset").vector3Value = Vector3.zero;
            configure(serializedObject);
            serializedObject.ApplyModifiedPropertiesWithoutUndo();

            Invoke(camera, "Awake");
            camera.SetTarget(target.transform);
            return camera;
        }

        private void AssertOrientation() {
            Assert.That(Quaternion.Angle(cameraObject.transform.rotation, Quaternion.Euler(PITCH, YAW, 0f)), Is.LessThan(TOLERANCE));
        }

        private static void Invoke(CameraComponent camera, string method) {
            typeof(CameraComponent).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(camera, null);
        }
        #endregion
    }
}
