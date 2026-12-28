using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Iterative transformation that scales the transform towards the target scale over a fixed duration.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/ScaleToTargetTime")]
    public sealed class ScaleToTargetTime : TargetedTransformTime {
        // Private variables
        private Vector3 origin;

        #region Protected methods
        protected override void CaptureOrigin() {
            origin = transform.localScale;
        }

        protected override void ApplyTransformation(float t) {
            transform.localScale = Vector3.Lerp(origin, Target.localScale, t);
        }

        protected override void SnapToOrigin() {
            transform.localScale = origin;
        }
        #endregion
    }
}
