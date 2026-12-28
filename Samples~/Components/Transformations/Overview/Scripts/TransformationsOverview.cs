using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WealksPlayground.Components.Transformations.Runtime;

namespace WealksPlayground.Components.Transformations.Samples {
    /// <summary>Shows every transformation of the module. Each family appears and disappears with its button.</summary>
    public class TransformationsOverview : MonoBehaviour {
        /// <summary>Exhibits that appear at the same time.</summary>
        [Serializable]
        private struct Family {
            public Button Button;
            public GameObject[] Exhibits;
        }

        /// <summary>Look of a family button.</summary>
        [Serializable]
        private struct ButtonLook {
            public Sprite Sprite;
            public SpriteState OtherSprites;
            public Color LabelColor;
        }

        private const int MAX_MESSAGES = 6;

        // Editor variables
        [SerializeField]
        private Family[] families;
        [SerializeField]
        private int firstFamily;
        [SerializeField]
        private int endlessFamily;
        [SerializeField]
        private float endlessDuration;
        [SerializeField]
        private Transform copiesParent;
        [SerializeField]
        private ButtonLook activeLook;
        [SerializeField]
        private ButtonLook inactiveLook;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private readonly Dictionary<GameObject, GameObject> copies = new Dictionary<GameObject, GameObject>();
        private bool[] activeFamilies;
        private float endlessTime;

        #region Unity methods
        private void Start() {
            activeFamilies = new bool[families.Length];
            Toggle(firstFamily);
        }

        // Translate never stops, so its family starts again before the object goes too far.
        private void Update() {
            if (!activeFamilies[endlessFamily])
                return;

            endlessTime += Time.deltaTime;
            if (endlessTime >= endlessDuration)
                Show(endlessFamily);
        }
        #endregion

        #region Public methods
        public void Toggle(int family) {
            activeFamilies[family] = !activeFamilies[family];
            if (activeFamilies[family])
                Show(family);
            else
                Hide(family);
            SetLook(families[family].Button, activeFamilies[family] ? activeLook : inactiveLook);
        }
        #endregion

        #region Private methods
        // The components keep the initial value when they wake up, so each time they are created again.
        private void Show(int family) {
            Hide(family);
            if (family == endlessFamily)
                endlessTime = 0f;

            foreach (var exhibit in families[family].Exhibits) {
                var copy = Instantiate(exhibit, copiesParent);
                copy.name = exhibit.name;
                copy.SetActive(true);
                copies[exhibit] = copy;
                Subscribe(copy);
            }
        }

        private void Hide(int family) {
            foreach (var exhibit in families[family].Exhibits)
                if (copies.Remove(exhibit, out var copy))
                    Destroy(copy);
        }

        private void SetLook(Button button, ButtonLook look) {
            button.image.sprite = look.Sprite;
            button.spriteState = look.OtherSprites;
            button.GetComponentInChildren<TMP_Text>().color = look.LabelColor;
        }

        private void Subscribe(GameObject copy) {
            foreach (var transformation in copy.GetComponentsInChildren<TargetedTransformSpeed>())
                transformation.Completed += () => Log($"{copy.name}: Completed");
            foreach (var transformation in copy.GetComponentsInChildren<TargetedTransformTime>())
                transformation.Completed += () => Log($"{copy.name}: Completed");
            foreach (var transformation in copy.GetComponentsInChildren<FollowPathBase>()) {
                transformation.PathCompleted += () => Log($"{copy.name}: PathCompleted");
                transformation.WaypointReached += index => Log($"{copy.name}: WaypointReached({index})");
            }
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
