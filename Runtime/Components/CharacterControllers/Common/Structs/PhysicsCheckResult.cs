using UnityEngine;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Structs {
    /// <summary>
    /// Immutable result of a <see cref="Components.PhysicsCheck"/> sweep. Each field holds the hit for one check,
    /// or <c>null</c> when that check was not requested or found nothing. Being a value type, it carries the
    /// per-frame results without allocating on the heap.
    /// </summary>
    public readonly struct PhysicsCheckResult {
        /// <summary>Downward ground sweep hit, or <c>null</c> when no ground was found or the check was not requested.</summary>
        public RaycastHit? Ground { get; }

        /// <summary>Upward ceiling sweep hit, or <c>null</c> when nothing is overhead or the check was not requested.</summary>
        public RaycastHit? Ceiling { get; }

        /// <summary>Upward stand-clearance sweep hit, or <c>null</c> when clear or the check was not requested.</summary>
        public RaycastHit? Stand { get; }

        /// <summary>Initializes a new instance of the <see cref="PhysicsCheckResult"/> struct.</summary>
        /// <param name="ground">Ground sweep hit, or <c>null</c>.</param>
        /// <param name="ceiling">Ceiling sweep hit, or <c>null</c>.</param>
        /// <param name="stand">Stand-clearance sweep hit, or <c>null</c>.</param>
        public PhysicsCheckResult(RaycastHit? ground, RaycastHit? ceiling, RaycastHit? stand) {
            Ground = ground;
            Ceiling = ceiling;
            Stand = stand;
        }
    }
}
