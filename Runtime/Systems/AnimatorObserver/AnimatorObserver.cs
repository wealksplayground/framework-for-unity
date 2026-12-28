using System;
using UnityEngine;

namespace WealksPlayground.Systems.AnimatorObserver.Runtime {
    /// <summary>
    /// Observation layer that wraps a Unity <see cref="UnityEngine.Animator"/> and raises events
    /// when an animation state changes or a looping state completes a new iteration.
    /// Does not replace or control the Animator Controller.
    /// </summary>
    public class AnimatorObserver {
        // Public events
        /// <summary>
        /// Raised when the active animation state on a layer changes, which happens at the end of the transition.
        /// Parameters: layer index, previous state, current state.
        /// </summary>
        public event Action<int, AnimatorStateInfo, AnimatorStateInfo> OnAnimationStateChanged;
        /// <summary>
        /// Raised when a looping animation state completes one or more iterations in a single frame.
        /// Parameters: layer index, current state, loop count (typically 1).
        /// </summary>
        public event Action<int, AnimatorStateInfo, int> OnAnimationLoopStarted;

        // Public properties
        /// <summary>Whether the observer has been initialized via <see cref="Start"/>.</summary>
        public bool IsInitialized => isInitialized;

        // Private variables
        private readonly Animator animator;
        private AnimatorStateInfo[] states;
        private int layerCount;
        private bool isInitialized;

        /// <summary>Binds the observer to the given Animator.</summary>
        /// <param name="animator">The Unity Animator to observe. Must not be null when Start is called.</param>
        public AnimatorObserver(Animator animator) {
            this.animator = animator;
            states = Array.Empty<AnimatorStateInfo>();
        }

        #region Public calls
        /// <summary>Captures the initial AnimatorStateInfo for each layer. Must be called before Update.</summary>
        public void Start() {
            if (animator == null) {
                Debug.LogError("Animator is not assigned.");
                return;
            }

            layerCount = animator.layerCount;
            states = new AnimatorStateInfo[layerCount];
            InitializeStates();
            isInitialized = true;
        }

        /// <summary>Samples each Animator layer and raises state-change or loop events. Must be called every frame.</summary>
        public void Update() {
            if (IsInitialized) {
                for (var layerIndex = 0; layerIndex < layerCount; layerIndex++) {
                    var currentState = animator.GetCurrentAnimatorStateInfo(layerIndex);
                    CheckState(layerIndex, states[layerIndex], currentState);
                    states[layerIndex] = currentState;
                }
            }
        }
        #endregion

        #region Private methods
        /// <summary>Captures the initial AnimatorStateInfo baseline for all layers.</summary>
        private void InitializeStates() {
            for (var layerIndex = 0; layerIndex < layerCount; layerIndex++)
                states[layerIndex] = animator.GetCurrentAnimatorStateInfo(layerIndex);
        }

        /// <summary>Compares previous and current state for a layer; raises OnAnimationStateChanged or OnAnimationLoopStarted.</summary>
        /// <param name="layerIndex">Animator layer index.</param>
        /// <param name="previousState">State from the previous frame.</param>
        /// <param name="currentState">State from the current frame.</param>
        private void CheckState(int layerIndex, AnimatorStateInfo previousState, AnimatorStateInfo currentState) {
            if (currentState.fullPathHash != previousState.fullPathHash) {
                OnAnimationStateChanged?.Invoke(layerIndex, previousState, currentState);
            } else if (currentState.loop) {
                var previousLoop = Mathf.FloorToInt(previousState.normalizedTime);
                var currentLoop = Mathf.FloorToInt(currentState.normalizedTime);
                if (currentLoop > previousLoop)
                    OnAnimationLoopStarted?.Invoke(layerIndex, currentState, currentLoop - previousLoop);
            }
        }
        #endregion
    }
}