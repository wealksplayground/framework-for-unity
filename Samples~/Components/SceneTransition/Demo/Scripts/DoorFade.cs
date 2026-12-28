using System;
using System.Collections;
using UnityEngine;
using WealksPlayground.Components.SceneTransition.Runtime;

namespace WealksPlayground.Components.SceneTransition.Samples {
    /// <summary>Fade that goes to the next scene with the player and disappears when the scene is visible.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class DoorFade : MonoBehaviour, ISceneTransition {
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
            DontDestroyOnLoad(gameObject);
            canvasGroup.blocksRaycasts = true;
            StartCoroutine(FadeCoroutine(1f, onShowTransitionEnded));
        }

        public void HideTransition(Action onHideTransitionEnded) {
            StartCoroutine(FadeCoroutine(0f, () => {
                onHideTransitionEnded?.Invoke();
                Destroy(gameObject);
            }));
        }
        #endregion

        #region Private methods
        private IEnumerator FadeCoroutine(float target, Action onEnded) {
            while (!Mathf.Approximately(canvasGroup.alpha, target)) {
                canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, target, Time.unscaledDeltaTime / duration);
                yield return null;
            }

            onEnded.Invoke();
        }
        #endregion
    }
}
