namespace WealksPlayground.Architecture.Possession.Runtime.Interfaces {
    /// <summary>
    /// Controls a single <see cref="IPawn"/> at a time, following an Unreal-style possession model:
    /// possessing a new pawn releases the previously possessed one first. Implementations own the possession
    /// lifecycle and notify each pawn through <see cref="IPawn.OnPossessed"/> and
    /// <see cref="IPawn.OnUnpossessed"/>.
    /// </summary>
    public interface IController {
        /// <summary>The pawn currently under control, or <c>null</c> when the controller possesses nothing.</summary>
        IPawn Pawn { get; }

        /// <summary>Takes control of the given pawn, releasing the previously possessed one first.</summary>
        /// <param name="possessable">Pawn to possess.</param>
        /// <returns>True when the controller possesses the pawn after the call; false when the pawn is null or the request is rejected.</returns>
        bool Possess(IPawn possessable);

        /// <summary>Releases the currently possessed pawn, if any, leaving the controller possessing nothing.</summary>
        void Unpossess();
    }
}
