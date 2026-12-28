using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WealksPlayground.Components.SceneTransition.Runtime {
    /// <summary>
    /// Loads and unloads scenes asynchronously, optionally covering the screen with an
    /// <see cref="ISceneTransition"/> overlay while the load runs. Built by
    /// <see cref="SceneTransitionComponent"/>.
    /// </summary>
    public class SceneTransition {
        // Public events
        /// <summary>Raised when a transitioned load begins, right before the overlay is shown.</summary>
        public event Action OnTransitionStarted;

        /// <summary>Raised after the overlay is hidden and a transitioned load has completed.</summary>
        public event Action OnTransitionEnded;

        /// <summary>Raised with the scene name once a load operation completes.</summary>
        public event Action<string> OnSceneLoaded;

        /// <summary>Raised with the scene name once an unload operation completes.</summary>
        public event Action<string> OnSceneUnloaded;

        /// <summary>Raised with the scene name when a load or unload operation fails.</summary>
        public event Action<string> OnTransitionFailed;

        // Private variables
        private bool isTransitioning;

        internal SceneTransition() { }

        #region Public calls
        /// <summary>
        /// Loads a scene in <see cref="LoadSceneMode.Single"/>, replacing the active scene. When a
        /// <paramref name="transition"/> is supplied, the overlay is shown first, the scene is loaded
        /// while covered, and the overlay is then hidden. Ignored while another transition is running.
        /// </summary>
        /// <param name="sceneName">Name of the scene to load. Must be in the Scene List (Build Profiles).</param>
        /// <param name="transition">Optional overlay to show during the load; <c>null</c> loads without one.</param>
        public void LoadSceneAsync(string sceneName, ISceneTransition transition = null) {
            if (!isTransitioning) {
                if (transition != null) {
                    isTransitioning = true;
                    OnTransitionStarted?.Invoke();
                    transition.ShowTransition(() => ExecuteLoadAsync(sceneName, LoadSceneMode.Single, transition));
                } else {
                    ExecuteLoadAsync(sceneName, LoadSceneMode.Single, null);
                }
            }
        }

        /// <summary>
        /// Loads a scene in <see cref="LoadSceneMode.Additive"/>, keeping the currently loaded scenes.
        /// Runs without a transition overlay.
        /// </summary>
        /// <param name="sceneName">Name of the scene to load additively. Must be in the Scene List (Build Profiles).</param>
        public void LoadAdditiveSceneAsync(string sceneName) {
            ExecuteLoadAsync(sceneName, LoadSceneMode.Additive, null);
        }

        /// <summary>
        /// Unloads a previously loaded scene. Raises <see cref="OnSceneUnloaded"/> on success and
        /// <see cref="OnTransitionFailed"/> when the scene is invalid or not currently loaded.
        /// </summary>
        /// <param name="sceneName">Name of the loaded scene to unload.</param>
        public void UnloadSceneAsync(string sceneName) {
            AsyncOperation operation;
            try {
                operation = SceneManager.UnloadSceneAsync(sceneName);
            } catch (ArgumentException exception) {
                // Unity throws instead of returning null for a scene that is not loaded.
                Debug.LogError($"Failed to unload scene '{sceneName}': {exception.Message}");
                OnTransitionFailed?.Invoke(sceneName);
                return;
            }

            if (operation == null) {
                OnTransitionFailed?.Invoke(sceneName);
                return;
            }

            operation.completed += _ => OnSceneUnloaded?.Invoke(sceneName);
        }
        #endregion

        #region Private methods
        private void ExecuteLoadAsync(string sceneName, LoadSceneMode mode, ISceneTransition transition) {
            AsyncOperation operation;
            try {
                operation = SceneManager.LoadSceneAsync(sceneName, mode);
            } catch (ArgumentException exception) {
                // Unity returns null for a scene missing from the Scene List, which is handled below.
                Debug.LogError($"Failed to load scene '{sceneName}': {exception.Message}");
                HandleLoadFailed(sceneName, transition);
                return;
            }

            if (operation == null) {
                HandleLoadFailed(sceneName, transition);
                return;
            }

            operation.completed += _ => {
                OnSceneLoaded?.Invoke(sceneName);
                transition?.HideTransition(() => {
                    isTransitioning = false;
                    OnTransitionEnded?.Invoke();
                });
            };
        }

        private void HandleLoadFailed(string sceneName, ISceneTransition transition) {
            // Reveal the shown overlay so a failed load never leaves the screen permanently blocked.
            if (transition != null) {
                transition.HideTransition(() => {
                    isTransitioning = false;
                    OnTransitionFailed?.Invoke(sceneName);
                });
            } else {
                // A load without an overlay never sets the busy flag, which may belong to a transition in progress.
                OnTransitionFailed?.Invoke(sceneName);
            }
        }
        #endregion
    }
}
