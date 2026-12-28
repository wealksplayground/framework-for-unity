using UnityEngine;
using UnityEngine.EventSystems;
using WealksPlayground.Components.SceneTransition.Runtime;

namespace WealksPlayground.Components.SceneTransition.Samples {
    /// <summary>Door that leads to another scene. Without a scene name, it goes back to the one the player came from.</summary>
    public class Door : MonoBehaviour, IPointerClickHandler {
        // Editor variables
        [SerializeField]
        private SceneTransitionComponent sceneTransitionComponent;
        [SerializeField]
        private DoorFade fade;
        [SerializeField]
        private string sceneName;
        [SerializeField]
        private GameObject missingSceneNotice;

        // Private variables
        private static string previousScenePath;
        private string destination;

        #region Unity methods
        private void Awake() {
            destination = string.IsNullOrEmpty(sceneName) ? previousScenePath : sceneName;
            missingSceneNotice.SetActive(!Application.CanStreamedLevelBeLoaded(destination));
        }
        #endregion

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            if (!Application.CanStreamedLevelBeLoaded(destination))
                return;

            // Several samples have a scene with the same name, so the path is the only safe way back.
            previousScenePath = gameObject.scene.path;
            sceneTransitionComponent.SceneTransition.LoadSceneAsync(destination, fade);
        }
        #endregion
    }
}
