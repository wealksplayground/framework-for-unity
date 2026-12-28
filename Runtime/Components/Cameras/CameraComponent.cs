using UnityEngine;

namespace WealksPlayground.Components.Cameras.Runtime {
    /// <summary>
    /// Abstract base for camera components that live on the <see cref="Camera"/> GameObject and drive their own
    /// transform to track a target. Concrete cameras implement <see cref="UpdateCamera"/>, which runs in
    /// <c>LateUpdate</c> so the camera reflects the target's final transform for the frame. Active control is governed
    /// by <see cref="Behaviour.enabled"/>: a disabled component's <c>LateUpdate</c> never runs, so it leaves the
    /// render camera untouched.
    /// </summary>
    /// <remarks>
    /// The base is deliberately minimal: it owns only the target reference and the render camera, and makes no
    /// assumption about an arm, a look-at focus, or smoothing. A subclass processes its own geometry in
    /// <see cref="UpdateCamera"/> and may perform one-time setup in <see cref="OnAwake"/>, mirroring the controller
    /// pattern. When the target is null or has been destroyed, the update is skipped without touching the transform,
    /// so the camera keeps its last valid pose and never throws.
    /// </remarks>
    [RequireComponent(typeof(Camera))]
    public abstract class CameraComponent : MonoBehaviour {
        // Public properties
        /// <summary>Transform the camera tracks; may be null when no target is assigned or it was lost.</summary>
        public Transform Target => target;

        // Protected properties
        /// <summary>Render camera on this GameObject, resolved in <c>Awake</c>.</summary>
        protected Camera RenderCamera => renderCamera;

        /// <summary>Transform of the render camera this component drives.</summary>
        protected Transform CameraTransform => renderCamera.transform;

        // Editor variables
        [SerializeField]
        private Transform target;

        // Private variables
        private Camera renderCamera;

        #region Unity methods
        private void Awake() {
            renderCamera = GetComponent<Camera>();
            OnAwake();
        }

        private void LateUpdate() {
            if (target == null) return;

            UpdateCamera(Time.deltaTime);
        }
        #endregion

        #region Public calls
        /// <summary>
        /// Replaces the tracked target at runtime. The camera's orientation, arm length, and configuration are kept,
        /// but the transient collision-smoothing state is re-seeded through <see cref="OnTargetChanged"/>. A null value
        /// is allowed and represents a lost target: the camera then holds its last pose.
        /// </summary>
        /// <param name="newTarget">New target to track, or null to clear the current one.</param>
        public void SetTarget(Transform newTarget) {
            target = newTarget;
            OnTargetChanged();
        }

        /// <summary>Receives a raw per-frame look delta. Cameras without orientation input ignore it.</summary>
        /// <param name="inputDelta">Look delta where X is yaw and Y is pitch, before sensitivity scaling.</param>
        public abstract void HandleInput(Vector2 inputDelta);
        #endregion

        #region Overridable methods
        /// <summary>
        /// Positions and orients the render camera relative to the current target. Called once per frame from
        /// <c>LateUpdate</c> only while a target is assigned.
        /// </summary>
        /// <param name="deltaTime">Frame delta time in seconds; drives framerate-independent smoothing.</param>
        protected abstract void UpdateCamera(float deltaTime);

        /// <summary>Called at the end of <c>Awake</c>, after the render camera is resolved; perform setup here.</summary>
        protected virtual void OnAwake() { }

        /// <summary>Called after <see cref="SetTarget"/> assigns a new target; override to re-seed per-target transient state.</summary>
        protected virtual void OnTargetChanged() { }
        #endregion
    }
}
