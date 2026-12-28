using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Runtime {
    /// <summary>
    /// Tracks the set of detectable components resolved by an <see cref="IDetectionStrategy"/>. Each update it
    /// reconciles the newly detected objects against the current set, invoking <see cref="IDetectable.OnDetected"/>
    /// on objects that enter the set and <see cref="IDetectable.OnLostDetection"/> on objects that leave it.
    /// </summary>
    /// <typeparam name="T">Detectable component type this detector tracks.</typeparam>
    public class ObjectDetector<T> where T : Component, IDetectable {
        // Public properties
        /// <summary>
        /// Read-only view of the currently detected objects. Backed by an internal collection kept in sync as
        /// objects are detected and lost, so accessing this property allocates nothing.
        /// </summary>
        public IReadOnlyList<T> DetectedObjects => readOnlyDetectedObjects;

        // Private variables
        private readonly IDetectionStrategy detectionStrategy;
        private readonly HashSet<T> detectedObjects;
        private readonly List<T> detectedObjectsList;
        private readonly ReadOnlyCollection<T> readOnlyDetectedObjects;
        private readonly HashSet<T> incomingObjects;
        private readonly List<T> lostObjects;

        /// <summary>Initializes a new instance of the <see cref="ObjectDetector{T}"/> class.</summary>
        /// <param name="detectionStrategy">Strategy used to resolve the detected objects on each update.</param>
        public ObjectDetector(IDetectionStrategy detectionStrategy) {
            this.detectionStrategy = detectionStrategy;
            detectedObjects = new HashSet<T>();
            detectedObjectsList = new List<T>();
            readOnlyDetectedObjects = detectedObjectsList.AsReadOnly();
            incomingObjects = new HashSet<T>();
            lostObjects = new List<T>();
        }

        #region Public calls
        /// <summary>Queries the detection strategy and reconciles its result with the current detected set.</summary>
        public void UpdateDetection() {
            var currentDetectedObjects = detectionStrategy.DetectObjects<T>();
            IntersectDetectedObjects(currentDetectedObjects);
        }

        /// <summary>Clears every detected object, invoking <see cref="IDetectable.OnLostDetection"/> on each one.</summary>
        public void ClearDetection() {
            foreach (var detectedObject in detectedObjects)
                if (detectedObject != null)
                    detectedObject.OnLostDetection();

            detectedObjects.Clear();
            detectedObjectsList.Clear();
        }

        /// <summary>Reconciles the detected set against an externally supplied collection instead of the strategy result.</summary>
        /// <param name="forcedObjects">Objects that should make up the detected set after the call.</param>
        public void SetDetectedObjects(IReadOnlyList<T> forcedObjects) {
            IntersectDetectedObjects(forcedObjects);
        }
        #endregion

        #region Private methods
        // Reconciles the detected set with the incoming objects using reusable buffers, so no per-frame
        // allocation or LINQ is involved: added objects fire OnDetected, missing ones fire OnLostDetection.
        private void IntersectDetectedObjects(IReadOnlyList<T> objects) {
            incomingObjects.Clear();
            for (var i = 0; i < objects.Count; i++)
                incomingObjects.Add(objects[i]);

            for (var i = 0; i < objects.Count; i++) {
                var detected = objects[i];
                if (!detectedObjects.Contains(detected))
                    AddDetectedObject(detected);
            }

            // Collect the lost objects first: removing them while iterating detectedObjects would corrupt it.
            lostObjects.Clear();
            foreach (var detected in detectedObjects)
                if (!incomingObjects.Contains(detected))
                    lostObjects.Add(detected);

            for (var i = 0; i < lostObjects.Count; i++)
                RemoveDetectedObject(lostObjects[i]);
        }

        private void AddDetectedObject(T detectedObject) {
            detectedObjects.Add(detectedObject);
            detectedObjectsList.Add(detectedObject);
            detectedObject.OnDetected();
        }

        private void RemoveDetectedObject(T detectedObject) {
            detectedObjects.Remove(detectedObject);
            detectedObjectsList.Remove(detectedObject);
            if (detectedObject != null) detectedObject.OnLostDetection();
        }
        #endregion
    }
}
