using System;
using UnityEngine;
using WealksPlayground.Systems.ObjectInspector.Runtime.Enums;
using WealksPlayground.Systems.ObjectInspector.Runtime.Structs;

namespace WealksPlayground.Systems.ObjectInspector.Runtime.POCOs {
    /// <summary>
    /// Settings that drive an <see cref="ObjectInspector"/>: allowed interactions, transition timing,
    /// per-channel smoothing, and the ranges that clamp rotation, pan, and scale input.
    /// </summary>
    [Serializable]
    public class InspectorConfiguration {
        /// <summary>Optional clamp for the accumulated rotation around the X axis. Null leaves it unbounded.</summary>
        public InspectorRange? RotationXRange {
            get => limitRotationX ? rotationXRange : (InspectorRange?)null;
            set {
                limitRotationX = value.HasValue;
                rotationXRange = value.GetValueOrDefault();
            }
        }

        /// <summary>Optional clamp for the accumulated rotation around the Y axis. Null leaves it unbounded.</summary>
        public InspectorRange? RotationYRange {
            get => limitRotationY ? rotationYRange : (InspectorRange?)null;
            set {
                limitRotationY = value.HasValue;
                rotationYRange = value.GetValueOrDefault();
            }
        }

        /// <summary>Bitmask of the interactions allowed while inspecting (rotate, zoom, pan).</summary>
        public InspectNavigation Navigation;
        /// <summary>Ease-in/ease-out duration in seconds; values &lt;= 0 make the transition instant.</summary>
        public float TransitionDuration;
        /// <summary>Smoothing factor applied when easing the object toward its target rotation.</summary>
        public float RotationSmooth;
        /// <summary>Smoothing factor applied when easing the object toward its target scale.</summary>
        public float ZoomSmooth;
        /// <summary>Smoothing factor applied when easing the object toward its target position.</summary>
        public float PanSmooth;
        // Unity does not serialize nullable types, so each optional range is stored as a toggle and a value.
        [SerializeField]
        private bool limitRotationX;
        [SerializeField]
        private InspectorRange rotationXRange;
        [SerializeField]
        private bool limitRotationY;
        [SerializeField]
        private InspectorRange rotationYRange;
        /// <summary>Clamp for the accumulated horizontal (X) pan offset.</summary>
        public InspectorRange PanXRange;
        /// <summary>Clamp for the accumulated vertical (Y) pan offset.</summary>
        public InspectorRange PanYRange;
        /// <summary>Clamp for the accumulated zoom (scale) offset.</summary>
        public InspectorRange ScaleRange;
        /// <summary>When true, inverts the vertical rotation input.</summary>
        public bool InvertRotationYAxis;
        /// <summary>When true, inverts the horizontal rotation input.</summary>
        public bool InvertRotationXAxis;
    }
}
