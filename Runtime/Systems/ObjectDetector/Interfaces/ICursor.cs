using UnityEngine;

namespace WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces {
    /// <summary>
    /// Abstraction over a screen-space pointer used by <see cref="Strategies.CursorStrategy"/> to cast a ray
    /// into the scene from the camera.
    /// </summary>
    public interface ICursor {
        /// <summary>Current cursor position in screen-space pixels.</summary>
        public Vector2 Position { get; }
    }
}
