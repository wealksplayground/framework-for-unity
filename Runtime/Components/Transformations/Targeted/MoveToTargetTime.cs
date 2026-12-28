using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Iterative transformation that moves the transform towards the target position over a fixed duration.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/MoveToTargetTime")]
    public sealed class MoveToTargetTime : TargetedTransformTime {
        // Private variables
        private Vector3 origin;

        #region Protected methods
        protected override void CaptureOrigin() {
            origin = transform.position;
        }

        protected override void ApplyTransformation(float t) {
            transform.position = Vector3.Lerp(origin, Target.position, t);
        }

        protected override void SnapToOrigin() {
            transform.position = origin;
        }
        #endregion
    }
}
