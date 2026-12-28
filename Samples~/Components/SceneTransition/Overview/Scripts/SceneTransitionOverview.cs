using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using WealksPlayground.Components.SceneTransition.Runtime;

namespace WealksPlayground.Components.SceneTransition.Samples {
    /// <summary>Loads and unloads scenes with and without a transition. This object stays when the scene changes.</summary>
    public class SceneTransitionOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 13;

        // Editor variables
        [SerializeField]
        private SceneTransitionComponent sceneTransitionComponent;
        [SerializeField]
        private FadeOverlay fadeOverlay;
        [SerializeField]
        private SlideOverlay slideOverlay;
        [SerializeField]
        private GameObject[] persistentObjects;
        [SerializeField]
        private string[] roomScenes;
        [SerializeField]
        private string additiveScene;
        [SerializeField]
        private GameObject missingScenesNotice;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private static readonly string[] TransitionNames = { "none", "fade", "slide" };
        private readonly Queue<string> messages = new Queue<string>();
        private int transitionIndex = 1;

        #region Unity methods
        private void Awake() {
            foreach (var persistentObject in persistentObjects)
                DontDestroyOnLoad(persistentObject);
            missingScenesNotice.SetActive(!Application.CanStreamedLevelBeLoaded(additiveScene));
        }

        private void OnEnable() {
            var sceneTransition = sceneTransitionComponent.SceneTransition;
            sceneTransition.OnTransitionStarted += OnTransitionStarted;
            sceneTransition.OnTransitionEnded += OnTransitionEnded;
            sceneTransition.OnSceneLoaded += OnSceneLoaded;
            sceneTransition.OnSceneUnloaded += OnSceneUnloaded;
            sceneTransition.OnTransitionFailed += OnTransitionFailed;
        }

        private void Update() {
            var scenes = Enumerable.Range(0, SceneManager.sceneCount).Select(index => SceneManager.GetSceneAt(index).name);
            stateText.text = $"Transition: {TransitionNames[transitionIndex]}\nScenes:\n{string.Join("\n", scenes)}";
        }

        private void OnDisable() {
            var sceneTransition = sceneTransitionComponent.SceneTransition;
            sceneTransition.OnTransitionStarted -= OnTransitionStarted;
            sceneTransition.OnTransitionEnded -= OnTransitionEnded;
            sceneTransition.OnSceneLoaded -= OnSceneLoaded;
            sceneTransition.OnSceneUnloaded -= OnSceneUnloaded;
            sceneTransition.OnTransitionFailed -= OnTransitionFailed;
        }
        #endregion

        #region Public methods
        public void SetTransition(int index) {
            transitionIndex = index;
        }

        public void LoadRoom(int index) {
            LoadScene(roomScenes[index]);
        }

        // The game does not stay behind the transition: it is hidden and the event tells which scene failed.
        public void LoadMissingScene() {
            LoadScene("SC_Missing");
        }

        public void LoadAdditiveScene() {
            sceneTransitionComponent.SceneTransition.LoadAdditiveSceneAsync(additiveScene);
        }

        public void UnloadAdditiveScene() {
            sceneTransitionComponent.SceneTransition.UnloadSceneAsync(additiveScene);
        }
        #endregion

        #region Private methods
        private void LoadScene(string sceneName) {
            ISceneTransition transition = transitionIndex switch {
                1 => fadeOverlay,
                2 => slideOverlay,
                _ => null
            };
            sceneTransitionComponent.SceneTransition.LoadSceneAsync(sceneName, transition);
        }

        private void OnTransitionStarted() {
            Log("OnTransitionStarted");
        }

        private void OnTransitionEnded() {
            Log("OnTransitionEnded");
        }

        private void OnSceneLoaded(string sceneName) {
            Log($"OnSceneLoaded({sceneName})");
        }

        private void OnSceneUnloaded(string sceneName) {
            Log($"OnSceneUnloaded({sceneName})");
        }

        private void OnTransitionFailed(string sceneName) {
            Log($"OnTransitionFailed({sceneName})");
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
