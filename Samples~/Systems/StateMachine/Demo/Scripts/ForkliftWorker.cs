using TMPro;
using UnityEngine;
using WealksPlayground.Systems.StateMachine.Runtime.States;
using Framework = WealksPlayground.Systems.StateMachine.Runtime;

namespace WealksPlayground.Systems.StateMachine.Samples {
    /// <summary>Forklift that stores the crates on its own. Each step of its work is a state.</summary>
    public class ForkliftWorker : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Warehouse warehouse;
        [SerializeField]
        private Transform forks;
        [SerializeField]
        private Transform crateSocket;
        [SerializeField]
        private float speed;
        [SerializeField]
        private float turnSpeed;
        [SerializeField]
        private float raisedForksHeight;
        [SerializeField]
        private float forksSpeed;
        [SerializeField]
        private TMP_Text stateText;

        // Private variables
        private Framework.StateMachineRunner runner;
        private Transform crate;
        private Vector3 parkingPosition;
        private float loweredForksHeight;

        #region Unity methods
        private void Start() {
            parkingPosition = transform.position;
            loweredForksHeight = forks.localPosition.y;
            runner = new Framework.StateMachineRunner();
            runner.OnStateChanged += (_, state) => stateText.text = state.Name.ToUpperInvariant();
            runner.Start(CreateStateMachine());
        }

        private void Update() {
            runner.Update(Time.deltaTime);
        }
        #endregion

        #region Private methods
        private Framework.StateMachine CreateStateMachine() {
            var waiting = new State("Waiting", update: deltaTime => DriveTo(parkingPosition, deltaTime));
            var fetching = new State("Fetching", update: deltaTime => DriveTo(warehouse.EntrancePosition, deltaTime));
            var loading = new State("Loading", onEnter: TakeCrate, update: deltaTime => MoveForks(raisedForksHeight, deltaTime));
            var delivering = new State("Delivering", update: deltaTime => DriveTo(warehouse.StoragePosition, deltaTime));
            var unloading = new State("Unloading", update: deltaTime => MoveForks(loweredForksHeight, deltaTime), onExit: StoreCrate);

            var machine = new Framework.StateMachine("Forklift");
            machine.TryAddState(waiting);
            machine.TryAddState(fetching);
            machine.TryAddState(loading);
            machine.TryAddState(delivering);
            machine.TryAddState(unloading);
            machine.TryAddTransition(State.Entry, waiting, () => true);
            machine.TryAddTransition(waiting, fetching, () => warehouse.HasCrates);
            machine.TryAddTransition(fetching, loading, () => HasArrived(warehouse.EntrancePosition));
            machine.TryAddTransition(loading, delivering, () => AreForksAt(raisedForksHeight));
            machine.TryAddTransition(delivering, unloading, () => HasArrived(warehouse.StoragePosition));
            machine.TryAddTransition(unloading, waiting, () => AreForksAt(loweredForksHeight));
            return machine;
        }

        private void TakeCrate() {
            crate = warehouse.TakeCrate();
            crate.SetParent(crateSocket);
            crate.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        private void StoreCrate() {
            warehouse.Store(crate);
            crate = null;
        }

        private void DriveTo(Vector3 destination, float deltaTime) {
            var direction = destination - transform.position;
            if (direction.sqrMagnitude < 0.0001f)
                return;

            var rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, turnSpeed * deltaTime);
            // It turns on the spot before driving, so it always arrives in a straight line.
            if (Quaternion.Angle(transform.rotation, rotation) < 5f)
                transform.position = Vector3.MoveTowards(transform.position, destination, speed * deltaTime);
        }

        private void MoveForks(float height, float deltaTime) {
            var position = forks.localPosition;
            position.y = Mathf.MoveTowards(position.y, height, forksSpeed * deltaTime);
            forks.localPosition = position;
        }

        private bool AreForksAt(float height) {
            return Mathf.Approximately(forks.localPosition.y, height);
        }

        private bool HasArrived(Vector3 destination) {
            return Vector3.Distance(transform.position, destination) < 0.05f;
        }
        #endregion
    }
}
