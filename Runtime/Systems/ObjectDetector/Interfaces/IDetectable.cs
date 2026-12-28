namespace WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces {
    /// <summary>
    /// Contract for components that can be tracked by an object detector. Implementers decide whether they are
    /// currently detectable and react when they enter or leave the detected set.
    /// </summary>
    public interface IDetectable {
        /// <summary>True when this object is currently eligible to be detected.</summary>
        public bool CanBeDetected { get; }

        /// <summary>Invoked once when the object enters the detected set.</summary>
        public void OnDetected();

        /// <summary>Invoked once when the object leaves the detected set.</summary>
        public void OnLostDetection();
    }
}
