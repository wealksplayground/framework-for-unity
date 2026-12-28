namespace WealksPlayground.Systems.ObjectInspector.Runtime.Enums {
    /// <summary>
    /// Lifecycle phases of an <see cref="ObjectInspector"/> as it eases an object in, holds it for
    /// interaction, and eases it back to its original pose.
    /// </summary>
    public enum InspectorState {
        /// <summary>Idle: no object is being inspected.</summary>
        None = 0,
        /// <summary>Easing the object from its original pose toward the inspection anchor.</summary>
        StartInspection,
        /// <summary>Holding the object at the anchor and consuming rotate, zoom, and pan input.</summary>
        Inspecting,
        /// <summary>Easing the object from its current pose back to its original one.</summary>
        FinishInspection
    }
}
