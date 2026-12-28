using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WealksPlayground.Systems.StateMachine.Runtime.States;
using Framework = WealksPlayground.Systems.StateMachine.Runtime;

namespace WealksPlayground.Systems.StateMachine.Samples {
    /// <summary>Drone with a machine for its power and another one, nested in it, for its flight.</summary>
    public class StateMachineOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 16;
        private const int BREAK_PRIORITY = 10;

        // Editor variables
        [SerializeField]
        private Transform drone;
        [SerializeField]
        private Transform[] rotors;
        [SerializeField]
        private float flightHeight;
        [SerializeField]
        private float cruiseRadius;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private Framework.StateMachineRunner runner;
        private Vector3 initialPosition;
        private float cruiseAngle;
        private int physicsSteps;
        private bool isFlightRequested;
        private bool isCruiseRequested;
        private bool isBroken;

        #region Unity methods
        private void Awake() {
            initialPosition = drone.position;
            runner = new Framework.StateMachineRunner();
            runner.OnStateChanged += (previous, current) => Log($"{previous?.Name ?? "none"}  →  {current.Name}");
            runner.OnStateMachineChanged += (previous, current) => Log($"Machine: {current?.Name}");
            runner.Start(CreatePowerMachine());
        }

        private void Update() {
            runner.Update(Time.deltaTime);
            stateText.text = $"Machine: {runner.CurrentStateMachine?.Name}\nState: {runner.CurrentState?.Name}\n" +
                $"Fixed updates in Cruise: {physicsSteps}";
        }

        private void FixedUpdate() {
            runner.FixedUpdate(Time.fixedDeltaTime);
        }
        #endregion

        #region Public methods
        public void TakeOff() {
            isFlightRequested = true;
        }

        public void Land() {
            isFlightRequested = false;
        }

        public void Cruise() {
            isCruiseRequested = true;
        }

        public void Hover() {
            isCruiseRequested = false;
        }

        public void Break() {
            isBroken = true;
        }

        public void Repair() {
            isBroken = false;
        }

        public void ResetMachine() {
            isFlightRequested = false;
            isCruiseRequested = false;
            isBroken = false;
            runner.ResetStateMachine();
            Log("ResetStateMachine()");
        }
        #endregion

        #region Private methods
        private Framework.StateMachine CreatePowerMachine() {
            var landed = new State("Landed", update: deltaTime => MoveTo(initialPosition, deltaTime));
            var flying = new SubStateMachineState(CreateFlightMachine());
            var broken = new State("Broken", onEnter: () => drone.rotation = Quaternion.Euler(0f, 0f, 25f), update: deltaTime => MoveTo(initialPosition, deltaTime * 2f), onExit: () => drone.rotation = Quaternion.identity);

            var machine = new Framework.StateMachine("Power");
            machine.TryAddState(landed);
            machine.TryAddState(flying);
            machine.TryAddState(broken);
            machine.TryAddTransition(State.Entry, landed, () => true);
            machine.TryAddTransition(landed, flying, () => isFlightRequested);
            machine.TryAddTransition(flying, landed, () => !isFlightRequested);
            machine.TryAddTransition(broken, landed, () => !isBroken);
            // It applies from every state, and its priority makes it win when several transitions are possible.
            machine.TryAddTransition(State.Any, broken, () => isBroken, BREAK_PRIORITY);
            return machine;
        }

        private Framework.StateMachine CreateFlightMachine() {
            var hover = new State("Hover", update: deltaTime => {
                MoveTo(initialPosition + flightHeight * Vector3.up, deltaTime);
                SpinRotors(deltaTime);
            });
            var cruise = new State("Cruise", update: deltaTime => {
                cruiseAngle += 60f * deltaTime;
                MoveTo(initialPosition + flightHeight * Vector3.up + Quaternion.Euler(0f, cruiseAngle, 0f) * Vector3.forward * cruiseRadius, deltaTime);
                SpinRotors(deltaTime);
            }, fixedUpdate: _ => physicsSteps++);

            var machine = new Framework.StateMachine("Flight");
            machine.TryAddState(hover);
            machine.TryAddState(cruise);
            machine.TryAddTransition(State.Entry, hover, () => true);
            machine.TryAddTransition(hover, cruise, () => isCruiseRequested);
            machine.TryAddTransition(cruise, hover, () => !isCruiseRequested);
            // Reaching Exit goes back to the parent machine.
            machine.TryAddTransition(State.Any, State.Exit, () => !isFlightRequested || isBroken, BREAK_PRIORITY);
            return machine;
        }

        private void MoveTo(Vector3 position, float deltaTime) {
            drone.position = Vector3.MoveTowards(drone.position, position, 2.5f * deltaTime);
        }

        private void SpinRotors(float deltaTime) {
            foreach (var rotor in rotors)
                rotor.Rotate(0f, 1200f * deltaTime, 0f);
        }

        private void Log(string message) {
            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
