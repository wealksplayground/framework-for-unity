using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Runtime.Strategies {
    /// <summary>
    /// Detection strategy that reports the detectable objects hit by a ray cast from the camera through the
    /// center of the viewport, optionally stopping at the first hit.
    /// </summary>
    public class CameraStrategy : IDetectionStrategy {
        private const int MAX_HITS = 20;

        // Private variables
        private readonly RaycastHit[] hits;
        private readonly LayerMask detectMask;
        private readonly float distance;
        private readonly int maxHits;
        private readonly bool singleHit;
        private readonly Camera camera;
        private object detectedBuffer;

        /// <summary>Initializes a new instance of the <see cref="CameraStrategy"/> class.</summary>
        /// <param name="camera">Camera used to build a world-space ray from the center of the viewport.</param>
        /// <param name="detectMask">Layers considered during the raycast.</param>
        /// <param name="distance">Maximum distance for the raycast.</param>
        /// <param name="singleHit">Whether to stop after the first hit.</param>
        public CameraStrategy(Camera camera, LayerMask detectMask, float distance = Mathf.Infinity, bool singleHit = true) {
            this.camera = camera;
            this.detectMask = detectMask;
            this.distance = distance;
            this.singleHit = singleHit;
            maxHits = singleHit ? 1 : MAX_HITS;
            hits = new RaycastHit[maxHits];
        }

        #region Public calls
        /// <inheritdoc/>
        public IReadOnlyList<T> DetectObjects<T>() where T : Component, IDetectable {
            var detectedObjects = GetReusableBuffer<T>();
            if (camera != null) {
                var cameraRay = camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                return singleHit ? SingleHitCheck(cameraRay, detectedObjects) : MultipleHitCheck(cameraRay, detectedObjects);
            }

            return detectedObjects;
        }
        #endregion

        #region Private methods
        private List<T> GetReusableBuffer<T>() where T : Component, IDetectable {
            if (detectedBuffer is List<T> buffer) {
                buffer.Clear();
                return buffer;
            }

            var newBuffer = new List<T>(maxHits);
            detectedBuffer = newBuffer;
            return newBuffer;
        }

        private IReadOnlyList<T> SingleHitCheck<T>(Ray cameraRay, List<T> detectedObjects) where T : Component, IDetectable {
            if (Physics.Raycast(cameraRay, out var hit, distance, detectMask) && hit.collider.TryGetComponent<T>(out var detectedEntity) && detectedEntity.CanBeDetected)
                detectedObjects.Add(detectedEntity);

            return detectedObjects;
        }

        private IReadOnlyList<T> MultipleHitCheck<T>(Ray cameraRay, List<T> detectedObjects) where T : Component, IDetectable {
            var hitCount = Physics.RaycastNonAlloc(cameraRay, hits, distance, detectMask);
            for (var i = 0; i < hitCount; i++)
                if (hits[i].collider.TryGetComponent<T>(out var detectedEntity) && detectedEntity.CanBeDetected)
                    detectedObjects.Add(detectedEntity);

            return detectedObjects;
        }
        #endregion
    }
}
