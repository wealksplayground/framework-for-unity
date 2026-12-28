using UnityEngine;
using UnityEngine.EventSystems;

namespace WealksPlayground.Systems.ObjectInspector.Samples {
    /// <summary>Piece of the museum that can be clicked to look at it closely.</summary>
    public class ExhibitItem : MonoBehaviour, IPointerClickHandler {
        // Public properties
        public string Title => title;
        public float InspectionScale => inspectionScale;

        // Editor variables
        [SerializeField]
        private Museum museum;
        [SerializeField]
        private string title;
        [SerializeField]
        private float inspectionScale;

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            museum.Inspect(this);
        }
        #endregion
    }
}
