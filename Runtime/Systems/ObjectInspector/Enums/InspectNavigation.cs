using System;

namespace WealksPlayground.Systems.ObjectInspector.Runtime.Enums {
    /// <summary>
    /// Bitmask of the interactions allowed while an object is being inspected. Values combine with the
    /// bitwise OR operator, letting a single inspector enable any mix of rotate, zoom, and pan.
    /// </summary>
    [Flags]
    public enum InspectNavigation {
        /// <summary>No interaction is allowed; the object stays fixed at the inspection anchor.</summary>
        None = 0,
        /// <summary>The object can be rotated with the rotation input.</summary>
        Rotate = 1 << 0,
        /// <summary>The object can be zoomed (scaled) with the zoom input.</summary>
        Zoom = 1 << 1,
        /// <summary>The object can be panned (repositioned) with the pan input.</summary>
        Pan = 1 << 2,
    }
}
