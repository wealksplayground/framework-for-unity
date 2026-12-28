namespace WealksPlayground.Components.Transformations.Runtime.Enums {
    /// <summary>Repeat mode of the iterative transformations that are directed towards a target.</summary>
    public enum RepeatModeType {
        /// <summary>The transformation is not executed.</summary>
        None = 0,
        /// <summary>Advances up to the target and then stops.</summary>
        Single,
        /// <summary>On reaching the target, restores the original value and repeats.</summary>
        Loop,
        /// <summary>On reaching the target, returns to the origin and repeats.</summary>
        PingPong
    }
}
