using System;
using UnityEngine;

namespace WealksPlayground.Systems.ObjectInspector.Runtime.Structs {
    /// <summary>Inclusive minimum/maximum range used to clamp an inspection value such as a rotation, pan, or scale offset.</summary>
    [Serializable]
    public struct InspectorRange {
        // Private variables
        [SerializeField]
        private float min;
        [SerializeField]
        private float max;

        /// <summary>Lower bound of the range.</summary>
        public readonly float Min => min;
        /// <summary>Upper bound of the range.</summary>
        public readonly float Max => max;

        /// <summary>Initializes a new instance of the <see cref="InspectorRange"/> struct.</summary>
        /// <param name="min">Lower bound of the range.</param>
        /// <param name="max">Upper bound of the range.</param>
        public InspectorRange(float min, float max) {
            this.min = min;
            this.max = max;
        }

        /// <summary>Clamps the given value to the [<see cref="Min"/>, <see cref="Max"/>] range.</summary>
        /// <param name="value">Value to clamp.</param>
        public float Clamp(float value) => Mathf.Clamp(value, min, max);
    }
}
