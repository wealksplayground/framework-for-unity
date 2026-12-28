using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Iterative transformation that moves the transform towards the target position at a constant speed.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/MoveToTargetSpeed")]
    public sealed class MoveToTargetSpeed : TargetedTransformSpeed {
        // Private variables
        private Vector3 origin;

        #region Protected methods
        protected override void CaptureOrigin() {
            origin = transform.position;
        }

        protected override bool MoveStep(bool towardOrigin, float maxDelta) {
            var destination = towardOrigin ? origin : Target.position;
            transform.position = Vector3.MoveTowards(transform.position, destination, maxDelta);
            return (transform.position - destination).sqrMagnitude <= Threshold * Threshold;
        }

        protected override void SnapToOrigin() {
            transform.position = origin;
        }
        #endregion
    }
}
