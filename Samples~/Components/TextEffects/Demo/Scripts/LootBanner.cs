using TMPro;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime;

namespace WealksPlayground.Components.TextEffects.Samples {
    /// <summary>Banner that announces the found item. The text itself says how it enters, moves and leaves.</summary>
    [RequireComponent(typeof(TextEffectAnimator))]
    public class LootBanner : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private GameObject plate;

        // Private variables
        private TextEffectAnimator animator;
        private TMP_Text text;

        #region Unity methods
        private void Awake() {
            animator = GetComponent<TextEffectAnimator>();
            text = GetComponent<TMP_Text>();
            plate.SetActive(false);
        }

        private void OnEnable() {
            animator.Hidden += OnHidden;
        }

        private void OnDisable() {
            animator.Hidden -= OnHidden;
        }
        #endregion

        #region Public methods
        public void Announce(string message) {
            plate.SetActive(true);
            text.text = message;
            animator.Show();
        }
        #endregion

        #region Private methods
        private void OnHidden() {
            plate.SetActive(false);
        }
        #endregion
    }
}
