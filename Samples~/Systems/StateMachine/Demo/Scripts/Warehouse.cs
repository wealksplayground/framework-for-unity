using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Systems.StateMachine.Samples {
    /// <summary>Keeps the crates that wait at the entrance and the ones already stored.</summary>
    public class Warehouse : MonoBehaviour {
        // Public properties
        public bool HasCrates => waitingCrates.Count > 0;
        public Vector3 EntrancePosition => entrance.position;
        public Vector3 StoragePosition => storage.position;

        // Editor variables
        [SerializeField]
        private GameObject cratePrefab;
        [SerializeField]
        private Transform entrance;
        [SerializeField]
        private Transform storage;
        [SerializeField]
        private int maxWaitingCrates;
        [SerializeField]
        private int storageColumns;
        [SerializeField]
        private float crateSize;

        // Private variables
        private readonly List<Transform> waitingCrates = new List<Transform>();
        private int storedCrates;

        #region Unity methods
        private void Start() {
            OrderCrate();
        }
        #endregion

        #region Public methods
        public void OrderCrate() {
            if (waitingCrates.Count >= maxWaitingCrates)
                return;

            waitingCrates.Add(Instantiate(cratePrefab, transform).transform);
            ArrangeWaitingCrates();
        }

        public Transform TakeCrate() {
            var crate = waitingCrates[0];
            waitingCrates.RemoveAt(0);
            ArrangeWaitingCrates();
            return crate;
        }

        public void Store(Transform crate) {
            var row = storedCrates / storageColumns % 2;
            var level = storedCrates / (storageColumns * 2);
            crate.SetParent(transform);
            crate.SetPositionAndRotation(storage.position + crateSize * new Vector3(storedCrates % storageColumns, level, row + 1.5f), Quaternion.identity);
            storedCrates++;
        }
        #endregion

        #region Private methods
        private void ArrangeWaitingCrates() {
            for (var i = 0; i < waitingCrates.Count; i++)
                waitingCrates[i].position = entrance.position + crateSize * 1.2f * (i + 1.4f) * entrance.forward;
        }
        #endregion
    }
}
