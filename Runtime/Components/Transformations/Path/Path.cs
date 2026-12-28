using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Defines an ordered set of world-space waypoints and samples them as a continuous curve parameterized by
    /// arc length, so a constant increment of <c>t</c> maps to a constant travelled distance. Optionally blends
    /// the straight polyline with a Catmull-Rom spline for a smooth route. When <see cref="IsClosed"/> is enabled
    /// the last waypoint connects back to the first, producing a seamless loop. Draws editor gizmos.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Path/Path")]
    public sealed class Path : MonoBehaviour {
        private const int SAMPLES_PER_SEGMENT = 16;
        private const float POINT_GIZMO_RADIUS = 0.15f;

        // Editor variables
        [SerializeField]
        private List<Vector3> points;
        [SerializeField]
        private bool smoothPath;
        [SerializeField, Range(0f, 1f)]
        private float smoothAmount;
        [SerializeField]
        private bool closedPath;

        // Private variables
        [SerializeField, HideInInspector]
        private List<Vector3> lutPositions = new List<Vector3>();
        [SerializeField, HideInInspector]
        private List<float> lutDistances = new List<float>();
        [SerializeField, HideInInspector]
        private float totalLength;

        /// <summary>Number of waypoints that make up the path.</summary>
        public int WaypointCount => points != null ? points.Count : 0;

        /// <summary>The read-only list of waypoints, in order.</summary>
        public IReadOnlyList<Vector3> Points => points;

        /// <summary>Total arc length of the sampled curve, in world units. Zero when fewer than two waypoints exist.</summary>
        public float TotalLength => totalLength;

        /// <summary><c>true</c> when the last waypoint connects back to the first, forming a closed loop.</summary>
        public bool IsClosed => closedPath;

        #region Unity methods
        private void Awake() {
            if ((lutPositions == null || lutPositions.Count == 0) && WaypointCount >= 2) BuildLut();
        }

        private void OnValidate() {
            BuildLut();
        }

        private void OnDrawGizmos() {
            if (points == null || points.Count == 0) return;

            Gizmos.color = Color.yellow;
            foreach (var point in points)
                Gizmos.DrawSphere(point, POINT_GIZMO_RADIUS);

            Gizmos.color = Color.gray;
            for (var i = 0; i < points.Count - 1; i++) {
                Gizmos.DrawLine(points[i], points[i + 1]);
            }
            if (closedPath)
                Gizmos.DrawLine(points[points.Count - 1], points[0]);

            if (smoothPath && points.Count >= 2) {
                DrawSmoothGizmos();
            }
        }
        #endregion

        #region Public calls
        /// <summary>
        /// Evaluates the world-space position on the path at the given arc-length parameter.
        /// </summary>
        /// <param name="t">Normalized progress in the <c>[0, 1]</c> range, measured by arc length.</param>
        /// <returns>The point on the path; the single waypoint or <c>transform.position</c> when fewer than two exist.</returns>
        public Vector3 EvaluatePosition(float t) {
            if (WaypointCount == 0) return transform.position;
            if (WaypointCount == 1) return points[0];
            if (lutPositions.Count == 0) return transform.position;
            if (totalLength <= 0f) return lutPositions[0];

            var targetDistance = Mathf.Clamp01(t) * totalLength;
            return SampleAtDistance(targetDistance);
        }

        /// <summary>
        /// Returns the arc-length parameter <c>t</c> that corresponds to the original waypoint at the given index,
        /// so waypoint-crossing events can be detected while advancing along the path.
        /// </summary>
        /// <param name="index">Index of the original waypoint.</param>
        /// <returns>The normalized <c>t</c> in the <c>[0, 1]</c> range, or <c>0</c> when the path has no length.</returns>
        public float GetWaypointProgress(int index) {
            if (WaypointCount < 2) return 0f;
            if (lutPositions.Count == 0 || totalLength <= 0f) return 0f;

            var clampedIndex = Mathf.Clamp(index, 0, WaypointCount - 1);
            var lutIndex = clampedIndex * SAMPLES_PER_SEGMENT;
            return lutDistances[lutIndex] / totalLength;
        }
        #endregion

        #region Private methods
        private void BuildLut() {
            lutPositions.Clear();
            lutDistances.Clear();
            totalLength = 0f;

            if (WaypointCount < 2) return;

            lutPositions.Add(EvaluateRaw(0, 0f));
            lutDistances.Add(0f);

            var segmentCount = closedPath ? WaypointCount : WaypointCount - 1;
            for (var segment = 0; segment < segmentCount; segment++) {
                for (var step = 1; step <= SAMPLES_PER_SEGMENT; step++) {
                    var u = (float)step / SAMPLES_PER_SEGMENT;
                    var position = EvaluateRaw(segment, u);
                    var previous = lutPositions[lutPositions.Count - 1];
                    totalLength += Vector3.Distance(previous, position);
                    lutPositions.Add(position);
                    lutDistances.Add(totalLength);
                }
            }
        }

        private Vector3 SampleAtDistance(float distance) {
            for (var i = 0; i < lutDistances.Count - 1; i++) {
                if (distance <= lutDistances[i + 1]) {
                    var segmentLength = lutDistances[i + 1] - lutDistances[i];
                    var localT = segmentLength > 0f ? (distance - lutDistances[i]) / segmentLength : 0f;
                    return Vector3.Lerp(lutPositions[i], lutPositions[i + 1], localT);
                }
            }

            return lutPositions[lutPositions.Count - 1];
        }

        private Vector3 EvaluateRaw(int segment, float u) {
            var count = points.Count;
            var p1 = points[segment];
            var p2 = closedPath ? points[(segment + 1) % count] : points[segment + 1];
            var linear = Vector3.Lerp(p1, p2, u);

            if (!smoothPath) return linear;

            Vector3 p0, p3;
            if (closedPath) {
                p0 = points[(segment - 1 + count) % count];
                p3 = points[(segment + 2) % count];
            } else {
                p0 = points[Mathf.Max(segment - 1, 0)];
                p3 = points[Mathf.Min(segment + 2, count - 1)];
            }

            var catmull = CatmullRom(p0, p1, p2, p3, u);
            return Vector3.Lerp(linear, catmull, smoothAmount);
        }

        private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float u) {
            var u2 = u * u;
            var u3 = u2 * u;
            return 0.5f * ((2f * p1) + (-p0 + p2) * u + (2f * p0 - 5f * p1 + 4f * p2 - p3) * u2 + (-p0 + 3f * p1 - 3f * p2 + p3) * u3);
        }

        private void DrawSmoothGizmos() {
            Gizmos.color = Color.cyan;
            var segmentCount = closedPath ? points.Count : points.Count - 1;
            var steps = SAMPLES_PER_SEGMENT * segmentCount;
            var previous = EvaluatePosition(0f);
            for (var i = 1; i <= steps; i++) {
                var current = EvaluatePosition((float)i / steps);
                Gizmos.DrawLine(previous, current);
                previous = current;
            }
        }
        #endregion
    }
}
