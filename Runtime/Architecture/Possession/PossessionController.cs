using WealksPlayground.Architecture.Possession.Runtime.Interfaces;

namespace WealksPlayground.Architecture.Possession.Runtime {
    /// <summary>
    /// Ready-to-use <see cref="IController"/> that possesses a single <see cref="IPawn"/> at a time,
    /// following an Unreal-style possession model where possessing a new pawn releases the previous one
    /// first. Reentrant possession changes requested from within the pawn callbacks are rejected.
    /// </summary>
    /// <remarks>
    /// The <see cref="IPawn.OnPossessed"/> and <see cref="IPawn.OnUnpossessed"/> callbacks must not throw.
    /// <see cref="Pawn"/> is assigned before the callbacks run, so a callback that throws leaves the new pawn
    /// assigned even though the callback never completed, resulting in a partially applied possession.
    /// </remarks>
    public class PossessionController : IController {
        // Public properties
        /// <summary>The pawn currently under control, or <c>null</c> when the controller possesses nothing.</summary>
        public IPawn Pawn => possessed;

        // Private variables
        private IPawn possessed;
        private bool isTransitioning;

        #region Public calls
        /// <summary>
        /// Takes control of the given pawn, releasing the previously possessed one first. Returns early when
        /// the pawn is already possessed, and is rejected while another possession change is in progress.
        /// </summary>
        /// <param name="possessable">Pawn to possess.</param>
        /// <returns>True when the controller possesses the pawn after the call; false when the pawn is null or the request is made during an ongoing transition.</returns>
        public bool Possess(IPawn possessable) {
            if (possessable == null)
                return false;
            if (possessable == possessed)
                return true;
            if (isTransitioning)
                return false;

            isTransitioning = true;
            var previous = possessed;
            possessed = possessable;

            try {
                previous?.OnUnpossessed(this);
                possessable.OnPossessed(this);
            } finally {
                isTransitioning = false;
            }

            return true;
        }

        /// <summary>
        /// Releases the currently possessed pawn, if any, leaving the controller possessing nothing. Does
        /// nothing while a possession change is in progress.
        /// </summary>
        public void Unpossess() {
            if (possessed == null)
                return;
            if (isTransitioning)
                return;

            isTransitioning = true;
            var previous = possessed;
            possessed = null;

            try {
                previous.OnUnpossessed(this);
            } finally {
                isTransitioning = false;
            }
        }
        #endregion
    }
}
