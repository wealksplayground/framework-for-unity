using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Samples {
    /// <summary>Cursor that follows the mouse. A gamepad could move another one with the same interface.</summary>
    public class MouseCursor : ICursor {
        // Public properties
        public Vector2 Position => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
    }
}
