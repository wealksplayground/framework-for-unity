using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WealksPlayground.Systems.StateMachine.Runtime.States;
using Framework = WealksPlayground.Systems.StateMachine.Runtime;

namespace WealksPlayground.Systems.StateMachine.Tests {
    public class StateMachineRunnerTests {
        private const float DELTA_TIME = 0.1f;

        // Private variables
        private List<string> log;
        private bool isDead;
        private bool isQuitting;

        [SetUp]
        public void SetUp() {
            log = new List<string>();
            isDead = false;
            isQuitting = false;
        }

        [Test]
        public void Update_WhenAnyConditionStaysTrue_EntersTheTargetOnce() {
            var runner = StartFlatMachine(out _);

            isDead = true;
            Update(runner, 5);

            Assert.That(log, Is.EqualTo(new[] { "+idle", "-idle", "+dead" }));
        }

        [Test]
        public void Update_WhenAnyConditionStops_LeavesTheTarget() {
            var runner = StartFlatMachine(out var idle);
            isDead = true;
            Update(runner, 2);

            isDead = false;
            Update(runner, 1);

            Assert.That(runner.CurrentState, Is.SameAs(idle));
        }

        [Test]
        public void Update_WhenNothingChanges_StaysInTheNestedState() {
            var runner = StartNestedMachine(out _, out var nested, out _);

            Update(runner, 3);

            Assert.That(runner.CurrentState, Is.SameAs(nested));
            Assert.That(log, Is.EqualTo(new[] { "+nested" }));
        }

        [Test]
        public void Update_WhenAParentAnyMatches_InterruptsTheNestedMachines() {
            var runner = StartNestedMachine(out var root, out _, out var dead);

            isDead = true;
            Update(runner, 2);

            Assert.That(runner.CurrentState, Is.SameAs(dead));
            Assert.That(runner.CurrentStateMachine, Is.SameAs(root));
            Assert.That(log, Is.EqualTo(new[] { "+nested", "-nested", "+dead" }));
        }

        [Test]
        public void Update_AfterAParentInterruption_CanEnterTheNestedMachinesAgain() {
            var runner = StartNestedMachine(out _, out var nested, out _);
            isDead = true;
            Update(runner, 1);

            isDead = false;
            Update(runner, 1);

            Assert.That(runner.CurrentState, Is.SameAs(nested));
        }

        [Test]
        public void Update_WhenAParentAnyLeadsToExit_EndsTheRunner() {
            var runner = StartNestedMachine(out _, out _, out _);

            isQuitting = true;
            Update(runner, 1);

            Assert.That(runner.IsInitialized, Is.False);
        }

        [Test]
        public void ResetStateMachine_FromANestedState_StartsAgain() {
            var runner = StartNestedMachine(out _, out var nested, out _);

            runner.ResetStateMachine();

            Assert.That(runner.IsInitialized, Is.True);
            Assert.That(runner.CurrentState, Is.SameAs(nested));
        }

        [Test]
        public void Update_WhenAnyLeadsToTheActiveSubStateMachine_RestartsItOnlyAfterItFinishes() {
            var isFinished = false;
            var child = new Framework.StateMachine("child");
            var state = CreateState("state");
            child.TryAddState(state);
            child.TryAddTransition(State.Entry, state, () => true);
            child.TryAddTransition(state, State.Exit, () => isFinished);

            var root = new Framework.StateMachine("root");
            var subState = new SubStateMachineState(child);
            root.TryAddState(subState);
            root.TryAddTransition(State.Entry, subState, () => true);
            root.TryAddTransition(State.Any, subState, () => true);

            var runner = new Framework.StateMachineRunner();
            runner.Start(root);
            Update(runner, 3);
            Assert.That(log, Is.EqualTo(new[] { "+state" }));

            isFinished = true;
            Update(runner, 1);
            Assert.That(log, Is.EqualTo(new[] { "+state", "-state", "+state" }));
            Assert.That(runner.IsInitialized, Is.True);
        }

        [Test]
        public void TryAddState_WithANullState_ReturnsFalse() {
            LogAssert.Expect(LogType.Error, "State cannot be null.");

            Assert.That(new Framework.StateMachine("machine").TryAddState(null), Is.False);
        }

        [Test]
        public void Start_WhileRunning_KeepsTheCurrentMachine() {
            var runner = StartFlatMachine(out var idle);
            LogAssert.Expect(LogType.Error, "State machine 'machine' is already running. It must exit before starting another one; to restart it, call ResetStateMachine.");

            runner.Start(new Framework.StateMachine("other"));

            Assert.That(runner.CurrentStateMachine.Name, Is.EqualTo("machine"));
            Assert.That(runner.CurrentState, Is.SameAs(idle));
        }

        #region Private methods
        private Framework.StateMachineRunner StartFlatMachine(out State idle) {
            idle = CreateState("idle");
            var dead = CreateState("dead");
            var machine = new Framework.StateMachine("machine");
            machine.TryAddState(idle);
            machine.TryAddState(dead);
            machine.TryAddTransition(State.Entry, idle, () => true);
            machine.TryAddTransition(State.Any, dead, () => isDead);
            machine.TryAddTransition(dead, idle, () => !isDead);

            var runner = new Framework.StateMachineRunner();
            runner.Start(machine);
            return runner;
        }

        // root (dead) > middle > inner (nested)
        private Framework.StateMachineRunner StartNestedMachine(out Framework.StateMachine root, out State nested, out State dead) {
            nested = CreateState("nested");
            dead = CreateState("dead");

            var inner = new Framework.StateMachine("inner");
            inner.TryAddState(nested);
            inner.TryAddTransition(State.Entry, nested, () => true);

            var middle = new Framework.StateMachine("middle");
            var innerState = new SubStateMachineState(inner);
            middle.TryAddState(innerState);
            middle.TryAddTransition(State.Entry, innerState, () => true);

            root = new Framework.StateMachine("root");
            var middleState = new SubStateMachineState(middle);
            root.TryAddState(middleState);
            root.TryAddState(dead);
            root.TryAddTransition(State.Entry, middleState, () => true);
            root.TryAddTransition(State.Any, dead, () => isDead, 100);
            root.TryAddTransition(State.Any, State.Exit, () => isQuitting);
            root.TryAddTransition(dead, middleState, () => !isDead);

            var runner = new Framework.StateMachineRunner();
            runner.Start(root);
            return runner;
        }

        private State CreateState(string name) {
            return new State(name, () => log.Add($"+{name}"), null, null, () => log.Add($"-{name}"));
        }

        private static void Update(Framework.StateMachineRunner runner, int steps) {
            for (var i = 0; i < steps; i++)
                runner.Update(DELTA_TIME);
        }
        #endregion
    }
}
