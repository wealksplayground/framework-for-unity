using System;
using UnityEngine;
using WealksPlayground.Systems.ObjectInspector.Runtime.Enums;
using WealksPlayground.Systems.ObjectInspector.Runtime.POCOs;

namespace WealksPlayground.Systems.ObjectInspector.Runtime {
    /// <summary>
    /// Drives an object inspection: eases a target transform from its original pose to a fixed inspection
    /// anchor and, while inspecting, lets the caller rotate the object, zoom it, and pan its position
    /// according to the enabled <see cref="InspectNavigation"/> flags. When the inspection ends the object
    /// eases from its current (possibly manipulated) pose back to the original one.
    /// <para>
    /// Pure C# class with no <see cref="MonoBehaviour"/> dependency: it owns no clock and is advanced
    /// externally by calling <see cref="Update"/> each frame, so it plugs into any driving loop.
    /// </para>
    /// </summary>
    public class ObjectInspector {
        // Public events
        /// <summary>Raised when an inspection begins, at the start of <see cref="StartInspection"/>.</summary>
        public event Action OnInspectionStarted;
        /// <summary>
        /// Raised when an inspection ends: once the object has fully returned to its original pose, or when it is
        /// destroyed during the inspection.
        /// </summary>
        public event Action OnInspectionFinished;

        // Public properties
        /// <summary>Current lifecycle phase of the inspection.</summary>
        public InspectorState State => state;

        // Private variables
        private readonly InspectorConfiguration configuration;
        private InspectorState state;
        private float transition;
        private Transform inspectObject;
        private Vector3 inspectPosition;
        private Quaternion inspectRotation;
        private Vector3 inspectScale;
        private Vector3 objectPosition;
        private Quaternion objectRotation;
        private Vector3 objectScale;
        private Vector3 targetPosition;
        private Quaternion targetRotation;
        private Vector3 targetScale;
        private Vector2 rotation;
        private Vector2 pan;
        private float scale;

        /// <summary>Initializes a new instance of the <see cref="ObjectInspector"/> class.</summary>
        /// <param name="configuration">Inspection settings: allowed interactions, transition duration, smoothing factors, and value ranges.</param>
        public ObjectInspector(InspectorConfiguration configuration) {
            this.configuration = configuration;
            state = InspectorState.None;
            transition = 0;
            inspectObject = null;
            inspectPosition = Vector3.zero;
            inspectRotation = Quaternion.identity;
            inspectScale = Vector3.zero;
            objectPosition = Vector3.zero;
            objectRotation = Quaternion.identity;
            objectScale = Vector3.zero;
            targetPosition = Vector3.zero;
            targetRotation = Quaternion.identity;
            targetScale = Vector3.zero;
            rotation = Vector2.zero;
            pan = Vector2.zero;
            scale = 0f;
        }

        #region Public calls
        /// <summary>Accumulates a rotation input for the object. Ignored unless rotation is enabled in the configuration.</summary>
        /// <param name="rotationOffset">Incremental rotation input to apply this frame, clamped to the configured rotation ranges.</param>
        public void SetRotationOffset(Vector2 rotationOffset) {
            if (rotationOffset != Vector2.zero && (configuration.Navigation & InspectNavigation.Rotate) != 0) {
                rotation.x += configuration.InvertRotationYAxis ? -rotationOffset.y : rotationOffset.y;
                if (configuration.RotationXRange.HasValue)
                    rotation.x = configuration.RotationXRange.Value.Clamp(rotation.x);

                rotation.y += configuration.InvertRotationXAxis ? -rotationOffset.x : rotationOffset.x;
                if (configuration.RotationYRange.HasValue)
                    rotation.y = configuration.RotationYRange.Value.Clamp(rotation.y);

                targetRotation = Quaternion.AngleAxis(rotation.x, Vector3.right) * Quaternion.AngleAxis(rotation.y, Vector3.up) * inspectRotation;
            }
        }

        /// <summary>Accumulates a zoom input for the object. Ignored unless zoom is enabled in the configuration.</summary>
        /// <param name="zoomOffset">Incremental zoom input to apply this frame, clamped to the configured scale range.</param>
        public void SetZoomOffset(float zoomOffset) {
            if (zoomOffset != 0f && (configuration.Navigation & InspectNavigation.Zoom) != 0) {
                scale += zoomOffset;
                scale = configuration.ScaleRange.Clamp(scale);

                targetScale = inspectScale + Vector3.one * scale;
            }
        }

        /// <summary>Accumulates a pan input for the object. Ignored unless pan is enabled in the configuration.</summary>
        /// <param name="panOffset">Incremental pan input to apply this frame, clamped to the configured pan ranges.</param>
        public void SetPanOffset(Vector2 panOffset) {
            if (panOffset != Vector2.zero && (configuration.Navigation & InspectNavigation.Pan) != 0) {
                pan += panOffset;
                pan.x = configuration.PanXRange.Clamp(pan.x);
                pan.y = configuration.PanYRange.Clamp(pan.y);

                targetPosition = inspectPosition + (Vector3)pan;
            }
        }

        /// <summary>
        /// Begins inspecting the given transform, easing it from its current world pose toward the inspection anchor.
        /// The original pose is captured so the object can be restored when the inspection ends.
        /// </summary>
        /// <param name="inspectObject">Transform to inspect; ignored when null.</param>
        /// <param name="inspectPosition">World position of the inspection anchor.</param>
        /// <param name="inspectRotation">World rotation of the inspection anchor.</param>
        /// <param name="inspectScale">Local scale at the inspection anchor.</param>
        public void StartInspection(Transform inspectObject, Vector3 inspectPosition, Quaternion inspectRotation, Vector3 inspectScale) {
            if (inspectObject != null && state == InspectorState.None) {
                OnInspectionStarted?.Invoke();
                state = InspectorState.StartInspection;
                transition = 0;

                this.inspectObject = inspectObject;
                this.inspectPosition = inspectPosition;
                this.inspectRotation = inspectRotation;
                this.inspectScale = inspectScale;
                objectPosition = inspectObject.position;
                objectRotation = inspectObject.rotation;
                objectScale = inspectObject.localScale;
                targetPosition = inspectPosition;
                targetRotation = inspectRotation;
                targetScale = inspectScale;

                rotation = Vector2.zero;
                pan = Vector2.zero;
                scale = 0f;
            }
        }

        /// <summary>
        /// Ends the current inspection, easing the object from its current pose back to the original one.
        /// Does nothing when no inspection is in progress, and finishes at once when the object has been destroyed.
        /// </summary>
        public void EndInspection() {
            if (state == InspectorState.StartInspection || state == InspectorState.Inspecting) {
                if (inspectObject == null) {
                    AbortInspection();
                    return;
                }

                inspectPosition = inspectObject.position;
                inspectRotation = inspectObject.rotation;
                inspectScale = inspectObject.localScale;
                transition = configuration.TransitionDuration;
                state = InspectorState.FinishInspection;

                rotation = Vector2.zero;
                pan = Vector2.zero;
                scale = 0f;
            }
        }

        /// <summary>
        /// Advances the inspection by one step. Drive it from a <c>MonoBehaviour.Update</c> with the frame delta time.
        /// Navigation input is supplied separately through <see cref="SetRotationOffset"/>, <see cref="SetZoomOffset"/>, and <see cref="SetPanOffset"/>.
        /// </summary>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        public void Update(float deltaTime) {
            if (state != InspectorState.None && inspectObject == null) {
                AbortInspection();
                return;
            }

            switch (state) {
                case InspectorState.StartInspection:
                    StartInspectionUpdate(deltaTime);
                    break;
                case InspectorState.Inspecting:
                    Inspecting(deltaTime);
                    break;
                case InspectorState.FinishInspection:
                    EndInspectionUpdate(deltaTime);
                    break;
            }
        }
        #endregion

        #region Private methods
        private void AbortInspection() {
            // The inspected object was destroyed mid-inspection: close cleanly so the consumer can unpossess the pawn.
            transition = 0f;
            rotation = Vector2.zero;
            pan = Vector2.zero;
            scale = 0f;
            state = InspectorState.None;
            OnInspectionFinished?.Invoke();
        }

        private void StartInspectionUpdate(float deltaTime) {
            transition += deltaTime;

            var t = configuration.TransitionDuration > 0f ? Mathf.Clamp(transition / configuration.TransitionDuration, 0f, 1f) : 1f;
            inspectObject.position = Vector3.Lerp(objectPosition, inspectPosition, t);
            inspectObject.rotation = Quaternion.Slerp(objectRotation, inspectRotation, t);
            inspectObject.localScale = Vector3.Lerp(objectScale, inspectScale, t);

            if (transition >= configuration.TransitionDuration) {
                transition = configuration.TransitionDuration;
                state = InspectorState.Inspecting;
            }
        }

        private void Inspecting(float deltaTime) {
            var rotationT = 1f - Mathf.Exp(-configuration.RotationSmooth * deltaTime);
            var zoomT = 1f - Mathf.Exp(-configuration.ZoomSmooth * deltaTime);
            var panT = 1f - Mathf.Exp(-configuration.PanSmooth * deltaTime);
            inspectObject.rotation = Quaternion.Slerp(inspectObject.rotation, targetRotation, rotationT);
            inspectObject.localScale = Vector3.Lerp(inspectObject.localScale, targetScale, zoomT);
            inspectObject.position = Vector3.Lerp(inspectObject.position, targetPosition, panT);
        }

        private void EndInspectionUpdate(float deltaTime) {
            transition -= deltaTime;

            var t = configuration.TransitionDuration > 0f ? Mathf.Clamp(transition / configuration.TransitionDuration, 0f, 1f) : 0f;
            inspectObject.position = Vector3.Lerp(objectPosition, inspectPosition, t);
            inspectObject.rotation = Quaternion.Slerp(objectRotation, inspectRotation, t);
            inspectObject.localScale = Vector3.Lerp(objectScale, inspectScale, t);

            if (transition <= 0f) {
                transition = 0f;
                state = InspectorState.None;
                OnInspectionFinished?.Invoke();
            }
        }
        #endregion
    }
}
