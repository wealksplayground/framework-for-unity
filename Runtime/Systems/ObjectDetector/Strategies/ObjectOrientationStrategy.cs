using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Runtime.Strategies {
    /// <summary>
    /// Detection strategy that reports detectable objects within a spherical range of a target that also fall
    /// inside its horizontal field of view, constrained by a maximum horizontal (XZ) and vertical (Y) distance.
    /// </summary>
    public class ObjectOrientationStrategy : IDetectionStrategy {
        private const int MAX_HITS = 20;
        private const float POSITION_EPSILON = 1e-6f;

        // Public properties
        /// <summary>Transform whose position and forward direction define the detection cone.</summary>
        public Transform Target {
            get => target;
            set => target = value;
        }

        /// <summary>Radius of the overlap sphere used to gather candidate colliders.</summary>
        public float Radius {
            get => radius;
            set => radius = value;
        }

        /// <summary>Field of view angle in degrees. Setting it recomputes the cached cosine threshold.</summary>
        public float FOV {
            get => fov;
            set {
                fov = value;
                dotFOV = Mathf.Cos(fov * 0.5f * Mathf.Deg2Rad);
            }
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
        private float fov;
        private float maxDistanceXZ;
        private float maxDistanceY;
        private float dotFOV;
        private object detectedBuffer;

        /// <summary>Initializes a new instance of the <see cref="ObjectOrientationStrategy"/> class.</summary>
        /// <param name="target">Transform whose position and forward direction define the detection cone.</param>
        /// <param name="detectMask">Layers considered during the overlap query.</param>
        /// <param name="radius">Radius of the overlap sphere used to gather candidates.</param>
        /// <param name="fov">Field of view angle in degrees.</param>
        /// <param name="maxDistanceXZ">Maximum horizontal (XZ) distance a candidate may be from the target.</param>
        /// <param name="maxDistanceY">Maximum vertical (Y) distance a candidate may be from the target.</param>
        public ObjectOrientationStrategy(Transform target, LayerMask detectMask, float radius, float fov, float maxDistanceXZ, float maxDistanceY) {
            this.target = target;
            this.detectMask = detectMask;
            this.radius = radius;
            this.fov = fov;
            this.maxDistanceXZ = maxDistanceXZ;
            this.maxDistanceY = maxDistanceY;
            colliders = new Collider[MAX_HITS];
            dotFOV = Mathf.Cos(fov * 0.5f * Mathf.Deg2Rad);
        }

        #region Public calls
        /// <inheritdoc/>
        public IReadOnlyList<T> DetectObjects<T>() where T : Component, IDetectable {
            var detectedObjects = GetReusableBuffer<T>();
            if (target != null) {
                var forward = target.forward;
                forward.y = 0f;
                forward.Normalize();

                var hitCount = Physics.OverlapSphereNonAlloc(target.position, radius, colliders, detectMask);
                for (var i = 0; i < hitCount; i++) {
                    var collider = colliders[i];
                    if (collider.TryGetComponent<T>(out var detectable) && detectable.CanBeDetected) {
                        var offset = collider.transform.position - target.position;
                        var distanceXZ = offset.x * offset.x + offset.z * offset.z;
                        var distanceY = Mathf.Abs(offset.y);
                        if (distanceXZ <= maxDistanceXZ * maxDistanceXZ && distanceY <= maxDistanceY) {
                            offset.y = 0f;
                            if (offset.sqrMagnitude < POSITION_EPSILON) {
                                // Candidate sits on the observer's vertical axis: normalizing would degenerate to zero,
                                // so treat it as inside the cone for a deterministic result.
                                detectedObjects.Add(detectable);
                            } else {
                                var dot = Vector3.Dot(forward, offset.normalized);
                                if (dot >= dotFOV)
                                    detectedObjects.Add(detectable);
                            }
                        }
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
