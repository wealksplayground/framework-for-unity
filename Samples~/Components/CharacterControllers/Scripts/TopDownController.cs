using UnityEngine;
using WealksPlayground.Components.Cameras.Runtime;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>Character that is seen from above, with a camera that never turns. The body looks where it walks.</summary>
    public class TopDownController : CharacterBase {
        // Protected properties
        protected override CameraComponent FollowCamera => topDownCamera;

        // Editor variables
        [Header("Top-down settings")]
        [SerializeField]
        private TopDownCamera topDownCamera;
    }
}
