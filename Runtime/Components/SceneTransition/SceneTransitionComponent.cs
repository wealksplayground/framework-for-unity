using UnityEngine;

namespace WealksPlayground.Components.SceneTransition.Runtime {
    /// <summary>
    /// MonoBehaviour that builds and exposes the <see cref="Runtime.SceneTransition"/> instance.
    /// It does not enforce a single instance: that is up to the code that owns the loader.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Services/SceneTransition")]
    public class SceneTransitionComponent : MonoBehaviour {
        /// <summary>The scene transition built by this component.</summary>
        public SceneTransition SceneTransition => sceneTransition ??= new SceneTransition();

        // Private variables
        private SceneTransition sceneTransition;

        #region Unity methods
        private void Awake() {
            sceneTransition ??= new SceneTransition();
        }
        #endregion
    }
}
