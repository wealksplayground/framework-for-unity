using System;
using System.Collections;
using UnityEngine;
using WealksPlayground.Components.SceneTransition.Runtime;

namespace WealksPlayground.Components.SceneTransition.Samples {
    /// <summary>Transition that covers the screen little by little.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class FadeOverlay : MonoBehaviour, ISceneTransition {
        // Editor variables
        [SerializeField]
        private float duration;

        // Private variables
        private CanvasGroup canvasGroup;

        #region Unity methods
        private void Awake() {
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }
        #endregion

        #region Public methods
        public void ShowTransition(Action onShowTransitionEnded) {
            canvasGroup.blocksRaycasts = true;
            StartCoroutine(FadeCoroutine(1f, onShowTransitionEnded));
        }

        public void HideTransition(Action onHideTransitionEnded) {
            canvasGroup.blocksRaycasts = false;
            StartCoroutine(FadeCoroutine(0f, onHideTransitionEnded));
        }
        #endregion

        #region Private methods
        private IEnumerator FadeCoroutine(float target, Action onEnded) {
            while (!Mathf.Approximately(canvasGroup.alpha, target)) {
                canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, target, Time.unscaledDeltaTime / duration);
                yield return null;
            }

            onEnded?.Invoke();
        }
        #endregion
    }
}
