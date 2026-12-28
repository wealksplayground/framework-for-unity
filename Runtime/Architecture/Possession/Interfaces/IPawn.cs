namespace WealksPlayground.Architecture.Possession.Runtime.Interfaces {
    /// <summary>
    /// A pawn that can be possessed by an <see cref="IController"/>. The controller invokes these callbacks
    /// as it takes and releases control, always in balanced pairs.
    /// </summary>
    public interface IPawn {
        /// <summary>Invoked when the pawn is taken under control by the given controller.</summary>
        /// <param name="controller">Controller that now possesses this pawn.</param>
        void OnPossessed(IController controller);

        /// <summary>Invoked when the pawn is released from the given controller's control.</summary>
        /// <param name="controller">Controller that previously possessed this pawn.</param>
        void OnUnpossessed(IController controller);
    }
}
