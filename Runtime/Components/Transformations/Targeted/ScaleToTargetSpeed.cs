using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Iterative transformation that scales the transform towards the target scale at a constant speed.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/ScaleToTargetSpeed")]
    public sealed class ScaleToTargetSpeed : TargetedTransformSpeed {
        // Private variables
        private Vector3 origin;

        #region Protected methods
        protected override void CaptureOrigin() {
            origin = transform.localScale;
        }

        protected override bool MoveStep(bool towardOrigin, float maxDelta) {
            var destination = towardOrigin ? origin : Target.localScale;
            transform.localScale = Vector3.MoveTowards(transform.localScale, destination, maxDelta);
            return (transform.localScale - destination).sqrMagnitude <= Threshold * Threshold;
        }

        protected override void SnapToOrigin() {
            transform.localScale = origin;
        }
        #endregion
    }
}
