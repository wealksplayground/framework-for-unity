using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Systems.Pooling.Runtime;

namespace WealksPlayground.Systems.Pooling.Samples {
    /// <summary>Takes and returns objects of two types. The floor shows which ones are in use and which ones wait in the pool.</summary>
    public class PoolingOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 16;
        private const int OBJECTS_PER_ROW = 4;

        // Editor variables
        [SerializeField]
        private int maxSizePerType;
        [SerializeField]
        private PooledBall ballPrefab;
        [SerializeField]
        private PooledCrate cratePrefab;
        [SerializeField]
        private Transform usedArea;
        [SerializeField]
        private Transform pooledArea;
        [SerializeField]
        private float spacing;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private readonly List<Component> usedObjects = new List<Component>();
        private readonly List<Component> pooledObjects = new List<Component>();
        private Framework.Pool pool;
        private int createdObjects;
        private int reusedObjects;

        #region Unity methods
        private void Awake() {
            pool = new Framework.Pool(maxSizePerType);
            Refresh();
        }
        #endregion

        #region Public methods
        public void GetBall() {
            Get(ballPrefab);
        }

        public void ReturnBall() {
            Return<PooledBall>();
        }

        public void GetCrate() {
            Get(cratePrefab);
        }

        public void ReturnCrate() {
            Return<PooledCrate>();
        }

        // The collection must be of the type that will be requested later.
        public void ReturnAllBalls() {
            var balls = FindUsed<PooledBall>();
            var areAllReturned = pool.TryReturn(balls, out var added);
            for (var i = 0; i < added; i++)
                MoveToPool(balls[i]);
            Log($"TryReturn(balls, out {added})  →  {areAllReturned}");
        }

        // The pool discards the destroyed objects and looks for the next valid one.
        public void DestroyPooledObject() {
            if (pooledObjects.Count == 0)
                return;

            var pooledObject = pooledObjects[pooledObjects.Count - 1];
            pooledObjects.Remove(pooledObject);
            Log($"Destroy a pooled {pooledObject.GetType().Name}");
            Destroy(pooledObject.gameObject);
        }
        #endregion

        #region Private methods
        private void Get<T>(T prefab) where T : Component {
            var isFound = pool.TryGet<T>(out var pooledObject);
            if (isFound) {
                reusedObjects++;
                pooledObjects.Remove(pooledObject);
            } else {
                createdObjects++;
                pooledObject = Instantiate(prefab, transform);
            }

            usedObjects.Add(pooledObject);
            Log($"TryGet<{typeof(T).Name}>()  →  {isFound}");
        }

        private void Return<T>() where T : Component {
            var objects = FindUsed<T>();
            if (objects.Count == 0)
                return;

            var isReturned = pool.TryReturn(objects[0]);
            if (isReturned)
                MoveToPool(objects[0]);
            Log($"TryReturn({typeof(T).Name})  →  {isReturned}");
        }

        private void MoveToPool(Component pooledObject) {
            usedObjects.Remove(pooledObject);
            pooledObjects.Add(pooledObject);
        }

        private List<T> FindUsed<T>() where T : Component {
            var objects = new List<T>();
            foreach (var usedObject in usedObjects)
                if (usedObject is T typedObject)
                    objects.Add(typedObject);
            return objects;
        }

        private void Log(string message) {
            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
            Refresh();
        }

        private void Refresh() {
            Arrange(usedObjects, usedArea);
            Arrange(pooledObjects, pooledArea);
            stateText.text = $"In use: {usedObjects.Count}\nIn the pool: {pooledObjects.Count}\n" +
                $"Created: {createdObjects}\nReused: {reusedObjects}\nMaximum per type: {maxSizePerType}";
        }

        private void Arrange(List<Component> objects, Transform area) {
            for (var i = 0; i < objects.Count; i++)
                objects[i].transform.position = area.position + spacing * new Vector3(i % OBJECTS_PER_ROW, 0f, -(i / OBJECTS_PER_ROW));
        }
        #endregion
    }
}
