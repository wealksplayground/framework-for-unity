using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Systems.AnimatorObserver.Runtime;

namespace WealksPlayground.Systems.AnimatorObserver.Samples {
    /// <summary>Observes the two layers of an Animator and shows each state change and each loop.</summary>
    public class AnimatorObserverOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 18;

        private static readonly string[] StateNames = { "Idle", "Scan", "Shoot", "Lamp Off", "Lamp Blink" };

        // Editor variables
        [SerializeField]
        private Animator animator;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private Framework.AnimatorObserver observer;
        private int changes;
        private int loops;

        #region Unity methods
        private void Awake() {
            observer = new Framework.AnimatorObserver(animator);
        }

        private void OnEnable() {
            observer.OnAnimationStateChanged += OnStateChanged;
            observer.OnAnimationLoopStarted += OnLoopStarted;
        }

        private void Start() {
            observer.Start();
        }

        private void Update() {
            observer.Update();
            stateText.text = $"Layer 0: {GetName(animator.GetCurrentAnimatorStateInfo(0))}\n" +
                $"Layer 1: {GetName(animator.GetCurrentAnimatorStateInfo(1))}\nState changes: {changes}\nLoops: {loops}";
        }

        private void OnDisable() {
            observer.OnAnimationStateChanged -= OnStateChanged;
            observer.OnAnimationLoopStarted -= OnLoopStarted;
        }
        #endregion

        #region Public methods
        public void Play(string trigger) {
            animator.SetTrigger(trigger);
        }

        public void SetSpeed(float speed) {
            animator.speed = speed;
        }
        #endregion

        #region Private methods
        private void OnStateChanged(int layer, AnimatorStateInfo previous, AnimatorStateInfo current) {
            changes++;
            Log($"Changed, layer {layer}: {GetName(previous)}  →  {GetName(current)}");
        }

        private void OnLoopStarted(int layer, AnimatorStateInfo state, int loopCount) {
            loops++;
            Log($"Loop, layer {layer}: {GetName(state)}  ×{loopCount}");
        }

        private static string GetName(AnimatorStateInfo state) {
            foreach (var stateName in StateNames)
                if (state.IsName(stateName))
                    return stateName;
            return "none";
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
