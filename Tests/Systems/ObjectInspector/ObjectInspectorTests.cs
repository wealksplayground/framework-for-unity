using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using WealksPlayground.Systems.ObjectInspector.Runtime.Enums;
using WealksPlayground.Systems.ObjectInspector.Runtime.POCOs;
using WealksPlayground.Systems.ObjectInspector.Runtime.Structs;
using Framework = WealksPlayground.Systems.ObjectInspector.Runtime;

namespace WealksPlayground.Systems.ObjectInspector.Tests {
    public class ObjectInspectorTests {
        // Private variables
        private GameObject inspectObject;
        private ConfigurationHolder holder;

        [SetUp]
        public void SetUp() {
            inspectObject = new GameObject();
            holder = ScriptableObject.CreateInstance<ConfigurationHolder>();
            holder.Configuration = new InspectorConfiguration { Navigation = InspectNavigation.Rotate, RotationSmooth = 1000f };
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(inspectObject);
            Object.DestroyImmediate(holder);
        }

        [Test]
        public void SetRotationOffset_WithARangeSetInTheInspector_ClampsTheRotation() {
            var serializedObject = new SerializedObject(holder);
            serializedObject.FindProperty("Configuration.limitRotationX").boolValue = true;
            serializedObject.FindProperty("Configuration.rotationXRange.min").floatValue = -10f;
            serializedObject.FindProperty("Configuration.rotationXRange.max").floatValue = 10f;
            serializedObject.ApplyModifiedProperties();

            Assert.That(Rotate(new Vector2(0f, 90f)), Is.EqualTo(10f).Within(0.1f));
        }

        [Test]
        public void SetRotationOffset_WithARangeSetInCode_ClampsTheRotation() {
            holder.Configuration.RotationYRange = new InspectorRange(-20f, 20f);

            Assert.That(Rotate(new Vector2(90f, 0f)), Is.EqualTo(20f).Within(0.1f));
        }

        [Test]
        public void SetRotationOffset_WithoutARange_LeavesTheRotationUnbounded() {
            Assert.That(holder.Configuration.RotationXRange, Is.Null);
            Assert.That(Rotate(new Vector2(0f, 90f)), Is.EqualTo(90f).Within(0.1f));
        }

        [Test]
        public void EndInspection_AfterDestroyingTheObject_FinishesTheInspection() {
            var inspector = new Framework.ObjectInspector(holder.Configuration);
            var finished = 0;
            inspector.OnInspectionFinished += () => finished++;
            inspector.StartInspection(inspectObject.transform, Vector3.zero, Quaternion.identity, Vector3.one);
            inspector.Update(1f);
            Object.DestroyImmediate(inspectObject);

            Assert.DoesNotThrow(() => inspector.EndInspection());
            inspector.Update(1f);

            Assert.That(inspector.State, Is.EqualTo(InspectorState.None));
            Assert.That(finished, Is.EqualTo(1));
        }

        #region Private methods
        private float Rotate(Vector2 offset) {
            var inspector = new Framework.ObjectInspector(holder.Configuration);
            inspector.StartInspection(inspectObject.transform, Vector3.zero, Quaternion.identity, Vector3.one);
            inspector.Update(1f);
            inspector.SetRotationOffset(offset);
            inspector.Update(1f);

            return Quaternion.Angle(Quaternion.identity, inspectObject.transform.rotation);
        }
        #endregion

        private class ConfigurationHolder : ScriptableObject {
            public InspectorConfiguration Configuration;
        }
    }
}
