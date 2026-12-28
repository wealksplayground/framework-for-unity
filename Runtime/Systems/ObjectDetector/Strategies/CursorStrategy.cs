using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Runtime.Strategies {
    /// <summary>
    /// Detection strategy that reports the detectable object under the cursor by casting a ray from the camera
    /// through the current cursor position into the scene.
    /// </summary>
    public class CursorStrategy : IDetectionStrategy {
        private const int MAX_HITS = 20;

        // Public properties
        /// <summary>Cursor providing the screen-space position the ray is cast through.</summary>
        public ICursor Cursor {
            get => cursor;
            set => cursor = value;
        }

        /// <summary>Camera used to convert the cursor position into a world-space ray.</summary>
        public Camera Camera {
            get => camera;
            set => camera = value;
        }

        // Private variables
        private readonly RaycastHit[] hits;
        private readonly LayerMask detectMask;
        private readonly bool singleHit;
        private readonly int maxHits;
        private ICursor cursor;
        private Camera camera;
        private object detectedBuffer;

        /// <summary>Initializes a new instance of the <see cref="CursorStrategy"/> class.</summary>
        /// <param name="cursor">Cursor providing the screen-space position the ray is cast through.</param>
        /// <param name="camera">Camera used to convert the cursor position into a world-space ray.</param>
        /// <param name="detectMask">Layers considered during the raycast.</param>
        /// <param name="singleHit">Whether to stop after the first hit.</param>
        public CursorStrategy(ICursor cursor, Camera camera, LayerMask detectMask, bool singleHit = true) {
            this.cursor = cursor;
            this.camera = camera;
            this.detectMask = detectMask;
            this.singleHit = singleHit;
            maxHits = singleHit ? 1 : MAX_HITS;
            hits = new RaycastHit[maxHits];
        }

        #region Public calls
        /// <inheritdoc/>
        public IReadOnlyList<T> DetectObjects<T>() where T : Component, IDetectable {
            var detectedObjects = GetReusableBuffer<T>();
            if (camera != null && cursor != null) {
                var cursorRay = camera.ScreenPointToRay((Vector3)cursor.Position);
                return singleHit ? SingleHitCheck(cursorRay, detectedObjects) : MultipleHitCheck(cursorRay, detectedObjects);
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

        private IReadOnlyList<T> SingleHitCheck<T>(Ray cursorRay, List<T> detectedObjects) where T : Component, IDetectable {
            if (Physics.Raycast(cursorRay, out var hit, Mathf.Infinity, detectMask) && hit.collider.TryGetComponent<T>(out var detectedEntity) && detectedEntity.CanBeDetected)
                detectedObjects.Add(detectedEntity);

            return detectedObjects;
        }

        private IReadOnlyList<T> MultipleHitCheck<T>(Ray cursorRay, List<T> detectedObjects) where T : Component, IDetectable {
            var hitCount = Physics.RaycastNonAlloc(cursorRay, hits, Mathf.Infinity, detectMask);
            for (var i = 0; i < hitCount; i++)
                if (hits[i].collider.TryGetComponent<T>(out var detectedEntity) && detectedEntity.CanBeDetected)
                    detectedObjects.Add(detectedEntity);

            return detectedObjects;
        }
        #endregion
    }
}
