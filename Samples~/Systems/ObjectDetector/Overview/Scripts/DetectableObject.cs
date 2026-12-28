using System;
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Samples {
    /// <summary>Object that turns red while it is detected. It goes on the same object as the collider.</summary>
    public class DetectableObject : MonoBehaviour, IDetectable {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        // Public properties
        public event Action<string> Notified;
        public bool CanBeDetected { get; set; } = true;

        // Editor variables
        [SerializeField]
        private Renderer objectRenderer;
        [SerializeField]
        private Color detectedColor;

        #region Public methods
        public void OnDetected() {
            var properties = new MaterialPropertyBlock();
            properties.SetColor(BaseColorId, detectedColor);
            objectRenderer.SetPropertyBlock(properties);
            Notified?.Invoke($"{name}.OnDetected");
        }

        public void OnLostDetection() {
            objectRenderer.SetPropertyBlock(null);
            Notified?.Invoke($"{name}.OnLostDetection");
        }
        #endregion
    }
}
