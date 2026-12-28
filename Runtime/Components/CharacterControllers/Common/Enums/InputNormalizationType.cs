namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Enums {
    /// <summary>Determines how <see cref="Components.PlayerInput"/> reshapes input that passes the dead zone.</summary>
    public enum InputNormalizationType {
        /// <summary>Input is used as-is, with no clamping.</summary>
        None,

        /// <summary>Each axis is clamped independently to the range [-1, 1], preserving a square input region.</summary>
        Linear,

        /// <summary>The vector magnitude is clamped to 1, preserving a circular input region.</summary>
        Radial
    }
}
