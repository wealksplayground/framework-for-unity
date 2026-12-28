using System;
using System.Collections;
using UnityEngine;
using WealksPlayground.Components.SceneTransition.Runtime;

namespace WealksPlayground.Components.SceneTransition.Samples {
    /// <summary>Transition that enters from the left and leaves by the right.</summary>
    public class SlideOverlay : MonoBehaviour, ISceneTransition {
        // Editor variables
        [SerializeField]
        private float duration;

        #region Unity methods
        private void Awake() {
            SetPosition(-1f);
        }
        #endregion

        #region Public methods
        public void ShowTransition(Action onShowTransitionEnded) {
            StartCoroutine(SlideCoroutine(-1f, 0f, onShowTransitionEnded));
        }

        public void HideTransition(Action onHideTransitionEnded) {
            StartCoroutine(SlideCoroutine(0f, 1f, onHideTransitionEnded));
        }
        #endregion

        #region Private methods
        private IEnumerator SlideCoroutine(float from, float to, Action onEnded) {
            for (var time = 0f; time < duration; time += Time.unscaledDeltaTime) {
                SetPosition(Mathf.SmoothStep(from, to, time / duration));
                yield return null;
            }

            SetPosition(to);
            onEnded?.Invoke();
        }

        // The anchors are fractions of the screen, so it works with any resolution.
        private void SetPosition(float position) {
            var rectTransform = (RectTransform)transform;
            rectTransform.anchorMin = new Vector2(position, 0f);
            rectTransform.anchorMax = new Vector2(position + 1f, 1f);
        }
        #endregion
    }
}
