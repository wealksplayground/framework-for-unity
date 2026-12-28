using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Runtime.Strategies {
    /// <summary>
    /// Detection strategy that reports detectable objects within a spherical range of a target, further
    /// constrained by a maximum horizontal (XZ) and vertical (Y) distance from it.
    /// </summary>
    public class ObjectPositionStrategy : IDetectionStrategy {
        private const int MAX_HITS = 20;

        // Public properties
        /// <summary>Transform the detection sphere is centered on.</summary>
        public Transform Target {
            get => target;
            set => target = value;
        }

        /// <summary>Radius of the overlap sphere used to gather candidate colliders.</summary>
        public float Radius {
            get => radius;
            set => radius = value;
        }

        /// <summary>Maximum horizontal (XZ) distance from the target a candidate may be to count as detected.</summary>
        public float MaxDistanceXZ {
            get => maxDistanceXZ;
            set => maxDistanceXZ = value;
        }

        /// <summary>Maximum vertical (Y) distance from the target a candidate may be to count as detected.</summary>
        public float MaxDistanceY {
            get => maxDistanceY;
            set => maxDistanceY = value;
        }

        // Private variables
        private readonly Collider[] colliders;
        private readonly LayerMask detectMask;
        private Transform target;
        private float radius;
        private float maxDistanceXZ;
        private float maxDistanceY;
        private object detectedBuffer;

        /// <summary>Initializes a new instance of the <see cref="ObjectPositionStrategy"/> class.</summary>
        /// <param name="target">Transform the detection sphere is centered on.</param>
        /// <param name="detectMask">Layers considered during the overlap query.</param>
        /// <param name="radius">Radius of the overlap sphere used to gather candidates.</param>
        /// <param name="maxDistanceXZ">Maximum horizontal (XZ) distance a candidate may be from the target.</param>
        /// <param name="maxDistanceY">Maximum vertical (Y) distance a candidate may be from the target.</param>
        public ObjectPositionStrategy(Transform target, LayerMask detectMask, float radius, float maxDistanceXZ, float maxDistanceY) {
            this.target = target;
            this.detectMask = detectMask;
            this.radius = radius;
            this.maxDistanceXZ = maxDistanceXZ;
            this.maxDistanceY = maxDistanceY;
            colliders = new Collider[MAX_HITS];
        }

        #region Public calls
        /// <inheritdoc/>
        public IReadOnlyList<T> DetectObjects<T>() where T : Component, IDetectable {
            var detectedObjects = GetReusableBuffer<T>();
            if (target != null) {
                var hitCount = Physics.OverlapSphereNonAlloc(target.position, radius, colliders, detectMask);
                for (var i = 0; i < hitCount; i++) {
                    var collider = colliders[i];
                    if (collider.TryGetComponent<T>(out var detectable) && detectable.CanBeDetected) {
                        var offset = collider.transform.position - target.position;
                        var distanceXZ = offset.x * offset.x + offset.z * offset.z;
                        var distanceY = Mathf.Abs(offset.y);
                        if (distanceXZ <= maxDistanceXZ * maxDistanceXZ && distanceY <= maxDistanceY)
                            detectedObjects.Add(detectable);
                    }
                }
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

            var newBuffer = new List<T>(MAX_HITS);
            detectedBuffer = newBuffer;
            return newBuffer;
        }
        #endregion
    }
}
