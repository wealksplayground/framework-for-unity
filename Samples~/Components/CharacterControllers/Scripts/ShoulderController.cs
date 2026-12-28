using UnityEngine;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;
using WealksPlayground.Components.Cameras.Runtime;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>Character that is seen over its shoulder. The body looks where the camera looks, so it can walk sideways.</summary>
    public class ShoulderController : CharacterBase {
        // Protected properties
        protected override CameraComponent FollowCamera => shoulderCamera;

        // Editor variables
        [Header("Shoulder settings")]
        [SerializeField]
        private ShoulderCamera shoulderCamera;
        [SerializeField]
        private float startPitch;

        #region Public methods
        public override void OnPossessed(IController controller) {
            base.OnPossessed(controller);
            shoulderCamera.SetOrientation(transform.eulerAngles.y, startPitch);
        }
        #endregion

        #region Protected methods
        protected override void TurnBody(Vector3 direction, float deltaTime) {
            TurnBodyTo(shoulderCamera.transform.eulerAngles.y, deltaTime);
        }
        #endregion
    }
}
