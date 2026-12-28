using UnityEngine;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;
using WealksPlayground.Components.Cameras.Runtime;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>Character that is seen from behind, with a camera that turns around it. The body looks where it walks.</summary>
    public class ThirdPersonController : CharacterBase {
        // Protected properties
        protected override CameraComponent FollowCamera => thirdPersonCamera;

        // Editor variables
        [Header("Third person settings")]
        [SerializeField]
        private ThirdPersonCamera thirdPersonCamera;
        [SerializeField]
        private float startPitch;

        #region Public methods
        public override void OnPossessed(IController controller) {
            base.OnPossessed(controller);
            thirdPersonCamera.SetOrientation(transform.eulerAngles.y, startPitch);
        }
        #endregion
    }
}
