using System;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Enums {
    /// <summary>Flags selecting which sweeps a <see cref="Components.PhysicsCheck"/> runs.</summary>
    [Flags]
    public enum PhysicsChecks {
        /// <summary>No sweep is run.</summary>
        None = 0,

        /// <summary>Downward sweep testing for walkable ground.</summary>
        GroundCheck = 1 << 0,

        /// <summary>Upward sweep testing for an overhead ceiling.</summary>
        CeilingCheck = 1 << 1,

        /// <summary>Upward sweep testing for clearance to stand up.</summary>
        StandCheck = 1 << 2,
    }
}
