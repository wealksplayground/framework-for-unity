namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Enums {
    /// <summary>Classifies the effect a <see cref="POCOs.KinematicForce"/> applies when resolved.</summary>
    public enum KinematicForceType {
        /// <summary>Invalid or unset value.</summary>
        None = 0,

        /// <summary>Contributes to positional displacement (movement, gravity, jump).</summary>
        Translation,

        /// <summary>Contributes to rotational change.</summary>
        Rotation
    }
}
