using UnityEngine;
using UnityEngine.EventSystems;

namespace WealksPlayground.Components.TextEffects.Samples {
    /// <summary>Chest with an item. The rarer the item, the more its text stands out.</summary>
    public class LootChest : MonoBehaviour, IPointerClickHandler {
        // Editor variables
        [SerializeField]
        private LootBanner banner;
        [SerializeField]
        [TextArea]
        private string message;
        [SerializeField]
        private Transform lid;
        [SerializeField]
        private float openAngle;
        [SerializeField]
        private GameObject item;

        // Private variables
        private bool isOpen;

        #region Unity methods
        private void Awake() {
            item.SetActive(false);
        }
        #endregion

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            isOpen = !isOpen;
            lid.localRotation = Quaternion.Euler(isOpen ? openAngle : 0f, 0f, 0f);
            item.SetActive(isOpen);
            if (isOpen)
                banner.Announce(message);
        }
        #endregion
    }
}
