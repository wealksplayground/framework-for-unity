using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Iterative transformation that rotates the transform towards the target rotation at a constant angular speed.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/RotateToTargetSpeed")]
    public sealed class RotateToTargetSpeed : TargetedTransformSpeed {
        // Private variables
        private Quaternion origin;

        #region Protected methods
        protected override void CaptureOrigin() {
            origin = transform.rotation;
        }

        protected override bool MoveStep(bool towardOrigin, float maxDelta) {
            var destination = towardOrigin ? origin : Target.rotation;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, destination, maxDelta);
            return Quaternion.Angle(transform.rotation, destination) <= Threshold;
        }

        protected override void SnapToOrigin() {
            transform.rotation = origin;
        }
        #endregion
    }
}
