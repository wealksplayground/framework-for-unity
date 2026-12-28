using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Systems.ObjectInspector.Runtime.Enums;
using WealksPlayground.Systems.ObjectInspector.Runtime.POCOs;
using Framework = WealksPlayground.Systems.ObjectInspector.Runtime;

namespace WealksPlayground.Systems.ObjectInspector.Samples {
    /// <summary>Brings the clicked piece in front of the camera and returns it to its place.</summary>
    public class Museum : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform inspectionPoint;
        [SerializeField]
        private InspectorConfiguration configuration;
        [SerializeField]
        private float rotationSpeed;
        [SerializeField]
        private float zoomSpeed;
        [SerializeField]
        private GameObject inspectionPanel;
        [SerializeField]
        private TMP_Text titleText;

        // Private variables
        private Framework.ObjectInspector inspector;

        #region Unity methods
        private void Awake() {
            inspector = new Framework.ObjectInspector(configuration);
            inspectionPanel.SetActive(false);
        }

        private void Update() {
            inspector.Update(Time.deltaTime);

            var mouse = Mouse.current;
            if (mouse == null || inspector.State != InspectorState.Inspecting)
                return;

            var delta = mouse.delta.ReadValue();
            if (mouse.leftButton.isPressed)
                inspector.SetRotationOffset(rotationSpeed * new Vector2(-delta.x, delta.y));
            inspector.SetZoomOffset(zoomSpeed * Mathf.Clamp(mouse.scroll.ReadValue().y, -1f, 1f));
        }
        #endregion

        #region Public methods
        public void Inspect(ExhibitItem item) {
            if (inspector.State != InspectorState.None)
                return;

            titleText.text = item.Title;
            inspectionPanel.SetActive(true);
            inspector.StartInspection(item.transform, inspectionPoint.position, inspectionPoint.rotation, item.InspectionScale * Vector3.one);
        }

        public void PutBack() {
            inspectionPanel.SetActive(false);
            inspector.EndInspection();
        }
        #endregion
    }
}
