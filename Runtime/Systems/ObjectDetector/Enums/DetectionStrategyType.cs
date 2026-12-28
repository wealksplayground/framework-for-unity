namespace WealksPlayground.Systems.ObjectDetector.Runtime.Enums {
    /// <summary>Names a detection strategy, for example to choose it from the Inspector. The module does not read it.</summary>
    public enum DetectionStrategyType {
        /// <summary>No strategy assigned.</summary>
        None = 0,

        /// <summary>Detects objects within range that fall inside the detector's facing field of view.</summary>
        ObjectOrientation,

        /// <summary>Detects objects within a spherical range, filtered by horizontal and vertical distance.</summary>
        ObjectPosition,

        /// <summary>Detects the object under the cursor by casting a ray from the camera.</summary>
        Cursor,

        /// <summary>Detects the object in front of the camera by casting a ray from its center.</summary>
        Camera
    }
}
