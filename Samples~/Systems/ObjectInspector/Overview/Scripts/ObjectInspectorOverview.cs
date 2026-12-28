using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Systems.ObjectInspector.Runtime.Enums;
using WealksPlayground.Systems.ObjectInspector.Runtime.POCOs;
using WealksPlayground.Systems.ObjectInspector.Runtime.Structs;
using Framework = WealksPlayground.Systems.ObjectInspector.Runtime;

namespace WealksPlayground.Systems.ObjectInspector.Samples {
    /// <summary>Inspects an object and changes the settings of the inspector while it is in use.</summary>
    public class ObjectInspectorOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 10;

        // Editor variables
        [SerializeField]
        private Transform inspectedObject;
        [SerializeField]
        private Transform inspectionPoint;
        [SerializeField]
        private InspectorConfiguration configuration;
        [SerializeField]
        private float rotationSpeed;
        [SerializeField]
        private float panSpeed;
        [SerializeField]
        private float zoomSpeed;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private Framework.ObjectInspector inspector;

        #region Unity methods
        private void Awake() {
            inspector = new Framework.ObjectInspector(configuration);
        }

        private void OnEnable() {
            inspector.OnInspectionStarted += OnInspectionStarted;
            inspector.OnInspectionFinished += OnInspectionFinished;
        }

        private void Update() {
            ReadMouse();
            inspector.Update(Time.deltaTime);

            stateText.text = $"State: {inspector.State}\nNavigation: {configuration.Navigation}\n" +
                $"Limited rotation: {configuration.RotationXRange.HasValue}\n" +
                $"Inverted: X {configuration.InvertRotationXAxis}, Y {configuration.InvertRotationYAxis}\n" +
                $"Smoothing: {configuration.RotationSmooth}";
        }

        private void OnDisable() {
            inspector.OnInspectionStarted -= OnInspectionStarted;
            inspector.OnInspectionFinished -= OnInspectionFinished;
        }
        #endregion

        #region Public methods
        public void StartInspection() {
            inspector.StartInspection(inspectedObject, inspectionPoint.position, inspectionPoint.rotation, inspectionPoint.localScale);
        }

        public void EndInspection() {
            inspector.EndInspection();
        }

        public void ToggleRotate() {
            configuration.Navigation ^= InspectNavigation.Rotate;
        }

        public void ToggleZoom() {
            configuration.Navigation ^= InspectNavigation.Zoom;
        }

        public void TogglePan() {
            configuration.Navigation ^= InspectNavigation.Pan;
        }

        // Without a range, the object turns freely.
        public void ToggleRotationLimits() {
            var isLimited = configuration.RotationXRange.HasValue;
            configuration.RotationXRange = isLimited ? null : new InspectorRange(-30f, 30f);
            configuration.RotationYRange = isLimited ? null : new InspectorRange(-60f, 60f);
        }

        public void ToggleInvertX() {
            configuration.InvertRotationXAxis = !configuration.InvertRotationXAxis;
        }

        public void ToggleInvertY() {
            configuration.InvertRotationYAxis = !configuration.InvertRotationYAxis;
        }

        public void SetSmoothing(float smoothing) {
            configuration.RotationSmooth = smoothing;
            configuration.ZoomSmooth = smoothing;
            configuration.PanSmooth = smoothing;
        }
        #endregion

        #region Private methods
        private void ReadMouse() {
            var mouse = Mouse.current;
            if (mouse == null || inspector.State != InspectorState.Inspecting)
                return;

            var delta = mouse.delta.ReadValue();
            if (mouse.leftButton.isPressed)
                inspector.SetRotationOffset(rotationSpeed * new Vector2(-delta.x, delta.y));
            if (mouse.rightButton.isPressed)
                inspector.SetPanOffset(panSpeed * delta);
            inspector.SetZoomOffset(zoomSpeed * Mathf.Clamp(mouse.scroll.ReadValue().y, -1f, 1f));
        }

        private void OnInspectionStarted() {
            Log("OnInspectionStarted");
        }

        private void OnInspectionFinished() {
            Log("OnInspectionFinished");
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
