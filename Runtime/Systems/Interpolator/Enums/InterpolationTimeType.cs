namespace WealksPlayground.Systems.Interpolator.Runtime.Enums {
    /// <summary>Determines which Unity update loop drives an interpolation.</summary>
    public enum InterpolationTimeType {
        /// <summary>Invalid or unset — using this will prevent the interpolation from being added.</summary>
        None = 0,

        /// <summary>Driven by Update (frame time).</summary>
        DeltaTime,

        /// <summary>Driven by FixedUpdate (physics time).</summary>
        FixedDeltaTime
    }
}
