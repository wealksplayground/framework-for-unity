namespace WealksPlayground.Components.Dialogue.Runtime.Import.Enums {
    /// <summary>
    /// Mood carried by an imported dialogue node. Kept independent from the runtime <c>Mood</c> enum so the
    /// import layer does not depend on it; the two share value order, so one maps onto the other by value.
    /// </summary>
    public enum ImportMoodType {
        None,
        Neutral,
        Happy,
        Sad,
        Angry,
        Surprised,
        Confused,
        Fearful
    }
}
