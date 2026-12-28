using System;

namespace WealksPlayground.Components.Transformations.Runtime.Enums {
    /// <summary>
    /// Bit-flag enum used to select the axes that a component keeps frozen.
    /// Multiple axes can be combined using the bitwise OR operator.
    /// </summary>
    [Flags]
    public enum AxisType {
        /// <summary>No axis selected; all the axes stay free.</summary>
        None,
        /// <summary>The X axis.</summary>
        X = 1 << 0,
        /// <summary>The Y axis.</summary>
        Y = 1 << 1,
        /// <summary>The Z axis.</summary>
        Z = 1 << 2,
        /// <summary>All axes selected; every axis is frozen, so there is no motion.</summary>
        All = X | Y | Z
    }
}