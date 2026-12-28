using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Iterative transformation that rotates the transform towards the target rotation over a fixed duration.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/RotateToTargetTime")]
    public sealed class RotateToTargetTime : TargetedTransformTime {
        // Private variables
        private Quaternion origin;

        #region Protected methods
        protected override void CaptureOrigin() {
            origin = transform.rotation;
        }

        protected override void ApplyTransformation(float t) {
            transform.rotation = Quaternion.Slerp(origin, Target.rotation, t);
        }

        protected override void SnapToOrigin() {
            transform.rotation = origin;
        }
        #endregion
    }
}
