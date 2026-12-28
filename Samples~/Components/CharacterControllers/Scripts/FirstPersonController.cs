using UnityEngine;
using UnityEngine.Rendering;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;
using WealksPlayground.Components.Cameras.Runtime;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>Character that is seen through its own eyes. The body turns with the camera.</summary>
    public class FirstPersonController : CharacterBase {
        // Protected properties
        protected override CameraComponent FollowCamera => firstPersonCamera;

        // Editor variables
        [Header("First person settings")]
        [SerializeField]
        private FirstPersonCamera firstPersonCamera;

        #region Public methods
        public override void OnPossessed(IController controller) {
            base.OnPossessed(controller);
            firstPersonCamera.SetOrientation(transform.eulerAngles.y, 0f);
            // The camera is inside the body, so only its shadow is drawn.
            SetBodyShadows(ShadowCastingMode.ShadowsOnly);
        }

        public override void OnUnpossessed(IController controller) {
            base.OnUnpossessed(controller);
            if (this != null)
                SetBodyShadows(ShadowCastingMode.On);
        }
        #endregion

        #region Protected methods
        protected override void OnUpdate(float deltaTime) {
            base.OnUpdate(deltaTime);
            firstPersonCamera.SetMotion(NormalizedSpeed, IsNearGround);
        }

        protected override void TurnBody(Vector3 direction, float deltaTime) {
            TurnBodyTo(firstPersonCamera.Yaw, deltaTime);
        }
        #endregion

        #region Private methods
        private void SetBodyShadows(ShadowCastingMode mode) {
            foreach (var bodyRenderer in GetComponentsInChildren<Renderer>())
                bodyRenderer.shadowCastingMode = mode;
        }
        #endregion
    }
}
