namespace WealksPlayground.Components.TextEffects.Runtime.Enums {
    /// <summary>Stage of a text in its cycle: hidden, appearing, visible and disappearing.</summary>
    public enum TextEffectState {
        /// <summary>No character is visible.</summary>
        Hidden,
        /// <summary>The characters are entering.</summary>
        Appearing,
        /// <summary>Every character has entered.</summary>
        Visible,
        /// <summary>The characters are leaving.</summary>
        Disappearing
    }
}
