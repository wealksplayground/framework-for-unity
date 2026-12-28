using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime;

namespace WealksPlayground.Components.TextEffects.Samples {
    /// <summary>Plays the same text in the interface and in the scene, and controls both animations.</summary>
    public class TextEffectsOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 13;
        private const float FAST_SPEED = 4f;

        // Editor variables
        [SerializeField]
        private TextEffectAnimator interfaceAnimator;
        [SerializeField]
        private TextEffectAnimator sceneAnimator;
        [SerializeField]
        private TMP_Text sourceText;
        [SerializeField]
        [TextArea]
        private string[] texts;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private bool isPaused;

        #region Unity methods
        private void OnEnable() {
            interfaceAnimator.Shown += OnShown;
            interfaceAnimator.Hidden += OnHidden;
        }

        private void Start() {
            SetText(0);
        }

        private void Update() {
            stateText.text = $"State: {interfaceAnimator.State}\nPlaybackSpeed: {interfaceAnimator.PlaybackSpeed}\n" +
                $"Paused: {isPaused}\nReducedMotion: {TextEffectSettings.ReducedMotion}";
        }

        // The setting is global, so it does not have to outlive the sample.
        private void OnDisable() {
            interfaceAnimator.Shown -= OnShown;
            interfaceAnimator.Hidden -= OnHidden;
            TextEffectSettings.ReducedMotion = false;
        }
        #endregion

        #region Public methods
        // A new text plays its appearance on its own.
        public void SetText(int index) {
            sourceText.text = $"<noparse>{texts[index]}</noparse>";
            interfaceAnimator.GetComponent<TMP_Text>().text = texts[index];
            sceneAnimator.GetComponent<TMP_Text>().text = texts[index];
        }

        public void Show() {
            interfaceAnimator.Show();
            sceneAnimator.Show();
        }

        public void Hide() {
            interfaceAnimator.Hide();
            sceneAnimator.Hide();
        }

        public void Skip() {
            interfaceAnimator.Skip();
            sceneAnimator.Skip();
        }

        public void TogglePause() {
            isPaused = !isPaused;
            foreach (var animator in new[] { interfaceAnimator, sceneAnimator }) {
                if (isPaused)
                    animator.Pause();
                else
                    animator.Resume();
            }
        }

        public void ToggleSpeed() {
            var speed = interfaceAnimator.PlaybackSpeed < FAST_SPEED ? FAST_SPEED : 1f;
            interfaceAnimator.PlaybackSpeed = speed;
            sceneAnimator.PlaybackSpeed = speed;
        }

        public void ToggleReducedMotion() {
            TextEffectSettings.ReducedMotion = !TextEffectSettings.ReducedMotion;
        }
        #endregion

        #region Private methods
        private void OnShown() {
            Log("Shown");
        }

        private void OnHidden() {
            Log("Hidden");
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
