using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Components.Flocking.Runtime;
using WealksPlayground.Components.Flocking.Runtime.Agents;

namespace WealksPlayground.Components.Flocking.Tests {
    // Unity does not call the methods of the hive outside Play mode, so the tests call them.
    public class FlockingHiveTests {
        private const int AGENT_COUNT = 3;
        private const float NEIGHBOR_RADIUS = 1f;

        // Private variables
        private GameObject prefab;
        private FlockingHive hive;

        [SetUp]
        public void SetUp() {
            prefab = new GameObject();
            prefab.AddComponent<BoidAgent>();
            hive = new GameObject().AddComponent<FlockingHive>();

            var serializedObject = new SerializedObject(hive);
            var hiveAgents = serializedObject.FindProperty("hiveAgents");
            hiveAgents.arraySize = 1;
            var hiveAgent = hiveAgents.GetArrayElementAtIndex(0);
            hiveAgent.FindPropertyRelative("Count").intValue = AGENT_COUNT;
            var agents = hiveAgent.FindPropertyRelative("Agents");
            agents.arraySize = 1;
            agents.GetArrayElementAtIndex(0).objectReferenceValue = prefab.GetComponent<BoidAgent>();
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(hive.gameObject);
            Object.DestroyImmediate(prefab);
        }

        [Test]
        public void QueryNeighbors_WithTheDefaultCellSize_FindsTheNeighbors() {
            var agents = SpawnAgents();

            CreateBehavior().MoveNext();

            Assert.That(QueryNeighbors(agents[0]), Has.Count.EqualTo(AGENT_COUNT - 1));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void Awake_WithoutAPositiveCellSize_LogsAnErrorAndSpawnsNoAgents(float cellSize) {
            SetCellSize(cellSize);
            LogAssert.Expect(LogType.Error, new Regex("Cell Size"));

            Assert.That(SpawnAgents(), Is.Empty);
        }

        [Test]
        public void Update_AfterDestroyingAnAgent_KeepsTheRestMoving() {
            SetCellSize(NEIGHBOR_RADIUS);
            var agents = SpawnAgents();
            var behavior = CreateBehavior();
            behavior.MoveNext();

            Object.DestroyImmediate(agents[0].gameObject);

            Assert.DoesNotThrow(() => Invoke("Update"));
            Assert.That(QueryNeighbors(agents[1]), Is.EqualTo(new[] { agents[2] }));
            Assert.DoesNotThrow(() => behavior.MoveNext());
        }

        // The coroutine starts again before the next update when the hive is enabled.
        [Test]
        public void CalculateFlockBehavior_AfterDestroyingAnAgentWhileDisabled_IgnoresIt() {
            SetCellSize(NEIGHBOR_RADIUS);
            var agents = SpawnAgents();
            CreateBehavior().MoveNext();

            Object.DestroyImmediate(agents[0].gameObject);

            Assert.DoesNotThrow(() => CreateBehavior().MoveNext());
            Assert.That(QueryNeighbors(agents[1]), Is.EqualTo(new[] { agents[2] }));
        }

        [Test]
        public void CalculateFlockBehavior_AfterDestroyingEveryAgent_WaitsForTheNextFrame() {
            SetCellSize(NEIGHBOR_RADIUS);
            var agents = SpawnAgents();
            var behavior = CreateBehavior();
            behavior.MoveNext();

            foreach (var agent in agents)
                Object.DestroyImmediate(agent.gameObject);

            Assert.That(behavior.MoveNext(), Is.True);
            Assert.DoesNotThrow(() => Invoke("Update"));
        }

        #region Private methods
        private void SetCellSize(float cellSize) {
            var serializedObject = new SerializedObject(hive);
            serializedObject.FindProperty("cellSize").floatValue = cellSize;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private FlockingAgent[] SpawnAgents() {
            Invoke("Awake");
            return hive.GetComponentsInChildren<FlockingAgent>();
        }

        private List<FlockingAgent> QueryNeighbors(FlockingAgent agent) {
            var neighbors = new List<FlockingAgent>();
            hive.QueryNeighbors(agent, NEIGHBOR_RADIUS, neighbors);
            return neighbors;
        }

        private IEnumerator CreateBehavior() => (IEnumerator)Invoke("CalculateFlockBehaviorCoroutine");

        private object Invoke(string method) {
            return typeof(FlockingHive).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(hive, null);
        }
        #endregion
    }
}
